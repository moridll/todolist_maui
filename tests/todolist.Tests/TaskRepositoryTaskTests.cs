using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using todolist.Data;
using todolist.Models;
using Xunit;

namespace todolist.Tests
{
    public class TaskRepositoryTaskTests : IDisposable
    {
        private readonly TestDb _db = new();

        public void Dispose() => _db.DisposeAsync().AsTask().GetAwaiter().GetResult();

        private static TaskItem CreateTask(string title = "Buy milk", DateTime? created = null) => new()
        {
            Title = title,
            Description = "2 liters",
            Color = TaskPalette.Red.Name,
            IsCompleted = false,
            CreatedDate = created ?? DateTime.UtcNow
        };

        [Fact]
        public async Task GetAllTasksAsync_EmptyDb_ReturnsEmptyCollection()
        {
            var result = await _db.Repo.GetAllTasksAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllTasksAsync_ReturnsPersistedTasks()
        {
            _db.Context.Tasks.Add(CreateTask());
            await _db.Context.SaveChangesAsync();

            var result = await _db.Repo.GetAllTasksAsync();

            Assert.Single(result);
            Assert.Equal("Buy milk", result[0].Title);
        }

        [Fact]
        public async Task GetAllTasksAsync_ReturnsTasksOrderedByCreatedDateAscending()
        {
            var baseDate = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
            _db.Context.Tasks.AddRange(
                CreateTask("third", baseDate.AddHours(2)),
                CreateTask("first", baseDate),
                CreateTask("second", baseDate.AddHours(1)));
            await _db.Context.SaveChangesAsync();

            var result = await _db.Repo.GetAllTasksAsync();

            Assert.Equal(new[] { "first", "second", "third" }, result.Select(t => t.Title));
        }

        [Fact]
        public async Task GetAllTasksAsync_IncludesSubtasks()
        {
            var task = CreateTask();
            task.Subtasks.Add(new SubTask { Title = "step 1", TaskId = 0 });
            _db.Context.Tasks.Add(task);
            await _db.Context.SaveChangesAsync();

            var result = await _db.Repo.GetAllTasksAsync();

            var loaded = result.Single();
            Assert.Single(loaded.Subtasks);
            Assert.Equal("step 1", loaded.Subtasks[0].Title);
        }

        [Fact]
        public async Task AddTaskAsync_PersistsTaskAndAssignsId()
        {
            var task = CreateTask();

            var added = await _db.Repo.AddTaskAsync(task);

            Assert.Same(task, added);
            Assert.True(added.Id > 0);
            var stored = await _db.Context.Tasks.AsNoTracking().SingleAsync();
            Assert.Equal("Buy milk", stored.Title);
        }

        [Fact]
        public async Task AddTaskAsync_PersistsSubtasks()
        {
            var task = CreateTask();
            task.Subtasks.Add(new SubTask { Title = "step 1" });
            task.Subtasks.Add(new SubTask { Title = "step 2" });

            await _db.Repo.AddTaskAsync(task);

            var stored = await _db.Context.Subtasks.AsNoTracking().ToListAsync();
            Assert.Equal(new[] { "step 1", "step 2" }, stored.Select(s => s.Title).ToArray());
        }

        [Fact]
        public async Task UpdateTaskAsync_SavesChangedProperties()
        {
            var task = CreateTask();
            _db.Context.Tasks.Add(task);
            await _db.Context.SaveChangesAsync();

            task.Title = "Buy bread";
            task.IsCompleted = true;
            task.Color = TaskPalette.Green.Name;
            await _db.Repo.UpdateTaskAsync(task);

            var stored = await _db.Context.Tasks.AsNoTracking().SingleAsync();
            Assert.Equal("Buy bread", stored.Title);
            Assert.True(stored.IsCompleted);
            Assert.Equal("Green", stored.Color);
        }

        [Fact]
        public async Task UpdateTaskAsync_UpdatesSubtasksCollection()
        {
            var task = CreateTask();
            task.Subtasks.Add(new SubTask { Title = "step 1" });
            _db.Context.Tasks.Add(task);
            await _db.Context.SaveChangesAsync();

            var loaded = await _db.Context.Tasks.Include(t => t.Subtasks).SingleAsync();
            var removed = loaded.Subtasks[0];
            loaded.Subtasks.Remove(removed);
            loaded.Subtasks.Add(new SubTask { Title = "step 2", TaskId = loaded.Id });
            await _db.Repo.UpdateTaskAsync(loaded);

            var stored = await _db.Context.Subtasks.AsNoTracking().ToListAsync();
            Assert.Single(stored);
            Assert.Equal("step 2", stored[0].Title);
        }

        [Fact]
        public async Task DeleteTaskAsync_RemovesTaskAndCascadesSubtasks()
        {
            var task = CreateTask();
            task.Subtasks.Add(new SubTask { Title = "step 1" });
            _db.Context.Tasks.Add(task);
            await _db.Context.SaveChangesAsync();

            var taskId = task.Id;
            var subtaskId = task.Subtasks[0].Id;
            Assert.True(subtaskId > 0);

            await _db.Repo.DeleteTaskAsync(taskId);

            var tasks = await _db.Context.Tasks.AsNoTracking().CountAsync();
            var subtasks = await _db.Context.Subtasks.AsNoTracking().CountAsync();
            Assert.Equal(0, tasks);
            Assert.Equal(0, subtasks);
        }

        [Fact]
        public async Task DeleteTaskAsync_UnknownId_DoesNotThrow()
        {
            var task = CreateTask();
            _db.Context.Tasks.Add(task);
            await _db.Context.SaveChangesAsync();

            await _db.Repo.DeleteTaskAsync(int.MaxValue);

            Assert.Equal(1, await _db.Context.Tasks.AsNoTracking().CountAsync());
        }
    }
}
