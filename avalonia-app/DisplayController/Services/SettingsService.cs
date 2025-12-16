using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Json;

namespace DisplayController.Services;

/// <summary>
/// Service for managing application settings
/// Uses JSON file on desktop, preferences on mobile
/// </summary>
public class SettingsService
{
    private const string SettingsFileName = "settings.json";
    private readonly string _settingsPath;
    private SettingsData _settings;

    // Defaults - compatible with original C# app
    public const int DefaultPort = 9854;
    public const string DefaultAuthToken = "A1545fe1ew484897we31efKL9";
    public const int DefaultTextSize = 22;
    public const string DefaultTextColor = "#FF0000";

    public SettingsService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(appData, "DisplayController");
        Directory.CreateDirectory(appFolder);
        _settingsPath = Path.Combine(appFolder, SettingsFileName);

        _settings = Load();
    }

    public int Port
    {
        get => _settings.Port;
        set { _settings.Port = value; Save(); }
    }

    public string AuthToken
    {
        get => _settings.AuthToken;
        set { _settings.AuthToken = value; Save(); }
    }

    public int TextSize
    {
        get => _settings.TextSize;
        set { _settings.TextSize = value; Save(); }
    }

    public string TextColor
    {
        get => _settings.TextColor;
        set { _settings.TextColor = value; Save(); }
    }

    public bool KeepScreenOn
    {
        get => _settings.KeepScreenOn;
        set { _settings.KeepScreenOn = value; Save(); }
    }

    public bool Fullscreen
    {
        get => _settings.Fullscreen;
        set { _settings.Fullscreen = value; Save(); }
    }

    public bool AutoStart
    {
        get => _settings.AutoStart;
        set { _settings.AutoStart = value; Save(); }
    }

    private SettingsData Load()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                var json = File.ReadAllText(_settingsPath);
                return JsonSerializer.Deserialize<SettingsData>(json) ?? new SettingsData();
            }
        }
        catch
        {
            // Ignore errors, use defaults
        }
        return new SettingsData();
    }

    private void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_settingsPath, json);
        }
        catch
        {
            // Ignore save errors
        }
    }

    public string GetDeviceIpAddress()
    {
        try
        {
            foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (networkInterface.OperationalStatus == OperationalStatus.Up &&
                    networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                {
                    foreach (var address in networkInterface.GetIPProperties().UnicastAddresses)
                    {
                        if (address.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            return address.Address.ToString();
                        }
                    }
                }
            }
        }
        catch
        {
            // Ignore
        }
        return "0.0.0.0";
    }

    public string GetServerUrl() => $"http://{GetDeviceIpAddress()}:{Port}";

    private class SettingsData
    {
        public int Port { get; set; } = DefaultPort;
        public string AuthToken { get; set; } = DefaultAuthToken;
        public int TextSize { get; set; } = DefaultTextSize;
        public string TextColor { get; set; } = DefaultTextColor;
        public bool KeepScreenOn { get; set; } = true;
        public bool Fullscreen { get; set; } = true;
        public bool AutoStart { get; set; } = true;
    }
}
