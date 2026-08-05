using System.Collections.Concurrent;

namespace CICDTraining.API.Stores
{
    public class TaskStore : ITaskStore
    {
        private readonly ConcurrentDictionary<Guid, Models.MyTask> _tasks = new();

        public bool TryAddTask(Models.MyTask task)
        {
            return _tasks.TryAdd(task.TaskId, task);
        }

        public bool RemoveTask(Guid taskId)
        {
            return _tasks.TryRemove(taskId, out _);
        }

        public Models.MyTask? GetTask(Guid taskId)
        {
            _tasks.TryGetValue(taskId, out var task);
            return task;
        }

        public IReadOnlyCollection<Models.MyTask> GetAllTasks()
        {
            return _tasks.Values.ToArray();
        }
    }
}
