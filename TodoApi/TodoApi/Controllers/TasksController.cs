//using Microsoft.AspNetCore.Mvc;
//using TodoApi.Models;

//namespace TodoApi.Controllers
//{
//    [ApiController]
//    [Route("api/tasks")]
//    public class TasksController : ControllerBase
//    {
//        private static List<TaskItem> tasks =
//        [
//            new TaskItem
//            {
//                Id = 1,
//                TaskName = "Create VM"
//            },
//            new TaskItem
//            {
//                Id = 2,
//                TaskName = "Test VM"
//            }
//        ];

//        [HttpGet]
//        public IActionResult GetTasks()
//        {
//            return Ok(tasks);
//        }

//        [HttpPost]
//        public IActionResult AddTask(TaskItem newTask)
//        {
//            newTask.Id = tasks.Count + 1;

//            tasks.Add(newTask);

//            return Ok(newTask);
//        }
//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly TodoDbContext _context;

        public TasksController(TodoDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await _context.Tasks.ToListAsync();

            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(TaskItem newTask)
        {
            if (string.IsNullOrWhiteSpace(newTask.TaskName))
            {
                return BadRequest("Task name is required");
            }

            _context.Tasks.Add(newTask);

            await _context.SaveChangesAsync();

            return Ok(newTask);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();

            return Ok();
        }

    }
}