using System.Windows;
using System.Windows.Controls;
using EqualizerApp.Models;
using EqualizerApp.Services;
using NAudio.CoreAudioApi;

namespace EqualizerApp;

public partial class MainWindow : Window
{
    private readonly AudioEngine _audioEngine = new();
    private readonly PresetService _presetService = new();
    private readonly List<Slider> _sliders;
    private readonly float[] _frequencies = [31, 62, 125, 250, 500, 1000, 2000, 4000, 8000, 16000];

    public MainWindow()
    {
        InitializeComponent();
        _sliders = [Band0, Band1, Band2, Band3, Band4, Band5, Band6, Band7, Band8, Band9];
        RefreshDevices();
    }

    private void RefreshDevices()
    {
        DeviceCombo.ItemsSource = _audioEngine.GetRenderDevices();
        DeviceCombo.SelectedIndex = 0;
    }

    private List<EqualizerBand> ReadBands()
    {
        return _sliders
            .Select((slider, index) => new EqualizerBand
            {
                Label = $"Band {index + 1}",
                FrequencyHz = _frequencies[index],
                GainDb = (float)slider.Value,
                Q = 1.0f
            })
            .ToList();
    }

    private void RefreshDevices_Click(object sender, RoutedEventArgs e)
    {
        RefreshDevices();
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceCombo.SelectedItem is MMDevice device)
        {
            _audioEngine.Start(device.ID, ReadBands());
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _audioEngine.Stop();
    }

    private async void SavePreset_Click(object sender, RoutedEventArgs e)
    {
        var presetName = string.IsNullOrWhiteSpace(PresetNameBox.Text) ? "My Preset" : PresetNameBox.Text;
        var preset = new EqualizerPreset
        {
            Name = presetName,
            Bands = ReadBands()
        };

        await _presetService.SaveAsync(preset);
        MessageBox.Show("Preset saved.", "Equalizer", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void LoadPresets_Click(object sender, RoutedEventArgs e)
    {
        PresetCombo.ItemsSource = await _presetService.LoadAllAsync();
        PresetCombo.SelectedIndex = 0;
    }

    private void ApplyPreset_Click(object sender, RoutedEventArgs e)
    {
        if (PresetCombo.SelectedItem is not EqualizerPreset preset)
        {
            return;
        }

        for (var i = 0; i < _sliders.Count && i < preset.Bands.Count; i++)
        {
            _sliders[i].Value = preset.Bands[i].GainDb;
        }

        _audioEngine.UpdateBands(ReadBands());
    }

    private void Band_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        _audioEngine.UpdateBands(ReadBands());
    }
}
