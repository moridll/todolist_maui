using Microsoft.Extensions.DependencyInjection;
using todolist.ViewModels;

namespace todolist
{
    public partial class MainPage : ContentPage
    {
        private IServiceScope? _scope;

        public MainPage()
        {
            InitializeComponent();

            _scope = MauiProgram.Services.CreateScope();
            BindingContext = _scope.ServiceProvider.GetRequiredService<TaskListViewModel>();

            Appearing += (s, e) =>
            {
                if (BindingContext is TaskListViewModel vm)
                {
                    vm.LoadTasksCommand.Execute(null);
                }
            };

            Disappearing += (s, e) =>
            {
                _scope?.Dispose();
                _scope = null;
            };
        }
    }
}
