using EqualizerApp.Models;
using NAudio.CoreAudioApi;

namespace EqualizerApp.Services;

public class AudioEngine
{
    private readonly MMDeviceEnumerator _deviceEnumerator = new();

    public IReadOnlyList<MMDevice> GetRenderDevices()
    {
        return _deviceEnumerator
            .EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
            .ToList();
    }

    public void Start(string deviceId, IReadOnlyList<EqualizerBand> bands)
    {
        // Starter placeholder:
        // - resolve endpoint by deviceId
        // - build graph (capture/route + biquad filters)
        // - apply per-band gain updates from UI
        // - keep latency low for interactive tuning
        _ = bands;
        _ = deviceId;
    }

    public void UpdateBands(IReadOnlyList<EqualizerBand> bands)
    {
        // Update the live filter coefficients in your DSP chain.
        _ = bands;
    }

    public void Stop()
    {
        // Tear down resources.
    }
}
