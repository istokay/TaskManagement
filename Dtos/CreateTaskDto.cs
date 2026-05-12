using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Dtos;

public class CreateTaskDto
{
    [Required]
    [MaxLength(100)]
    public required string Title { get; set; }
    public required string Description { get; set; }
}