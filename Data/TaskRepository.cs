using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using todolist.Models;
using todolist.Services;

namespace todolist.Data
{
    public class TaskRepository : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ObservableCollection<TaskItem>> GetAllTasksAsync()
        {
            var tasks = await _context.Tasks
                .Include(t => t.Subtasks)
                .OrderBy(t => t.CreatedDate)
                .ToListAsync();

            return new ObservableCollection<TaskItem>(tasks);
        }

        public async Task<TaskItem> AddTaskAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Subtasks)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<SubTask> AddSubTaskAsync(SubTask subTask)
        {
            _context.Subtasks.Add(subTask);
            await _context.SaveChangesAsync();
            return subTask;
        }

        public async Task UpdateSubTaskAsync(SubTask subTask)
        {
            _context.Subtasks.Update(subTask);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSubTaskAsync(int id)
        {
            var subTask = await _context.Subtasks.FindAsync(id);
            if (subTask != null)
            {
                _context.Subtasks.Remove(subTask);
                await _context.SaveChangesAsync();
            }
        }
    }
}
