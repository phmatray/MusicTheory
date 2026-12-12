using Microsoft.JSInterop;
using GuitarChords.Models;

namespace GuitarChords.Services;

public class GuitarAudioService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private bool _isInitialized;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public GuitarAudioService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        await _initLock.WaitAsync();
        try
        {
            if (_isInitialized)
                return;

            try
            {
                await _jsRuntime.InvokeVoidAsync("GuitarAudio.initialize");
                _isInitialized = true;
            }
            catch (InvalidOperationException)
            {
                // During prerendering, JavaScript is not available
                _isInitialized = false;
            }
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task PlayChordAsync(GuitarChord chord)
    {
        await EnsureInitializedAsync();
        await TryInvokeAsync("GuitarAudio.playChord", chord.FretPositions);
    }

    public async Task PlayChordAsync(int[] fretPositions)
    {
        await EnsureInitializedAsync();
        await TryInvokeAsync("GuitarAudio.playChord", fretPositions);
    }

    public async Task PlayNoteAsync(int stringIndex, int fret)
    {
        await EnsureInitializedAsync();
        await TryInvokeAsync("GuitarAudio.playNote", stringIndex, fret);
    }

    public async Task StopAllAsync()
    {
        if (!_isInitialized)
            return;

        await TryInvokeAsync("GuitarAudio.stopAll");
    }

    public async Task SetPluckStrengthAsync(float strength)
    {
        if (!_isInitialized)
            return;

        await TryInvokeAsync("GuitarAudio.setPluckStrength", strength);
    }

    public async Task SetStringDampingAsync(float damping)
    {
        if (!_isInitialized)
            return;

        await TryInvokeAsync("GuitarAudio.setStringDamping", damping);
    }

    public async Task<AudioState> GetStateAsync()
    {
        try
        {
            var state = await _jsRuntime.InvokeAsync<AudioStateDto>("GuitarAudio.getState");
            return new AudioState
            {
                IsInitialized = state.initialized,
                ContextState = state.contextState
            };
        }
        catch
        {
            return new AudioState
            {
                IsInitialized = false,
                ContextState = "error"
            };
        }
    }

    // Interactive Server: the circuit can drop between a click and the call. With no browser
    // left there is nothing to play or stop, so the call does nothing.
    private async Task TryInvokeAsync(string identifier, params object?[] args)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException)
        {
        }
    }

    private async Task EnsureInitializedAsync()
    {
        if (!_isInitialized)
        {
            await InitializeAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_isInitialized)
        {
            await StopAllAsync();
        }
        _initLock?.Dispose();
    }

    private class AudioStateDto
    {
        public bool initialized { get; set; }
        public string contextState { get; set; } = string.Empty;
    }
}

public class AudioState
{
    public bool IsInitialized { get; set; }
    public string ContextState { get; set; } = string.Empty;
}