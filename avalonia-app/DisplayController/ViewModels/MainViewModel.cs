using System;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DisplayController.Models;
using DisplayController.Services;

namespace DisplayController.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly SettingsService _settings;
    private readonly DisplayHttpServer _server;

    [ObservableProperty]
    private string _line1 = "";

    [ObservableProperty]
    private string _line2 = "";

    [ObservableProperty]
    private string _line3 = "";

    [ObservableProperty]
    private string _line4 = "";

    [ObservableProperty]
    private string _line5 = "";

    [ObservableProperty]
    private bool _isServerRunning;

    [ObservableProperty]
    private string _serverStatus = "Сервер остановлен";

    [ObservableProperty]
    private IBrush _statusIndicatorColor = Brushes.Red;

    [ObservableProperty]
    private bool _isStatusBarVisible;

    [ObservableProperty]
    private int _textSize = 22;

    [ObservableProperty]
    private IBrush _textColor = Brushes.Red;

    [ObservableProperty]
    private bool _isSettingsOpen;

    public MainViewModel()
    {
        _settings = App.Settings;
        _server = App.Server;

        // Apply settings
        TextSize = _settings.TextSize;
        TextColor = new SolidColorBrush(Color.Parse(_settings.TextColor));

        // Subscribe to server events
        _server.OnDisplayUpdate += OnDisplayUpdate;
        _server.OnDisplayClear += OnDisplayClear;
        _server.OnServerStarted += OnServerStarted;
        _server.OnServerStopped += OnServerStopped;
        _server.OnServerError += OnServerError;

        // Update initial state
        if (_server.IsRunning)
        {
            IsServerRunning = true;
            ServerStatus = $"Сервер запущен на порту {_server.Port}";
            StatusIndicatorColor = Brushes.LimeGreen;
        }
    }

    private void OnDisplayUpdate(DataModel data)
    {
        Line1 = data.Line1?.Text ?? "";
        Line2 = data.Line2?.Text ?? "";
        Line3 = data.Line3?.Text ?? "";
        Line4 = data.Line4?.Text ?? "";
        Line5 = data.Line5?.Text ?? "";
    }

    private void OnDisplayClear()
    {
        Line1 = Line2 = Line3 = Line4 = Line5 = "";
    }

    private void OnServerStarted(int port)
    {
        IsServerRunning = true;
        ServerStatus = $"Сервер запущен на порту {port}";
        StatusIndicatorColor = Brushes.LimeGreen;
    }

    private void OnServerStopped()
    {
        IsServerRunning = false;
        ServerStatus = "Сервер остановлен";
        StatusIndicatorColor = Brushes.Red;
    }

    private void OnServerError(string error)
    {
        ServerStatus = $"Ошибка: {error}";
    }

    [RelayCommand]
    private void ToggleStatusBar()
    {
        IsStatusBarVisible = !IsStatusBarVisible;
    }

    [RelayCommand]
    private void ShowStatusBarTemporarily()
    {
        IsStatusBarVisible = true;
        // In a real app, you'd use a timer to hide it after 3 seconds
    }

    [RelayCommand]
    private void OpenSettings()
    {
        IsSettingsOpen = true;
    }

    [RelayCommand]
    private void CloseSettings()
    {
        IsSettingsOpen = false;
        // Refresh settings
        TextSize = _settings.TextSize;
        TextColor = new SolidColorBrush(Color.Parse(_settings.TextColor));
    }

    public void ApplySettings()
    {
        TextSize = _settings.TextSize;
        TextColor = new SolidColorBrush(Color.Parse(_settings.TextColor));
    }
}
