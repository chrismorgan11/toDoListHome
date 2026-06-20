using System.ComponentModel.DataAnnotations;

namespace ToDoListHome.Models;

public enum TodoStatus
{
    Open,
    InProgress,
    Closed
}

public class TodoItem
{
    public int Id { get; set; }

    [Required, MaxLength(500)]
    public string Task { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Dependencies { get; set; }

    public TodoStatus Status { get; set; } = TodoStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime StatusUpdatedAt { get; set; } = DateTime.UtcNow;
}
