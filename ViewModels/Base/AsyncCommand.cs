using System.Windows.Input;

namespace todolist.ViewModels.Base
{
    public class AsyncCommand : ICommand
    {
        private readonly Func<Task>? _execute;
        private readonly Func<object?, Task>? _executeWithParameter;
        private readonly Func<bool>? _canExecute;
        private readonly Func<object?, bool>? _canExecuteWithParameter;

        private bool _isRunning;

        public AsyncCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public AsyncCommand(Func<object?, Task> executeWithParameter, Func<object?, bool>? canExecuteWithParameter = null)
        {
            _executeWithParameter = executeWithParameter ?? throw new ArgumentNullException(nameof(executeWithParameter));
            _canExecuteWithParameter = canExecuteWithParameter;
        }

        public event EventHandler? CanExecuteChanged;

        public bool IsRunning => _isRunning;

        public bool CanExecute(object? parameter)
        {
            if (_isRunning)
                return false;

            if (_canExecuteWithParameter != null)
                return _canExecuteWithParameter(parameter);

            return _canExecute != null ? _canExecute() : true;
        }

        public async void Execute(object? parameter)
        {
            if (!CanExecute(parameter))
                return;

            try
            {
                _isRunning = true;
                RaiseCanExecuteChanged();

                if (_executeWithParameter != null)
                    await _executeWithParameter(parameter);
                else
                    await _execute!();
            }
            finally
            {
                _isRunning = false;
                RaiseCanExecuteChanged();
            }
        }

        public void NotifyCanExecuteChanged()
        {
            RaiseCanExecuteChanged();
        }

        private void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
