using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using DisplayController.Services;
using DisplayController.ViewModels;

namespace DisplayController.Views;

public partial class SettingsView : UserControl
{
    private readonly SettingsService _settings;
    private readonly DisplayHttpServer _server;
    private string _selectedColor = "#FF0000";
    private readonly List<Border> _colorBoxes;

    public SettingsView()
    {
        InitializeComponent();

        _settings = App.Settings;
        _server = App.Server;

        _colorBoxes = new List<Border> { ColorRed, ColorGreen, ColorBlue, ColorYellow, ColorWhite };

        LoadSettings();
        UpdateServerInfo();

        // Subscribe to slider changes
        TextSizeSlider.PropertyChanged += (s, e) =>
        {
            if (e.Property.Name == "Value")
            {
                TextSizeLabel.Text = $"{(int)TextSizeSlider.Value}sp";
            }
        };

        // Subscribe to server events
        _server.OnServerStarted += _ => UpdateServerInfo();
        _server.OnServerStopped += UpdateServerInfo;
    }

    private void LoadSettings()
    {
        PortInput.Text = _settings.Port.ToString();
        TokenInput.Text = _settings.AuthToken;
        TextSizeSlider.Value = _settings.TextSize;
        TextSizeLabel.Text = $"{_settings.TextSize}sp";
        _selectedColor = _settings.TextColor;
        KeepScreenOnSwitch.IsChecked = _settings.KeepScreenOn;
        FullscreenSwitch.IsChecked = _settings.Fullscreen;
        AutoStartSwitch.IsChecked = _settings.AutoStart;

        HighlightSelectedColor();
    }

    private void UpdateServerInfo()
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            IpAddressLabel.Text = $"IP адрес: {_settings.GetDeviceIpAddress()}";
            ServerUrlLabel.Text = $"URL: {_settings.GetServerUrl()}";
            ServerStatusLabel.Text = _server.IsRunning
                ? $"Статус: запущен (порт {_server.Port})"
                : "Статус: остановлен";
        });
    }

    private void HighlightSelectedColor()
    {
        foreach (var box in _colorBoxes)
        {
            var isSelected = box.Tag?.ToString() == _selectedColor;
            box.Classes.Set("selected", isSelected);
        }
    }

    private void OnColorSelected(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.Tag is string color)
        {
            _selectedColor = color;
            HighlightSelectedColor();
        }
    }

    private async void OnStartServerClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            await _server.StartAsync();
            UpdateServerInfo();
        }
        catch (Exception ex)
        {
            ServerStatusLabel.Text = $"Ошибка: {ex.Message}";
        }
    }

    private void OnStopServerClick(object? sender, RoutedEventArgs e)
    {
        _server.Stop();
        UpdateServerInfo();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        // Validate port
        if (!int.TryParse(PortInput.Text, out var port) || port < 1024 || port > 65535)
        {
            ServerStatusLabel.Text = "Ошибка: порт должен быть от 1024 до 65535";
            return;
        }

        // Validate token
        if (string.IsNullOrWhiteSpace(TokenInput.Text))
        {
            ServerStatusLabel.Text = "Ошибка: токен не может быть пустым";
            return;
        }

        var portChanged = port != _settings.Port;

        // Save settings
        _settings.Port = port;
        _settings.AuthToken = TokenInput.Text;
        _settings.TextSize = (int)TextSizeSlider.Value;
        _settings.TextColor = _selectedColor;
        _settings.KeepScreenOn = KeepScreenOnSwitch.IsChecked ?? true;
        _settings.Fullscreen = FullscreenSwitch.IsChecked ?? true;
        _settings.AutoStart = AutoStartSwitch.IsChecked ?? true;

        // Restart server if port changed
        if (portChanged && _server.IsRunning)
        {
            _server.Restart();
        }

        UpdateServerInfo();

        // Notify main view to apply settings
        if (DataContext is MainViewModel vm)
        {
            vm.ApplySettings();
            vm.CloseSettingsCommand.Execute(null);
        }
    }
}
