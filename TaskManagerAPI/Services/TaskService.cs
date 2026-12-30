using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Models;
namespace TaskManagerAPI.Services
{
    public class TaskService : ITaskService//الكلاس اللي بيطبق ال interface
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public List<TaskItemDto> GetAllTasks(string userId)
        {
            var tasks = _context.Tasks
                         .Where(t=>t.UserId == userId)//هتجيلي كل المهمات اللي user id بتاعها يساوي ال user id اللي جاي من التوكن
                         .ToList()
                         .Select(MapToDto)//هياخد كل مهمه من ال TaskItem ويحولها ل TaskItemDto
                         .ToList();
            return tasks;
        }

        public TaskItemDto GetTaskById(int id, string userId)
        {
            var task = _context.Tasks.FirstOrDefault(t=>t.Id==id && t.UserId == userId);//رثم المهمه وصاحب المهمه
            if(task == null)
            {
                return null;
            }
            return MapToDto(task);
        }
        public TaskItemDto CreateTask(CreateTaskDto task, string userId)
        {
            var taskItem = new TaskItem
            {
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                DueDate = task.DueDate,
                UserId = userId
            };
            _context.Add(taskItem);
            _context.SaveChanges();
            return MapToDto(taskItem);
        }
        public bool updateTask(int id, UpdateTaskDto task, string userId)
        {
            var taskItem = _context.Tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (taskItem == null)
            {
                return false;
            }
            taskItem.Title=task.Title;
            taskItem.Description = task.Description;
            taskItem.Priority = task.Priority;
            taskItem.Status = task.Status;
            taskItem.DueDate = task.DueDate;

            _context.SaveChanges();
            return true;
        }
        public bool deleteTask(int id, string userId)
        {
            var taskItem = _context.Tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (taskItem == null)
            {
                return false;
            }
            _context.Remove(taskItem);
            _context.SaveChanges();
            return true;
        }

        //عشان انقل بيانات من ال TaskItem لل TaskItemDto
        private TaskItemDto MapToDto(TaskItem task)
        {
            return new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreateAdt = task.CreateAdt
            };
        }
    }
}
