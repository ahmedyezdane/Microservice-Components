namespace Components.Framework.Persistence;

public interface IUnitOfWork
{
    int Commit(bool requiredClearChangeTracker = false);

    Task<int> CommitAsync(CancellationToken cancellationToken, bool requiredClearChangeTracker = false);
}
