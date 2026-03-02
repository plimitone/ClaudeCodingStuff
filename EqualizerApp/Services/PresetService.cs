using System.Text.Json;
using EqualizerApp.Models;

namespace EqualizerApp.Services;

public class PresetService
{
    private readonly string _presetDirectory;

    public PresetService()
    {
        _presetDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EqualizerApp",
            "Presets");
        Directory.CreateDirectory(_presetDirectory);
    }

    public async Task SaveAsync(EqualizerPreset preset, CancellationToken cancellationToken = default)
    {
        var fileName = SanitizeFileName(preset.Name) + ".json";
        var path = Path.Combine(_presetDirectory, fileName);
        var json = JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json, cancellationToken);
    }

    public async Task<IReadOnlyList<EqualizerPreset>> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        var presets = new List<EqualizerPreset>();

        foreach (var file in Directory.GetFiles(_presetDirectory, "*.json"))
        {
            var json = await File.ReadAllTextAsync(file, cancellationToken);
            var preset = JsonSerializer.Deserialize<EqualizerPreset>(json);
            if (preset is not null)
            {
                presets.Add(preset);
            }
        }

        return presets;
    }

    private static string SanitizeFileName(string input)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            input = input.Replace(c, '_');
        }

        return string.IsNullOrWhiteSpace(input) ? "Preset" : input.Trim();
    }
}
