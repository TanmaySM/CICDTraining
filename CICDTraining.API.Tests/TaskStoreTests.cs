namespace CICDTraining.API.Test
{
    public class TaskStoreTests
    {
        [Fact]
        public void VerifyGetAllTasksReturnsEmptyList()
        {
            // Arrange
            var taskStore = new CICDTraining.API.Stores.TaskStore();

            // Act
            var tasks = taskStore.GetAllTasks();

            // Assert
            Assert.Empty(tasks);
        }

        [Fact]
        public void VerifyAddTaskAddsTask()
        {
            // Arrange
            var taskStore = new CICDTraining.API.Stores.TaskStore();
            var task = new CICDTraining.API.Models.MyTask
            {
                TaskName = "Test Task",
                DueDate = DateTime.UtcNow.AddDays(1),
                IsDone = false
            };
            // Act
            var added = taskStore.TryAddTask(task);
            var retrievedTask = taskStore.GetTask(task.TaskId);
            // Assert
            Assert.True(added);
            Assert.NotNull(retrievedTask);
            Assert.Equal(task.TaskId, retrievedTask?.TaskId);
            Assert.Equal(task.TaskName, retrievedTask?.TaskName);
        }

        [Fact]
        public void VerifyRemoveTaskRemovesTask()
        {
            // Arrange
            var taskStore = new CICDTraining.API.Stores.TaskStore();
            var task = new CICDTraining.API.Models.MyTask
            {
                TaskName = "Test Task",
                DueDate = DateTime.UtcNow.AddDays(1),
                IsDone = false
            };
            taskStore.TryAddTask(task);
            // Act
            var removed = taskStore.RemoveTask(task.TaskId);
            var retrievedTask = taskStore.GetTask(task.TaskId);
            // Assert
            Assert.True(removed);
            Assert.Null(retrievedTask);
        }

        [Fact]
        public void VerifyAddTaskRejectsDuplicateId()
        {
            var taskStore = new CICDTraining.API.Stores.TaskStore();
            var taskId = Guid.NewGuid();
            var firstTask = new CICDTraining.API.Models.MyTask { TaskId = taskId, TaskName = "First Task" };
            var duplicateTask = new CICDTraining.API.Models.MyTask { TaskId = taskId, TaskName = "Duplicate Task" };

            var firstAdded = taskStore.TryAddTask(firstTask);
            var duplicateAdded = taskStore.TryAddTask(duplicateTask);

            Assert.True(firstAdded);
            Assert.False(duplicateAdded);
            Assert.Same(firstTask, taskStore.GetTask(taskId));
        }
    }
}
