using CICDTraining.API.Controllers;
using CICDTraining.API.Models;
using CICDTraining.API.Stores;
using Microsoft.AspNetCore.Mvc;

namespace CICDTraining.API.Tests;

public class MyTaskControllerTests
{
    [Fact]
    public void PostReturnsCreatedWhenTaskIsNew()
    {
        var store = new FakeTaskStore { AddResult = true };
        var controller = new MyTaskController(store);
        var task = new MyTask { TaskName = "Test Task" };

        var result = controller.Post(task);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(MyTaskController.Get), created.ActionName);
        Assert.Same(task, created.Value);
        Assert.Same(task, store.LastAddedTask);
    }

    [Fact]
    public void PostReturnsConflictWhenTaskIdAlreadyExists()
    {
        var controller = new MyTaskController(new FakeTaskStore { AddResult = false });

        var result = controller.Post(new MyTask { TaskName = "Duplicate Task" });

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public void GetReturnsNotFoundWhenTaskDoesNotExist()
    {
        var controller = new MyTaskController(new FakeTaskStore());

        var result = controller.Get(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result.Result);
    }

    private sealed class FakeTaskStore : ITaskStore
    {
        public bool AddResult { get; init; }
        public MyTask? LastAddedTask { get; private set; }

        public bool TryAddTask(MyTask task)
        {
            LastAddedTask = task;
            return AddResult;
        }

        public IReadOnlyCollection<MyTask> GetAllTasks() => [];
        public MyTask? GetTask(Guid taskId) => null;
        public bool RemoveTask(Guid taskId) => false;
    }
}
