using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace todolist.Models
{
    public class SubTask : INotifyPropertyChanged
    {
        private int _id;
        private string _title = string.Empty;
        private bool _isCompleted;
        private int _taskId;
        private TaskItem? _task;

        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged();
                    _task?.OnSubtasksChanged();
                }
            }
        }

        public int TaskId
        {
            get => _taskId;
            set
            {
                if (_taskId != value)
                {
                    _taskId = value;
                    OnPropertyChanged();
                }
            }
        }

        public TaskItem? Task
        {
            get => _task;
            set
            {
                if (!ReferenceEquals(_task, value))
                {
                    _task = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
