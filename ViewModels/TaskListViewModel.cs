using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Maui.ApplicationModel;
using todolist.Models;
using todolist.Services;
using todolist.ViewModels.Base;

namespace todolist.ViewModels
{
    public class TaskListViewModel : ViewModelBase
    {
        private readonly ITaskService _taskService;

        private ObservableCollection<TaskItem> _tasks = new();
        private TaskItem? _selectedTask;
        private string _newTaskTitle = string.Empty;
        private string _newTaskDescription = string.Empty;
        private string _newTaskColor = TaskPalette.Gray.Name;
        private DateTime _newTaskDueDate = DateTime.Now;
        private string _filterText = string.Empty;
        private TaskItem? _editingTask;
        private string _newSubTaskTitle = string.Empty;
        private bool _isBusy;
        private string _statusMessage = string.Empty;
        private bool _suppressAutoPersist;

        private readonly HashSet<TaskItem> _subscribedTasks = new();
        private readonly HashSet<SubTask> _subscribedSubTasks = new();

        public TaskListViewModel(ITaskService taskService)
        {
            _taskService = taskService;

            LoadTasksCommand = new AsyncCommand(async () => await LoadTasksAsync(), CanLoadTasks);
            AddTaskCommand = new AsyncCommand(async () => await AddTaskAsync(), CanAddTask);
            DeleteTaskCommand = new AsyncCommand(async t => await DeleteTaskAsync(t), CanDeleteTask);
            ToggleCompletionCommand = new AsyncCommand(async () => await ToggleCompletionAsync(), CanToggleCompletion);
            FilterTasksCommand = new AsyncCommand(async () => await FilterTasksAsync(), CanFilterTasks);
            StartEditingCommand = new AsyncCommand(() => StartEditing(), CanStartEditing);
            SaveEditingCommand = new AsyncCommand(async () => await SaveEditingAsync(), CanSaveEditing);
            CancelEditingCommand = new AsyncCommand(() => CancelEditing(), CanCancelEditing);
            AddSubTaskCommand = new AsyncCommand(async () => await AddSubTaskAsync(), CanAddSubTask);
            DeleteSubTaskCommand = new AsyncCommand(async (sub) => await DeleteSubTaskAsync(sub), CanDeleteSubTask);

            StatusMessage = "Loading tasks...";
        }

        public ObservableCollection<TaskItem> Tasks
        {
            get => _tasks;
            set => SetProperty(ref _tasks, value);
        }

        public TaskItem? SelectedTask
        {
            get => _selectedTask;
            set
            {
                if (SetProperty(ref _selectedTask, value))
                {
                    _ = UpdateCommands();
                }
            }
        }

        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                if (SetProperty(ref _newTaskTitle, value))
                {
                    _ = UpdateCommands();
                }
            }
        }

        public string NewTaskDescription
        {
            get => _newTaskDescription;
            set
            {
                if (SetProperty(ref _newTaskDescription, value))
                {
                    _ = UpdateCommands();
                }
            }
        }

        public string NewTaskColor
        {
            get => _newTaskColor;
            set => SetProperty(ref _newTaskColor, value);
        }

        public DateTime NewTaskDueDate
        {
            get => _newTaskDueDate;
            set => SetProperty(ref _newTaskDueDate, value);
        }

        public IReadOnlyList<PaletteOption> ColorOptions => TaskPalette.All;

        public string[] ColorNames => TaskPalette.All.Select(p => p.Name).ToArray();

        public string FilterText
        {
            get => _filterText;
            set
            {
                if (SetProperty(ref _filterText, value))
                {
                    _ = UpdateCommands();
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    // Button enabled state depends on IsBusy, so commands must be
                    // re-evaluated whenever it changes.
                    _ = UpdateCommands();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public TaskItem? EditingTask
        {
            get => _editingTask;
            set
            {
                if (SetProperty(ref _editingTask, value))
                {
                    _ = UpdateCommands();
                }
            }
        }

        public string NewSubTaskTitle
        {
            get => _newSubTaskTitle;
            set
            {
                if (SetProperty(ref _newSubTaskTitle, value))
                {
                    _ = UpdateCommands();
                }
            }
        }

        public AsyncCommand LoadTasksCommand { get; }
        public AsyncCommand AddTaskCommand { get; }
        public AsyncCommand DeleteTaskCommand { get; }
        public AsyncCommand ToggleCompletionCommand { get; }
        public AsyncCommand FilterTasksCommand { get; }
        public AsyncCommand StartEditingCommand { get; }
        public AsyncCommand SaveEditingCommand { get; }
        public AsyncCommand CancelEditingCommand { get; }
        public AsyncCommand AddSubTaskCommand { get; }
        public AsyncCommand DeleteSubTaskCommand { get; }

        private async Task LoadTasksAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Loading tasks...";

                Tasks = await _taskService.GetAllTasksAsync();

                foreach (var task in Tasks)
                    SubscribeTask(task);

                StatusMessage = $"Loaded {Tasks.Count} task(s).";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading tasks: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddTaskAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Adding task...";

                var task = new TaskItem
                {
                    Title = NewTaskTitle,
                    Description = NewTaskDescription,
                    Color = NewTaskColor,
                    CreatedDate = DateTime.Now,
                    DueDate = NewTaskDueDate,
                    IsCompleted = false
                };

                await _taskService.AddTaskAsync(task);

                SubscribeTask(task);
                Tasks.Add(task);

                NewTaskTitle = string.Empty;
                NewTaskDescription = string.Empty;
                NewTaskColor = TaskPalette.Gray.Name;
                NewTaskDueDate = DateTime.Now;

                StatusMessage = "Task added successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error adding task: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteTaskAsync(object? parameter)
        {
            var task = parameter as TaskItem;
            if (task == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Deleting task...";

                await _taskService.DeleteTaskAsync(task.Id);
                Tasks.Remove(task);

                // Drop stale state that pointed at the deleted task, otherwise the
                // details panel keeps showing it and its buttons stay enabled.
                if (ReferenceEquals(SelectedTask, task))
                    SelectedTask = null;
                if (EditingTask != null && EditingTask.Id == task.Id)
                    EditingTask = null;

                StatusMessage = "Task deleted.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting task: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ToggleCompletionAsync()
        {
            if (SelectedTask == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Updating task...";

                var task = SelectedTask;
                // Suppress the auto-persist handler: this method persists explicitly,
                // otherwise two SaveChanges run concurrently on the same DbContext.
                _suppressAutoPersist = true;
                task.IsCompleted = !task.IsCompleted;
                await _taskService.UpdateTaskAsync(task);

                StatusMessage = "Task status updated.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating task: {ex.Message}";
            }
            finally
            {
                _suppressAutoPersist = false;
                IsBusy = false;
            }
        }

        private async Task FilterTasksAsync()
        {
            try
            {
                IsBusy = true;

                var allTasks = await _taskService.GetAllTasksAsync();
                IReadOnlyList<TaskItem> filtered = allTasks;

                if (!string.IsNullOrWhiteSpace(FilterText))
                {
                    filtered = allTasks
                        .Where(t => t.Title.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
                                   t.Description.Contains(FilterText, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                foreach (var task in filtered)
                    SubscribeTask(task);

                Tasks = new ObservableCollection<TaskItem>(filtered);
                StatusMessage = $"Showing {filtered.Count} of {allTasks.Count} tasks.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error filtering tasks: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddSubTaskAsync()
        {
            if (SelectedTask == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Adding subtask...";

                var sub = new SubTask
                {
                    Title = NewSubTaskTitle,
                    Task = SelectedTask,
                    IsCompleted = false
                };

                await _taskService.AddSubTaskAsync(sub);
                SubscribeSubTask(sub);

                // EF does not reliably fix up the inverse navigation for new
                // entities, so add the subtask explicitly and refresh the
                // progress label (ProgressText/HasSubtasks are not INPC on
                // collection changes).
                if (!SelectedTask.Subtasks.Contains(sub))
                    SelectedTask.Subtasks.Add(sub);
                SelectedTask.OnSubtasksChanged();

                NewSubTaskTitle = string.Empty;
                StatusMessage = "Subtask added.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error adding subtask: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteSubTaskAsync(object? sub)
        {
            var s = sub as SubTask;
            if (s == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Deleting subtask...";

                await _taskService.DeleteSubTaskAsync(s.Id);

                // EF may have already removed the item from the tracked parent's
                // collection; remove it explicitly only if still present and
                // refresh the progress label.
                var owner = s.Task ?? SelectedTask;
                if (owner != null && owner.Subtasks.Contains(s))
                    owner.Subtasks.Remove(s);
                owner?.OnSubtasksChanged();

                StatusMessage = "Subtask deleted.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting subtask: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (_suppressAutoPersist)
                return;

            if (sender is TaskItem task)
            {
                if (e.PropertyName == nameof(TaskItem.IsCompleted))
                {
                    _ = _taskService.UpdateTaskAsync(task);
                }
            }
        }

        private void OnSubTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is SubTask sub)
            {
                if (e.PropertyName == nameof(SubTask.IsCompleted))
                {
                    _ = _taskService.UpdateSubTaskAsync(sub);
                }
            }
        }

        private Task StartEditing()
        {
            if (SelectedTask != null)
            {
                EditingTask = new TaskItem
                {
                    Id = SelectedTask.Id,
                    Title = SelectedTask.Title,
                    Description = SelectedTask.Description,
                    Color = SelectedTask.Color,
                    DueDate = SelectedTask.DueDate,
                    IsCompleted = SelectedTask.IsCompleted
                };
            }
            return Task.CompletedTask;
        }

        private async Task SaveEditingAsync()
        {
            if (EditingTask == null || SelectedTask == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Saving changes...";

                SelectedTask.Title = EditingTask.Title;
                SelectedTask.Description = EditingTask.Description;
                SelectedTask.Color = EditingTask.Color;
                SelectedTask.DueDate = EditingTask.DueDate;

                await _taskService.UpdateTaskAsync(SelectedTask);

                EditingTask = null;
                StatusMessage = "Task saved.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error saving task: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private Task CancelEditing()
        {
            EditingTask = null;
            return Task.CompletedTask;
        }

        private bool CanLoadTasks() => !IsBusy;
        private bool CanAddTask() => !IsBusy && !string.IsNullOrWhiteSpace(NewTaskTitle);
        private bool CanDeleteTask(object? task) => !IsBusy && task is TaskItem;
        private bool CanToggleCompletion() => !IsBusy && SelectedTask != null;
        private bool CanFilterTasks() => !IsBusy;
        private bool CanStartEditing() => !IsBusy && SelectedTask != null && EditingTask == null;
        private bool CanSaveEditing() => !IsBusy && EditingTask != null;
        private bool CanCancelEditing() => !IsBusy && EditingTask != null;
        private bool CanAddSubTask()
        {
            return !IsBusy && SelectedTask != null && !string.IsNullOrWhiteSpace(NewSubTaskTitle);
        }
        private bool CanDeleteSubTask(object? obj)
        {
            return !IsBusy && SelectedTask != null && obj is SubTask;
        }

        // Subscribes PropertyChanged handlers exactly once per entity. The same
        // tracked instances are re-queried on every load/filter, so naive
        // re-subscription would attach duplicate handlers and persist every
        // change twice.
        private void SubscribeTask(TaskItem task)
        {
            if (!_subscribedTasks.Add(task))
                return;

            task.PropertyChanged += OnTaskPropertyChanged;
            foreach (var s in task.Subtasks)
                SubscribeSubTask(s);
        }

        private void SubscribeSubTask(SubTask sub)
        {
            if (!_subscribedSubTasks.Add(sub))
                return;

            sub.PropertyChanged += OnSubTaskPropertyChanged;
        }

        private Task UpdateCommands()
        {
            LoadTasksCommand.NotifyCanExecuteChanged();
            AddTaskCommand.NotifyCanExecuteChanged();
            DeleteTaskCommand.NotifyCanExecuteChanged();
            ToggleCompletionCommand.NotifyCanExecuteChanged();
            FilterTasksCommand.NotifyCanExecuteChanged();
            StartEditingCommand.NotifyCanExecuteChanged();
            SaveEditingCommand.NotifyCanExecuteChanged();
            CancelEditingCommand.NotifyCanExecuteChanged();
            AddSubTaskCommand.NotifyCanExecuteChanged();
            DeleteSubTaskCommand.NotifyCanExecuteChanged();
            return Task.CompletedTask;
        }
    }
}
