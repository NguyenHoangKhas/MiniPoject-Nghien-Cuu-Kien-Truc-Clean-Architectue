using MyProject.Domain.Entities;

namespace MyProject.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TodoList> TodoLists { get; }

    DbSet<TodoItem> TodoItems { get; }

    DbSet<Menu> Menus { get; }

    DbSet<News> News { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
