using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using DisplayController.Models;

namespace DisplayController.Services;

/// <summary>
/// HTTP Server for Display Controller using HttpListener
/// Compatible with original C# DisplayControllerApp protocol
/// </summary>
public class DisplayHttpServer : IDisposable
{
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly SettingsService _settings;
    private readonly object _dataLock = new();

    private DataModel _currentData = DataModel.Empty();

    public bool IsRunning => _listener?.IsListening ?? false;
    public int Port { get; private set; }

    // Events
    public event Action<DataModel>? OnDisplayUpdate;
    public event Action? OnDisplayClear;
    public event Action<int>? OnServerStarted;
    public event Action? OnServerStopped;
    public event Action<string>? OnServerError;
    public event Action<string, string, string>? OnRequestReceived;

    public DisplayHttpServer(SettingsService settings)
    {
        _settings = settings;
    }

    public DataModel CurrentData
    {
        get { lock (_dataLock) return _currentData; }
        set { lock (_dataLock) _currentData = value; }
    }

    public async Task StartAsync()
    {
        if (IsRunning) return;

        try
        {
            Port = _settings.Port;
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://*:{Port}/");
            _listener.Start();

            _cts = new CancellationTokenSource();
            _ = Task.Run(() => ListenAsync(_cts.Token));

            Dispatcher.UIThread.Post(() => OnServerStarted?.Invoke(Port));
        }
        catch (Exception ex)
        {
            Dispatcher.UIThread.Post(() => OnServerError?.Invoke(ex.Message));
            throw;
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _listener?.Stop();
        _listener?.Close();
        _listener = null;
        Dispatcher.UIThread.Post(() => OnServerStopped?.Invoke());
    }

    public void Restart()
    {
        Stop();
        _ = StartAsync();
    }

    private async Task ListenAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _listener?.IsListening == true)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                _ = Task.Run(() => HandleRequestAsync(context), ct);
            }
            catch (HttpListenerException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (Exception ex)
            {
                Dispatcher.UIThread.Post(() => OnServerError?.Invoke(ex.Message));
            }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;
        var method = request.HttpMethod;
        var uri = request.Url?.AbsolutePath ?? "/";
        var clientIp = request.RemoteEndPoint?.Address.ToString() ?? "unknown";

        Dispatcher.UIThread.Post(() => OnRequestReceived?.Invoke(method, uri, clientIp));

        try
        {
            // Check authentication
            var authHeader = request.Headers["Authorization"];
            if (string.IsNullOrEmpty(authHeader))
            {
                response.AddHeader("WWW-Authenticate", "Bearer");
                await SendResponseAsync(response, 401, "Missing Authorization header");
                return;
            }

            if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ||
                authHeader.Substring(7) != _settings.AuthToken)
            {
                await SendResponseAsync(response, 403, "Invalid Authorization token");
                return;
            }

            // Route request
            var (statusCode, contentType, content) = uri.ToLowerInvariant() switch
            {
                "/set" when method == "POST" => await HandleSetAsync(request),
                "/get" when method == "GET" => HandleGet(),
                "/clear" when method == "POST" => HandleClear(),
                "/status" when method == "GET" => HandleStatus(),
                _ => (404, "text/plain", "404 - Страница не найдена")
            };

            await SendResponseAsync(response, statusCode, content, contentType);
        }
        catch (Exception ex)
        {
            await SendResponseAsync(response, 500, $"Server error: {ex.Message}");
        }
        finally
        {
            response.Close();
        }
    }

    private async Task<(int, string, string)> HandleSetAsync(HttpListenerRequest request)
    {
        try
        {
            if (request.ContentLength64 == 0)
            {
                return (200, "text/plain", "Сервер получил пустой запрос: POST /set");
            }

            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(body))
            {
                return (200, "text/plain", "Сервер получил пустой запрос: POST /set");
            }

            var data = JsonSerializer.Deserialize<DataModel>(body);
            if (data == null)
            {
                return (200, "text/plain", "Сервер получил ошибочный запрос: null data");
            }

            lock (_dataLock)
            {
                _currentData = _currentData.MergeWith(data);
            }

            Dispatcher.UIThread.Post(() => OnDisplayUpdate?.Invoke(CurrentData));

            return (200, "text/plain", "Сервер получил корректный запрос: POST /set");
        }
        catch (JsonException ex)
        {
            return (200, "text/plain", $"Сервер получил ошибочный запрос: {ex.Message}");
        }
    }

    private (int, string, string) HandleGet()
    {
        var json = JsonSerializer.Serialize(CurrentData);
        return (200, "application/json; charset=utf-8", json);
    }

    private (int, string, string) HandleClear()
    {
        lock (_dataLock)
        {
            _currentData = DataModel.Empty();
        }

        Dispatcher.UIThread.Post(() => OnDisplayClear?.Invoke());

        return (200, "text/plain", "OK");
    }

    private (int, string, string) HandleStatus()
    {
        var status = new
        {
            status = "running",
            port = Port,
            version = "1.0-avalonia"
        };
        return (200, "application/json; charset=utf-8", JsonSerializer.Serialize(status));
    }

    private static async Task SendResponseAsync(HttpListenerResponse response, int statusCode, string content, string contentType = "text/plain; charset=utf-8")
    {
        response.StatusCode = statusCode;
        response.ContentType = contentType;

        var buffer = Encoding.UTF8.GetBytes(content);
        response.ContentLength64 = buffer.Length;

        await response.OutputStream.WriteAsync(buffer);
    }

    public void Dispose()
    {
        Stop();
        _cts?.Dispose();
    }
}
