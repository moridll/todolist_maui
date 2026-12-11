using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace todolist.Models
{
    public class TaskItem : INotifyPropertyChanged
    {
        private int _id;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private bool _isCompleted;
        private DateTime _createdDate;
        private DateTime? _dueDate;
        private string _color = TaskPalette.Gray.Name;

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

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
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
                }
            }
        }

        public DateTime CreatedDate
        {
            get => _createdDate;
            set
            {
                if (_createdDate != value)
                {
                    _createdDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? DueDate
        {
            get => _dueDate;
            set
            {
                if (_dueDate != value)
                {
                    _dueDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Color
        {
            get => _color;
            set
            {
                if (_color != value)
                {
                    _color = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<SubTask> Subtasks { get; set; } = new();

        [NotMapped]
        public string ProgressText
        {
            get
            {
                if (Subtasks == null || Subtasks.Count == 0)
                    return string.Empty;

                var done = Subtasks.Count(s => s.IsCompleted);
                return $"{done}/{Subtasks.Count}";
            }
        }

        [NotMapped]
        public bool HasSubtasks => Subtasks != null && Subtasks.Count > 0;

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnSubtasksChanged()
        {
            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(HasSubtasks));
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
