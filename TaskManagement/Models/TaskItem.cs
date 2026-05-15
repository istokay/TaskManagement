using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Models;

public class TaskItem
{
    public Guid Id { get; set; }
    [Required]
    [MaxLength(100)]
    public required string Title { get; set; }
    public required string Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}