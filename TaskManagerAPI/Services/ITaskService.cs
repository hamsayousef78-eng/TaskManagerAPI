using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Services
{
    public interface ITaskService
    {
        List<TaskItemDto> GetAllTasks(string userId);
        TaskItemDto GetTaskById(int id, string userId);
        TaskItemDto CreateTask(CreateTaskDto task, string userId);
        bool updateTask(int id, UpdateTaskDto task, string userId);

        bool deleteTask(int id, string userId);


    }
}
