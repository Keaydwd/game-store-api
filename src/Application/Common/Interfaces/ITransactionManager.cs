namespace Application.Common.Interfaces;

public interface ITransactionManager
{
    Task<ITransaction> BeginTransaction(CancellationToken cancellationToken);
}

public interface ITransaction : IAsyncDisposable
{
    Task Commit(CancellationToken cancellationToken);
    Task Rollback(CancellationToken cancellationToken);
}