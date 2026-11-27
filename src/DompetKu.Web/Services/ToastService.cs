namespace DompetKu.Web.Services;

public enum ToastKind { Success, Error, Info }

public sealed record Toast(Guid Id, string Message, ToastKind Kind, string? ActionLabel, Func<Task>? Action);

/// <summary>Notifikasi kecil di pojok layar, opsional dengan tombol aksi (mis. "Urungkan").</summary>
public sealed class ToastService
{
    private const int MaxVisible = 3;
    private readonly List<Toast> _toasts = [];

    public event Action? Changed;

    public IReadOnlyList<Toast> Toasts => _toasts;

    public void Show(string message, ToastKind kind = ToastKind.Success, string? actionLabel = null, Func<Task>? action = null)
    {
        var toast = new Toast(Guid.NewGuid(), message, kind, actionLabel, action);
        _toasts.Add(toast);
        if (_toasts.Count > MaxVisible) _toasts.RemoveAt(0);
        Changed?.Invoke();

        _ = DismissLaterAsync(toast.Id, action is null ? 3500 : 7000);
    }

    public void Dismiss(Guid id)
    {
        if (_toasts.RemoveAll(t => t.Id == id) > 0) Changed?.Invoke();
    }

    private async Task DismissLaterAsync(Guid id, int milliseconds)
    {
        await Task.Delay(milliseconds);
        Dismiss(id);
    }
}
