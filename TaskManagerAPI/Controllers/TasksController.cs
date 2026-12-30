using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace TaskManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]//ده معناه ان كل الدوال اللي جوه الكلاس ده محتاجه الشخص يكون عامل تسجيل دخول وبالتالي واخد توكن عشان اقدر اوصل ليها
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;//المتغير اللي من خلاله هقدر اوصل للدوال الموجوده في الكلاس اللي بيستخدم ال interface

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAllTasks()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;//جبت ال user id بتاع المستخدم من التوكن
            var tasks = _service.GetAllTasks(userId);//بتجيب المهام بتاع المستخدم ده بس
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var task = _service.GetTaskById(id,userId);
            if(task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }
        [HttpPost]
        public IActionResult CreateTask(CreateTaskDto task)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var taskItem = _service.CreateTask(task, userId);
            return Created($"/api/task/{taskItem.Id}", taskItem);   
        }
        [HttpPut]
        public IActionResult updateTask(int id, UpdateTaskDto task)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var updated = _service.updateTask(id, task, userId);
            if (!updated )
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult deleteTask(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var deleted = _service.deleteTask(id, userId);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
