using TaskManagerAPI.Models;

namespace TaskManagerAPI.DTOs
{
    public class TaskItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreateAdt { get; set; } 
        public TaskItemStatus Status { get; set; } 
        public TaskItemPriority Priority { get; set; } 
    }
}
