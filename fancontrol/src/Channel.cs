using System.Net;
using System.Text.Json;

namespace FanControl.ESPHome;

// A single background writer owns each channel's takeover and release state.
internal sealed class Channel(Control control, HttpClient http, string fan, string binding,
    Device device, Action<string> log)
{
    private readonly string fanPath = "fan/" + Uri.EscapeDataString(fan);
    private readonly string sourcePath = "select/" + Uri.EscapeDataString(binding);
    private readonly string unbound = device.Language == "zh" ? "未绑定" : "Unbound";
    private int? previous;
    private string? source;
    private int sent = -1;
    private long nextCheck;
    private bool failed;
    private volatile string? reportedSource;
    public void ObserveBinding(string? value) => reportedSource = value;

    public static int? Percent(JsonElement json)
    {
        if (!json.TryGetProperty("value", out var on)) return null;
        if (on.ValueKind == JsonValueKind.False) return 0;
        if (on.ValueKind != JsonValueKind.True || !json.TryGetProperty("speed_level", out var speed)
            || !speed.TryGetInt32(out int n) || n is < 1 or > 100) return null;
        return n;
    }

    private async Task<JsonElement> Get(string path, CancellationToken token)
    {
        using var response = await http.GetAsync(path, token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(false));
        return json.RootElement.Clone();
    }

    private async Task Post(string path, CancellationToken token)
    {
        using var response = await http.PostAsync(path, null, token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    private Task Speed(int percent, CancellationToken token) =>
        Post(fanPath + (percent == 0 ? "/turn_off" : $"/turn_on?speed_level={percent}"), token);

    private async Task<string?> Source(CancellationToken token)
    {
        try
        {
            var value = (await Get(sourcePath, token).ConfigureAwait(false)).GetProperty("value").GetString();
            return value ?? throw new InvalidDataException("Missing temperature source.");
        }
        catch (HttpRequestException error) when (error.StatusCode == HttpStatusCode.NotFound && !device.TemperatureSensors)
        {
            return null; // Basic firmware
        }
    }

    private async Task Select(string option, CancellationToken token)
    {
        await Post(sourcePath + "/set?option=" + Uri.EscapeDataString(option), token).ConfigureAwait(false);
        // ESPHome queues actions. HTTP 200 alone does not confirm the new selection.
        for (int i = 0; i < 3; i++)
        {
            await Task.Delay(100, token).ConfigureAwait(false);
            if (await Source(token).ConfigureAwait(false) == option)
            {
                reportedSource = option;
                return;
            }
        }
        throw new InvalidDataException($"Could not confirm {option}.");
    }

    private async Task Acquire(CancellationToken token)
    {
        var state = await Get(fanPath, token);
        if (state.TryGetProperty("speed_count", out var count) && count.GetInt32() != 100)
            throw new InvalidDataException("Expected a 100-step PWM fan.");
        int percent = Percent(state) ?? throw new InvalidDataException("Invalid fan state.");
        var current = await Source(token);
        reportedSource = current;
        if (current != null && current != unbound)
        {
            if (!device.ManageBindings)
                throw new InvalidOperationException($"Set {binding} to {unbound} or enable ManageBindings.");
            if (sent >= 0 || (source != null && current != source))
                throw new InvalidOperationException("Temperature binding changed externally. Disable the control to release it.");
            source = current;
            previous ??= percent;
            await Select(unbound, token);
        }
        previous ??= percent;
    }

    public async Task Sync(CancellationToken token)
    {
        var target = control.Target;
        if (target < 0 && previous == null) return;
        long now = Environment.TickCount64;
        if (now < nextCheck && (failed || (target >= 0 && target == sent))) return;
        if (target < 0)
        {
            await Release(token);
            return;
        }
        if (control.Value == null || (target == sent && control.Value == target)) return;
        try
        {
            if (previous == null || failed || (reportedSource != null && reportedSource != unbound))
                await Acquire(token);
            target = control.Target;
            if (target < 0) return;
            await Speed(target, token);
            sent = target;
            failed = false;
            nextCheck = Environment.TickCount64 + 2000;
        }
        catch (Exception error)
        {
            if (!token.IsCancellationRequested) Failure(error);
        }
    }

    private void Failure(Exception error)
    {
        if (!failed) log($"{fan}: {error.Message} Retrying.");
        failed = true;
        nextCheck = Environment.TickCount64 + 3000;
    }

    public async Task Release(CancellationToken token, bool closing = false)
    {
        if (previous is not int percent) return;
        try
        {
            // Do not overwrite an explicit rebind made from HA or the web panel.
            var current = await Source(token).ConfigureAwait(false);
            if (current == unbound || (source == null && current == null))
            {
                await Speed(percent, token).ConfigureAwait(false);
                if (source != null) await Select(source, token).ConfigureAwait(false);
            }
            previous = null;
            source = null;
            failed = false;
            sent = -1;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested && !closing)
        {
            // StopAsync finishes a pending Reset with its own shutdown deadline.
        }
        catch (Exception error)
        {
            if (closing)
                log($"{fan}: release failed ({error.Message}). Check output ({percent}%)" +
                    (source == null ? "." : $" and restore {binding} = {source} manually."));
            else Failure(error);
        }
    }
}
