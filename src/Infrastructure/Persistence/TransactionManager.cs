using Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence;

public class TransactionManager(ApplicationDbContext context) : ITransactionManager
{
    public async Task<ITransaction> BeginTransaction(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new EfTransaction(transaction);
    }
}

public class EfTransaction(IDbContextTransaction transaction) : ITransaction
{
    public Task Commit(CancellationToken cancellationToken)
        => transaction.CommitAsync(cancellationToken);

    public Task Rollback(CancellationToken cancellationToken)
        => transaction.RollbackAsync(cancellationToken);

    public ValueTask DisposeAsync()
        => transaction.DisposeAsync();
}