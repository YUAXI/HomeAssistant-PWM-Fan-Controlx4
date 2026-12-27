using FanControl.Plugins;
using System.Text.Json;

namespace FanControl.ESPHome;

internal sealed class Board
{
    private readonly HttpClient http;
    private readonly Action<string> log;
    private readonly CancellationTokenSource stop = new();
    private readonly Dictionary<string, Sensor> sensors = [];
    private readonly Dictionary<string, Channel> bindings = [];
    private readonly List<Sensor> rpmSensors = [];
    private readonly List<Sensor> temperatures = [];
    private readonly List<Channel> channels = [];
    private Task worker = Task.CompletedTask;

    public Board(Device device, Action<string> log)
    {
        this.log = log;
        http = new HttpClient(new SocketsHttpHandler
        {
            UseProxy = false, AllowAutoRedirect = false, MaxConnectionsPerServer = 2
        })
        {
            BaseAddress = new UriBuilder("http", device.Host, device.Port).Uri,
            Timeout = TimeSpan.FromSeconds(3),
            MaxResponseContentBufferSize = 65536
        };

        bool zh = device.Language == "zh";
        var prefix = $"esphome/{http.BaseAddress.Authority}";
        for (int n = 1; n <= 4; n++)
        {
            var fan = zh ? $"风扇 {n}" : $"Fan {n}";
            var rpm = new Sensor($"{prefix}/rpm/{n}", $"{device.Name} {fan} RPM");
            rpmSensors.Add(rpm);
            var control = new Control($"{prefix}/pwm/{n}", $"{device.Name} {fan}", rpm.Id);
            sensors.Add($"sensor/{fan} " + (zh ? "转速" : "RPM"), rpm);
            sensors.Add($"fan/{fan}", control);
            var binding = zh ? $"风扇{n} 温度源绑定 F{n}-Src" : $"Fan {n} Temp Source F{n}-Src";
            var channel = new Channel(control, http, fan, binding, device, log);
            channels.Add(channel);
            bindings.Add("select/" + binding, channel);
            if (device.TemperatureSensors)
            {
                char letter = (char)('A' + n - 1);
                var temp = (zh ? "温度 " : "Temp ") + letter;
                var probe = new Sensor($"{prefix}/temp/{letter}", $"{device.Name} {temp}");
                temperatures.Add(probe);
                sensors.Add($"sensor/{temp}", probe);
            }
        }
    }

    public void Start(IPluginSensorsContainer container)
    {
        container.ControlSensors.AddRange(sensors.Values.OfType<Control>());
        container.FanSensors.AddRange(rpmSensors);
        container.TempSensors.AddRange(temperatures);
        worker = Task.Run(() => Task.WhenAll(ReadEvents(stop.Token), WriteChanges(stop.Token)));
    }

    private async Task ReadEvents(CancellationToken token)
    {
        bool offline = false;
        while (!token.IsCancellationRequested)
        {
            try
            {
                using var response = await http.GetAsync("events", HttpCompletionOption.ResponseHeadersRead, token);
                response.EnsureSuccessStatusCode();
                using var stream = new StreamReader(await response.Content.ReadAsStreamAsync(token));
                using var idle = CancellationTokenSource.CreateLinkedTokenSource(token);
                bool state = false;
                while (true)
                {
                    idle.CancelAfter(TimeSpan.FromSeconds(15));
                    var line = await stream.ReadLineAsync(idle.Token) ?? throw new EndOfStreamException();
                    if (line.Length == 0) state = false;
                    else if (line.StartsWith("event:")) state = line[6..].Trim() == "state";
                    else if (state && line.StartsWith("data:") && Publish(line[5..]) && offline)
                    {
                        offline = false;
                        log("Event stream reconnected.");
                    }
                }
            }
            catch (Exception error)
            {
                foreach (var sensor in sensors.Values) sensor.Publish(null);
                if (token.IsCancellationRequested) return;
                if (!offline) log($"Event stream interrupted, retrying: {error.Message}");
                offline = true;
                await Task.Delay(3000, token);
            }
        }
    }

    private bool Publish(string data)
    {
        using var doc = JsonDocument.Parse(data);
        var json = doc.RootElement;
        if (!json.TryGetProperty("name_id", out var key) && !json.TryGetProperty("id", out key)) return false;
        var name = key.GetString() ?? "";
        if (bindings.TryGetValue(name, out var channel))
            channel.ObserveBinding(json.GetProperty("value").GetString());
        if (!sensors.TryGetValue(name, out var sensor)) return false;
        if (sensor is Control) sensor.Publish(Channel.Percent(json));
        else sensor.Publish(json.TryGetProperty("value", out var v) && v.ValueKind == JsonValueKind.Number
            && v.TryGetSingle(out var number) ? number : null);
        return true;
    }

    // Queue only the latest target per channel. Never block FanControl on Wi-Fi I/O.
    private async Task WriteChanges(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            foreach (var channel in channels)
            {
                token.ThrowIfCancellationRequested();
                await channel.Sync(token);
            }
            await Task.Delay(150, token);
        }
    }

    public async Task StopAsync()
    {
        stop.Cancel();
        try { await worker.ConfigureAwait(false); }
        catch (OperationCanceledException) { }
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(6));
        foreach (var channel in channels)
            await channel.Release(deadline.Token, closing: true).ConfigureAwait(false);
        http.Dispose();
        stop.Dispose();
    }
}
