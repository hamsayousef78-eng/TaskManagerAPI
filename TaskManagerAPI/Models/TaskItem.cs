namespace TaskManagerAPI.Models
{
    public enum TaskItemStatus
    {
        Pending,
        InProgress,
        Completed
    }
    public enum TaskItemPriority
    {
        Low,
        Medium,
        High
    }
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }//تاريخ التسليم
        public DateTime CreateAdt { get; set; }=DateTime.UtcNow;//وقت انشاء المهمه
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
        public TaskItemPriority Priority { get; set; } = TaskItemPriority.Medium;
        public string? UserId { get; set; } 
    }
}
