namespace WorkTimer.Api.Models;

public class TaskItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Finished { get; set; }
    public int Time { get; set; }
}
