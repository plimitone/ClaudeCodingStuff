namespace EqualizerApp.Models;

public class EqualizerPreset
{
    public required string Name { get; init; }
    public required List<EqualizerBand> Bands { get; init; }
}
