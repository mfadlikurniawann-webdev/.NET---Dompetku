using System.Text.Json;
using Microsoft.JSInterop;

namespace DompetKu.Web.Services;

/// <summary>Pembungkus kecil untuk localStorage browser: simpan/baca objek sebagai JSON.</summary>
public sealed class BrowserStorage(IJSRuntime js)
{
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", cancellationToken, key);
        if (string.IsNullOrWhiteSpace(json)) return default;
        try
        {
            return JsonSerializer.Deserialize<T>(json);
        }
        catch (JsonException)
        {
            return default; // data rusak / format lama -> anggap kosong
        }
    }

    public ValueTask SetAsync<T>(string key, T value, CancellationToken cancellationToken = default) =>
        js.InvokeVoidAsync("localStorage.setItem", cancellationToken, key, JsonSerializer.Serialize(value));

    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        js.InvokeVoidAsync("localStorage.removeItem", cancellationToken, key);
}
