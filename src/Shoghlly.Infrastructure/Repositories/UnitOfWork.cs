using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Application.Interfaces;
using Shoghlly.Infrastructure.Persistence;

namespace Shoghlly.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => context.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        await action();

        await transaction.CommitAsync(ct);
    }
}