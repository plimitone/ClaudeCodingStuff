# Windows 11 Graphical Equalizer (Starter)

This repository contains a **starter implementation** for a standalone Windows 11 graphical equalizer app.

## What this app is designed to do
- Let users choose an audio interface.
- Expose a simple, intuitive 10-band EQ UI.
- Apply EQ changes in real time (through an audio processing pipeline).
- Save and load presets.

## Important platform reality (for Tidal and other apps)
For audio from third-party apps (like Tidal) to be equalized, Windows audio must pass through your processing pipeline. In practice, this usually means one of these approaches:
1. Install a virtual audio endpoint/driver and route app output through it.
2. Build/install a system APO/driver-level solution.

If the requirement is **strictly no system changes/installations**, then full-system EQ for external apps is generally not possible on Windows with low latency and reliability.

This starter is intentionally focused on:
- A clean UI,
- Preset workflow,
- An app-owned audio engine abstraction,
- A path you can extend depending on your routing strategy.

## Project layout
- `EqualizerApp/` - WPF app (MVVM-ish structure).
- `EqualizerApp/Services/AudioEngine.cs` - audio engine abstraction and starter logic.
- `EqualizerApp/Services/PresetService.cs` - JSON preset save/load.

## Build (on Windows)
```bash
dotnet restore
dotnet build
```

## Next steps
- Decide routing model for third-party app audio.
- Replace placeholder processing graph with your final DSP chain.
- Add latency and clipping meters.
- Add import/export preset sharing.
