using Microsoft.JSInterop;

namespace MusicTheory.Guitar.Blazor;

/// <summary>
/// Plays voicings in the browser through <c>_content/MusicTheory.Guitar.Blazor/chord-audio.js</c>.
/// Call <see cref="PlayAsync(GuitarVoicing, Tuning?, int)"/> from a user gesture (a click), as browsers only
/// start audio after one.
/// </summary>
public sealed class ChordAudio(IJSRuntime js) : IAsyncDisposable
{
    private Task<IJSObjectReference>? _module;

    /// <summary>Strums a guitar voicing (muted strings skipped).</summary>
    public ValueTask PlayAsync(GuitarVoicing voicing, Tuning? tuning = null, int capo = 0) =>
        PlayAsync(voicing.ToMidi(tuning, capo));

    /// <summary>Strums MIDI notes low to high, e.g. a piano voicing.</summary>
    public ValueTask PlayAsync(IReadOnlyList<int> midiNotes, int strumMs = 25, int durationMs = 1800, double volume = 0.6) =>
        CallAsync("playVoicing", midiNotes, new { strumMs, durationMs, volume });

    /// <summary>Silences the current chord.</summary>
    public ValueTask StopAsync() => CallAsync("stop");

    // On Blazor Server the circuit can drop between the click and the call: there is then no
    // browser left to play or stop anything, so the call does nothing instead of throwing.
    private async ValueTask CallAsync(string identifier, params object?[] args)
    {
        try
        {
            _module ??= js.InvokeAsync<IJSObjectReference>("import", "./_content/MusicTheory.Guitar.Blazor/chord-audio.js").AsTask();
            await (await _module).InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException)
        {
            // The circuit is gone; nothing can sound.
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_module is null)
            return;
        try
        {
            await (await _module).DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is gone; there is nothing left to release.
        }
    }
}
