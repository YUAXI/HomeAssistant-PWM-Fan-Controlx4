using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

sealed class MockBoard : IAsyncDisposable
{
    private readonly TcpListener listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource stop = new();
    private TcpClient? events;
    public int Port => ((IPEndPoint)listener.LocalEndpoint).Port;
    public volatile string Binding = "温度 A";
    public volatile int Speed;
    public volatile bool Basic;
    public ConcurrentQueue<string> Writes { get; } = new();
    public void Disconnect() => events?.Dispose();

    public MockBoard()
    {
        listener.Start();
        _ = Accept();
    }

    private async Task Accept()
    {
        try
        {
            while (!stop.IsCancellationRequested)
                _ = Serve(await listener.AcceptTcpClientAsync(stop.Token));
        }
        catch (Exception) when (stop.IsCancellationRequested) { }
    }

    private async Task Serve(TcpClient client)
    {
        using var socket = client;
        try
        {
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream, new UTF8Encoding(false)) { NewLine = "\r\n", AutoFlush = true };
            var request = (await reader.ReadLineAsync())!.Split(' ');
            var path = Uri.UnescapeDataString(request[1]);
            while ((await reader.ReadLineAsync()) is { Length: > 0 }) { }
            string name = Basic ? "Fan 4" : "风扇 1";
            string select = "/select/风扇1 温度源绑定 F1-Src";
            if (path == "/events")
            {
                events = socket;
                await writer.WriteLineAsync("HTTP/1.1 200 OK\r\nContent-Type: text/event-stream\r\n");
                while (!stop.IsCancellationRequested)
                {
                    for (int n = 1; n <= 4; n++)
                    {
                        string fan = Basic ? $"Fan {n}" : $"风扇 {n}";
                        int speed = fan == name ? Speed : 0;
                        await writer.WriteLineAsync($"event: state\ndata: " + JsonSerializer.Serialize(new
                            { name_id = $"fan/{fan}", value = speed > 0, speed_level = speed }) + "\n");
                        string rpm = Basic ? $"{fan} RPM" : $"{fan} 转速";
                        await writer.WriteLineAsync($"event: state\ndata: {{\"id\":\"sensor/{rpm}\",\"value\":0}}\n");
                    }
                    await writer.WriteLineAsync("event: state\ndata: {\"id\":\"sensor/温度 A\",\"value\":19.25}\n");
                    await writer.WriteLineAsync("event: state\ndata: {\"id\":\"sensor/温度 B\",\"value\":null}\n");
                    if (!Basic)
                        await writer.WriteLineAsync("event: state\ndata: " + JsonSerializer.Serialize(new
                            { name_id = select[1..], value = Binding }) + "\n");
                    await Task.Delay(100);
                }
                return;
            }
            string body = "";
            if (request[0] == "POST")
            {
                Writes.Enqueue(path);
                if (path.StartsWith(select + "/set?option=")) Binding = path.Split('=')[1];
                else if (path == $"/fan/{name}/turn_off") Speed = 0;
                else if (path.StartsWith($"/fan/{name}/turn_on?speed_level=")) Speed = int.Parse(path.Split('=')[1]);
                else throw new InvalidDataException(path);
            }
            else if (path == select && !Basic) body = JsonSerializer.Serialize(new { value = Binding });
            else if (path == $"/fan/{name}") body = JsonSerializer.Serialize(new { value = Speed > 0, speed_level = Speed });
            else
            {
                await writer.WriteLineAsync("HTTP/1.1 404 Not Found\r\nConnection: close\r\n");
                return;
            }
            await writer.WriteAsync("HTTP/1.1 200 OK\r\nConnection: close\r\n\r\n" + body);
        }
        catch (Exception error) when (error is IOException or ObjectDisposedException) { }
    }

    public ValueTask DisposeAsync()
    {
        stop.Cancel();
        listener.Stop();
        Disconnect();
        return ValueTask.CompletedTask;
    }
}
