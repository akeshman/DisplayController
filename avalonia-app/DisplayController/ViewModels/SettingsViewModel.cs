using System;
using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DisplayController.Services;

namespace DisplayController.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settings;
    private readonly DisplayHttpServer _server;

    [ObservableProperty]
    private string _port;

    [ObservableProperty]
    private string _authToken;

    [ObservableProperty]
    private int _textSize;

    [ObservableProperty]
    private string _selectedColor;

    [ObservableProperty]
    private bool _keepScreenOn;

    [ObservableProperty]
    private bool _fullscreen;

    [ObservableProperty]
    private bool _autoStart;

    [ObservableProperty]
    private string _ipAddress;

    [ObservableProperty]
    private string _serverUrl;

    [ObservableProperty]
    private string _serverStatusText;

    [ObservableProperty]
    private bool _isServerRunning;

    public ObservableCollection<ColorOption> ColorOptions { get; } = new()
    {
        new ColorOption("#FF0000", "Красный"),
        new ColorOption("#00FF00", "Зелёный"),
        new ColorOption("#0088FF", "Синий"),
        new ColorOption("#FFFF00", "Жёлтый"),
        new ColorOption("#FFFFFF", "Белый")
    };

    public event Action? OnSettingsSaved;

    public SettingsViewModel()
    {
        _settings = App.Settings;
        _server = App.Server;

        // Load current settings
        _port = _settings.Port.ToString();
        _authToken = _settings.AuthToken;
        _textSize = _settings.TextSize;
        _selectedColor = _settings.TextColor;
        _keepScreenOn = _settings.KeepScreenOn;
        _fullscreen = _settings.Fullscreen;
        _autoStart = _settings.AutoStart;

        UpdateServerInfo();

        // Subscribe to server events
        _server.OnServerStarted += _ => UpdateServerInfo();
        _server.OnServerStopped += UpdateServerInfo;
    }

    private void UpdateServerInfo()
    {
        IpAddress = $"IP адрес: {_settings.GetDeviceIpAddress()}";
        ServerUrl = $"URL: {_settings.GetServerUrl()}";
        IsServerRunning = _server.IsRunning;
        ServerStatusText = _server.IsRunning
            ? $"Статус: запущен (порт {_server.Port})"
            : "Статус: остановлен";
    }

    [RelayCommand]
    private async void StartServer()
    {
        try
        {
            await _server.StartAsync();
            UpdateServerInfo();
        }
        catch (Exception ex)
        {
            ServerStatusText = $"Ошибка: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StopServer()
    {
        _server.Stop();
        UpdateServerInfo();
    }

    [RelayCommand]
    private void SelectColor(string color)
    {
        SelectedColor = color;
    }

    [RelayCommand]
    private void Save()
    {
        // Validate port
        if (!int.TryParse(Port, out var port) || port < 1024 || port > 65535)
        {
            ServerStatusText = "Ошибка: порт должен быть от 1024 до 65535";
            return;
        }

        // Validate token
        if (string.IsNullOrWhiteSpace(AuthToken))
        {
            ServerStatusText = "Ошибка: токен не может быть пустым";
            return;
        }

        var portChanged = port != _settings.Port;

        // Save settings
        _settings.Port = port;
        _settings.AuthToken = AuthToken;
        _settings.TextSize = TextSize;
        _settings.TextColor = SelectedColor;
        _settings.KeepScreenOn = KeepScreenOn;
        _settings.Fullscreen = Fullscreen;
        _settings.AutoStart = AutoStart;

        // Restart server if port changed and running
        if (portChanged && _server.IsRunning)
        {
            _server.Restart();
        }

        UpdateServerInfo();
        OnSettingsSaved?.Invoke();
    }
}

public class ColorOption
{
    public string Color { get; }
    public string Name { get; }
    public IBrush Brush { get; }

    public ColorOption(string color, string name)
    {
        Color = color;
        Name = name;
        Brush = new SolidColorBrush(Avalonia.Media.Color.Parse(color));
    }
}
