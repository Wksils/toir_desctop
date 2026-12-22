using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Desktop.Models;

namespace Desktop.Services;

public class ApiService
{
    public static ApiService Instance { get; } = new();

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:5018/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public string? Token { get; private set; }
    public UserInfo? CurrentUser { get; private set; }
    public string? SavedPasswordHashForUnlock { get; set; }

    private static string SessionFilePath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "toir_session.json");

    public void SetSession(string token, UserInfo user, bool rememberMe)
    {
        Token = token;
        CurrentUser = user;
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (rememberMe)
        {
            var json = JsonSerializer.Serialize(new LoginResponse { AccessToken = token, User = user });
            File.WriteAllText(SessionFilePath, json);
        }
    }

    public bool TryRestoreSession()
    {
        if (!File.Exists(SessionFilePath)) return false;
        try
        {
            var saved = JsonSerializer.Deserialize<LoginResponse>(File.ReadAllText(SessionFilePath), JsonOpts);
            if (saved is null || string.IsNullOrWhiteSpace(saved.AccessToken)) return false;
            SetSession(saved.AccessToken, saved.User, false);
            return true;
        }
        catch { return false; }
    }

    public void Logout()
    {
        Token = null;
        CurrentUser = null;
        _http.DefaultRequestHeaders.Authorization = null;
        if (File.Exists(SessionFilePath)) File.Delete(SessionFilePath);
    }

    public async Task<T> GetAsync<T>(string url)
    {
        var resp = await _http.GetAsync(url);
        return await ParseResponseAsync<T>(resp);
    }

    public async Task<T> PostAsync<T>(string url, object? body = null)
    {
        var resp = body is null
            ? await _http.PostAsync(url, null)
            : await _http.PostAsJsonAsync(url, body);
        return await ParseResponseAsync<T>(resp);
    }

    public async Task<byte[]> DownloadBytesAsync(string relativeUrl)
    {
        return await _http.GetByteArrayAsync(relativeUrl.TrimStart('/'));
    }

    private static async Task<T> ParseResponseAsync<T>(HttpResponseMessage resp)
    {
        var raw = await resp.Content.ReadAsStringAsync();
        string? fallbackMessage = null;
        ApiResponse<T>? parsed = null;
        try
        {
            parsed = JsonSerializer.Deserialize<ApiResponse<T>>(raw, JsonOpts);
        }
        catch (JsonException)
        {
            fallbackMessage = string.IsNullOrWhiteSpace(raw)
                ? $"Ошибка сервера ({(int)resp.StatusCode} {resp.ReasonPhrase})"
                : $"Ошибка {(int)resp.StatusCode}: {(raw.Length > 200 ? raw[..200] + "..." : raw)}";
        }

        if (!resp.IsSuccessStatusCode || parsed is null || !parsed.Success)
        {
            var msg = parsed?.Message;
            if (string.IsNullOrWhiteSpace(msg))
                msg = $"Ошибка сервера ({(int)resp.StatusCode})";
            throw new Exception(msg);
        }

        return parsed.Data!;
    }
}