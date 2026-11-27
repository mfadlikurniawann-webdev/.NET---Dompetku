using Microsoft.JSInterop;

namespace DompetKu.Web.Services;

/// <summary>Fitur browser yang tidak tersedia di C#: tema, unduh file, scroll. Implementasinya di wwwroot/js/app.js.</summary>
public sealed class BrowserInterop(IJSRuntime js)
{
    public ValueTask<string> GetThemeAsync() => js.InvokeAsync<string>("dompetku.theme.get");

    public ValueTask SetThemeAsync(string theme) => js.InvokeVoidAsync("dompetku.theme.set", theme);

    public ValueTask DownloadAsync(string fileName, string mimeType, string content) =>
        js.InvokeVoidAsync("dompetku.download", fileName, mimeType, content);

    public ValueTask ScrollToTopAsync() => js.InvokeVoidAsync("dompetku.scrollToTop");
}
