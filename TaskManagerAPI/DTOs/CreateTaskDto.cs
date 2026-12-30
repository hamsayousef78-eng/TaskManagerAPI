
using TaskManagerAPI.Models;
namespace TaskManagerAPI.DTOs
{
    public class CreateTaskDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskItemPriority Priority { get; set; }
    }
}
