using System.Collections.ObjectModel;
using todolist.Models;

namespace todolist.Services
{
    public interface ITaskService
    {
        Task<ObservableCollection<TaskItem>> GetAllTasksAsync();
        Task<TaskItem> AddTaskAsync(TaskItem task);
        Task UpdateTaskAsync(TaskItem task);
        Task DeleteTaskAsync(int id);

        Task<SubTask> AddSubTaskAsync(SubTask subTask);
        Task UpdateSubTaskAsync(SubTask subTask);
        Task DeleteSubTaskAsync(int id);
    }
}
