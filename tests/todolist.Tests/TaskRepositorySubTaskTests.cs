using Microsoft.EntityFrameworkCore;
using todolist.Data;
using todolist.Models;
using Xunit;

namespace todolist.Tests
{
    public class TaskRepositorySubTaskTests : IDisposable
    {
        private readonly TestDb _db = new();
        private readonly TaskItem _task = new()
        {
            Title = "Parent task",
            Description = string.Empty,
            Color = TaskPalette.Blue.Name,
            CreatedDate = DateTime.UtcNow
        };

        public TaskRepositorySubTaskTests()
        {
            _db.Context.Tasks.Add(_task);
            _db.Context.SaveChanges();
        }

        public void Dispose() => _db.DisposeAsync().AsTask().GetAwaiter().GetResult();

        [Fact]
        public async Task AddSubTaskAsync_PersistsSubTaskWithParent()
        {
            var subTask = new SubTask { Title = "step 1", TaskId = _task.Id };

            var added = await _db.Repo.AddSubTaskAsync(subTask);

            Assert.Same(subTask, added);
            Assert.True(added.Id > 0);
            var stored = await _db.Context.Subtasks.AsNoTracking().SingleAsync();
            Assert.Equal("step 1", stored.Title);
            Assert.Equal(_task.Id, stored.TaskId);
        }

        [Fact]
        public async Task UpdateSubTaskAsync_SavesChangedProperties()
        {
            var subTask = new SubTask { Title = "old title", TaskId = _task.Id };
            _db.Context.Subtasks.Add(subTask);
            await _db.Context.SaveChangesAsync();

            subTask.Title = "new title";
            subTask.IsCompleted = true;
            await _db.Repo.UpdateSubTaskAsync(subTask);

            var stored = await _db.Context.Subtasks.AsNoTracking().SingleAsync();
            Assert.Equal("new title", stored.Title);
            Assert.True(stored.IsCompleted);
        }

        [Fact]
        public async Task DeleteSubTaskAsync_RemovesSubTask()
        {
            var subTask = new SubTask { Title = "step 1", TaskId = _task.Id };
            _db.Context.Subtasks.Add(subTask);
            await _db.Context.SaveChangesAsync();

            await _db.Repo.DeleteSubTaskAsync(subTask.Id);

            Assert.Equal(0, await _db.Context.Subtasks.AsNoTracking().CountAsync());
            Assert.Equal(1, await _db.Context.Tasks.AsNoTracking().CountAsync());
        }

        [Fact]
        public async Task DeleteSubTaskAsync_UnknownId_DoesNotThrow()
        {
            var subTask = new SubTask { Title = "step 1", TaskId = _task.Id };
            _db.Context.Subtasks.Add(subTask);
            await _db.Context.SaveChangesAsync();

            await _db.Repo.DeleteSubTaskAsync(int.MaxValue);

            Assert.Equal(1, await _db.Context.Subtasks.AsNoTracking().CountAsync());
        }
    }
}
