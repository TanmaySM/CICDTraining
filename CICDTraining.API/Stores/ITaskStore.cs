using CICDTraining.API.Models;

namespace CICDTraining.API.Stores
{
    public interface ITaskStore
    {
        bool TryAddTask(MyTask task);
        IReadOnlyCollection<MyTask> GetAllTasks();
        MyTask? GetTask(Guid taskId);
        bool RemoveTask(Guid taskId);
    }
}
