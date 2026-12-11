using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using todolist.Data;

namespace todolist
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override void OnStart()
        {
            base.OnStart();

            try
            {
                var services = MauiProgram.Services;
                var context = services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();
                context.Database.MigrateAsync().GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                // First launch or no migrations yet — ignore.
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
