using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using todolist.Data;

namespace todolist.Tests
{
    public sealed class TestDb : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        public AppDbContext Context { get; }
        public TaskRepository Repo { get; }

        public TestDb()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            Context = CreateContext();
            Context.Database.EnsureCreated();

            Repo = new TaskRepository(Context);
        }

        public AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            return new AppDbContext(options);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
