using CICDTraining.API.Models;
using CICDTraining.API.Stores;
using Microsoft.AspNetCore.Mvc;

namespace CICDTraining.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MyTaskController(ITaskStore taskStore) : ControllerBase
    {
        [HttpGet]
        public IEnumerable<MyTask> Get()
        {
            return taskStore.GetAllTasks();
        }

        [HttpGet("{taskId}")]
        public ActionResult<MyTask> Get(Guid taskId)
        {
            var task = taskStore.GetTask(taskId);
            if (task == null)
            {
                return NotFound();
            }
            return task;
        }

        [HttpPost]
        public ActionResult<MyTask> Post(MyTask task)
        {
            if (!taskStore.TryAddTask(task))
            {
                return Conflict($"A task with ID '{task.TaskId}' already exists.");
            }

            return CreatedAtAction(nameof(Get), new { taskId = task.TaskId }, task);
        }

        [HttpDelete("{taskId}")]
        public IActionResult Delete(Guid taskId)
        {
            var removed = taskStore.RemoveTask(taskId);
            if (!removed)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
