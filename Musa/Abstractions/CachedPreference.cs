namespace Musa.Abstractions;

public enum CachedWindowState
{
    Normal,
    Minimized
}

public record class CachedPreference
{
    public InputType InputMode {get; set; }
    public string? FontName { get; set; } = "";
    public int? WindowX { get; set; }
    public int? WindowY { get; set; }
    public CachedWindowState? WindowState { get; set; } = CachedWindowState.Normal;
}