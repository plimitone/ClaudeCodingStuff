namespace EqualizerApp.Models;

public class EqualizerBand
{
    public required string Label { get; init; }
    public required float FrequencyHz { get; init; }
    public float GainDb { get; set; }
    public float Q { get; set; } = 1.0f;
}
