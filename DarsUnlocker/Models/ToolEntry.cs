namespace DarsUnlocker.Models;

public sealed class ToolEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string DisplayName { get; set; } = "New tool";
    public string ExecutablePath { get; set; } = "";
    public string Arguments { get; set; } = "";
}
