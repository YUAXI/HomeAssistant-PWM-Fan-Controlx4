using FanControl.Plugins;
using System.Text.Json;

namespace FanControl.ESPHome;

internal sealed record Device(string Name, string Host, int Port = 80, string Language = "en",
    bool TemperatureSensors = false, bool ManageBindings = false);

public sealed class Plugin(IPluginLogger logger) : IPlugin
{
    private readonly List<Board> boards = [];
    public string Name => "ESPHome PWM x4";

    public void Initialize()
    {
        Close();
        var path = Path.Combine(AppContext.BaseDirectory, "Configurations", "FanControl.ESPHome.json");
        try
        {
            using var config = JsonDocument.Parse(File.ReadAllBytes(path));
            var devices = config.RootElement.GetProperty("Devices").Deserialize<Device[]>();
            if (devices is not { Length: > 0 }) throw new InvalidDataException("Devices is empty.");
            var endpoints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var device in devices)
            {
                if (device == null || string.IsNullOrWhiteSpace(device.Name) ||
                    Uri.CheckHostName(device.Host) == UriHostNameType.Unknown ||
                    device.Port is < 1 or > 65535 || device.Language is not ("en" or "zh") ||
                    !endpoints.Add($"{device.Host}:{device.Port}"))
                    throw new InvalidDataException("Invalid or duplicate device. Check Name, Host, Port and Language.");
                boards.Add(new Board(device, message => logger.Log($"{Name} [{device.Name}] {message}")));
            }
        }
        catch (Exception error)
        {
            Close();
            logger.Log($"{Name}: {path}: {error.Message}");
        }
    }

    public void Load(IPluginSensorsContainer container)
    {
        foreach (var board in boards) board.Start(container);
    }

    public void Close()
    {
        Task.WhenAll(boards.Select(board => board.StopAsync())).GetAwaiter().GetResult();
        boards.Clear();
    }
}

internal class Sensor(string id, string name) : IPluginSensor
{
    // NaN is the internal missing-value sentinel. A volatile float can be read atomically.
    private volatile float reading = float.NaN;
    public string Id => id;
    public string Name => name;
    public float? Value
    {
        get
        {
            float snapshot = reading;
            return float.IsFinite(snapshot) ? snapshot : null;
        }
    }
    public void Publish(float? value) => reading = value ?? float.NaN;
    public void Update() { } // the device pushes readings independently of FanControl's UI
}

internal sealed class Control(string id, string name, string rpmId) : Sensor(id, name), IPluginControlSensor2
{
    private volatile int target = -1;
    public int Target => target;
    public string PairedFanSensorId => rpmId;
    public void Set(float val)
    {
        if (float.IsFinite(val) && val is >= 0 and <= 100)
            target = val == 0 ? 0 : Math.Max(1, (int)MathF.Round(val, MidpointRounding.AwayFromZero));
    }
    public void Reset() => target = -1;
}
