using FanControl.ESPHome;
using FanControl.Plugins;
using System.Diagnostics;
using System.Text.Json;

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static async Task Wait(Func<bool> condition, string message, int timeout = 10000)
{
    var timer = Stopwatch.StartNew();
    while (!condition())
    {
        Check(timer.ElapsedMilliseconds < timeout, message);
        await Task.Delay(50);
    }
}

static void Configure(string host, int port, bool zh, bool manage)
{
    var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "Configurations"));
    var devices = new[] { new { Name = "Test", Host = host, Port = port,
        Language = zh ? "zh" : "en", TemperatureSensors = zh, ManageBindings = manage } };
    File.WriteAllText(Path.Combine(folder.FullName, "FanControl.ESPHome.json"),
        JsonSerializer.Serialize(new { Devices = devices }));
}

var plugin = new Plugin(new Logger());
async Task<Container> Start(bool zh)
{
    plugin.Initialize();
    var c = new Container();
    plugin.Load(c);
    Check(c.ControlSensors.Count == 4 && c.FanSensors.Count == 4 && c.TempSensors.Count == (zh ? 4 : 0), "Registration");
    for (int n = 0; n < 4; n++)
        Check(((IPluginControlSensor2)c.ControlSensors[n]).PairedFanSensorId == c.FanSensors[n].Id, "Pairing");
    await Wait(() => c.ControlSensors.All(s => s.Value != null) && c.FanSensors.All(s => s.Value != null), "Telemetry");
    return c;
}

try
{
    if (args is ["--read" or "--test-first-fan", _])
    {
        Configure(args[1], 80, true, true);
        var c = await Start(true);
        await Task.Delay(1200);
        foreach (var sensor in c.ControlSensors.Cast<IPluginSensor>().Concat(c.FanSensors).Concat(c.TempSensors))
            Console.WriteLine($"{sensor.Name} = {sensor.Value?.ToString() ?? "NA"}");
        if (args[0] == "--test-first-fan")
        {
            var first = c.ControlSensors[0];
            Check(first.Value == 0, "Live test requires fan 1 to be OFF");
            first.Set(50);
            await Wait(() => first.Value == 50, "No live 50% feedback");
            for (int i = 0; i < 9; i++)
            {
                await Task.Delay(1000);
                Console.WriteLine($"Fan 1: {first.Value}%, {c.FanSensors[0].Value} RPM");
            }
            first.Reset();
            await Wait(() => first.Value == 0, "Fan 1 did not reset");
            Console.WriteLine("Fan 1 returned to OFF");
        }
        return;
    }
    Check(args.Length == 0, "Unknown test arguments");
    await using var esp = new MockBoard();
    Configure("127.0.0.1", esp.Port, true, true);
    var board = await Start(true);
    var fan = board.ControlSensors[0];
    await Wait(() => board.TempSensors[0].Value == 19.25f, "Temperature A");
    Check(board.TempSensors[1].Value == null && board.FanSensors[0].Value == 0, "Missing vs zero");
    fan.Reset();
    fan.Set(float.NaN);
    fan.Set(-1);
    await Task.Delay(400);
    Check(esp.Writes.IsEmpty, "Passive monitoring must not write");
    fan.Set(49.6f);
    await Wait(() => fan.Value == 50 && esp.Binding == "未绑定", "50% takeover");
    int count = esp.Writes.Count;
    fan.Set(50);
    await Task.Delay(500);
    Check(esp.Writes.Count == count, "Repeated write");
    fan.Set(0);
    await Wait(() => fan.Value == 0 && esp.Writes.Last().EndsWith("/turn_off"), "0% must cut power");
    fan.Reset();
    await Wait(() => esp.Binding == "温度 A", "Binding restoration");
    esp.Disconnect();
    await Wait(() => fan.Value == null && board.TempSensors[0].Value == null, "Stale sensors");
    await Wait(() => fan.Value == 0, "Reconnect");
    fan.Set(100);
    await Wait(() => fan.Value == 100, "Full speed");
    fan.Reset();
    await Wait(() => esp.Speed == 0, "Reset in progress");
    plugin.Close();
    Check(esp.Binding == "温度 A" && esp.Speed == 0, "Close restoration");
    board = await Start(true);
    board.ControlSensors[0].Set(60);
    await Wait(() => esp.Speed == 60, "Takeover before manual rebind");
    esp.Binding = "温度 B";
    await Task.Delay(350);
    board.ControlSensors[0].Set(30);
    await Task.Delay(500);
    plugin.Close();
    Check(esp.Binding == "温度 B" && esp.Speed == 60, "Respect external rebind");
    esp.Binding = "温度 A";
    esp.Speed = 0;
    Configure("127.0.0.1", esp.Port, true, false);
    board = await Start(true);
    count = esp.Writes.Count;
    board.ControlSensors[0].Set(30);
    await Task.Delay(800);
    Check(esp.Writes.Count == count, "Must respect binding without permission");
    plugin.Close();
    esp.Basic = true;
    Configure("127.0.0.1", esp.Port, false, false);
    board = await Start(false);
    board.ControlSensors[3].Set(0.1f);
    await Wait(() => board.ControlSensors[3].Value == 1, "English fan 4 / minimum step");
    plugin.Close();
    Check(esp.Speed == 0, "Basic close restoration");
    Console.WriteLine("PASS: configuration, pairing, SSE, handover, 0/1/50/100%, reset, reconnect and close.");
}
finally { plugin.Close(); }

sealed class Logger : IPluginLogger
{
    public void Log(string message) => Console.WriteLine(message);
}

sealed class Container : IPluginSensorsContainer
{
    public List<IPluginControlSensor> ControlSensors { get; } = [];
    public List<IPluginSensor> FanSensors { get; } = [];
    public List<IPluginSensor> TempSensors { get; } = [];
}
