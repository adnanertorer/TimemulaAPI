namespace Timemula.Domain;

public interface IUnitOfWork
{
    Task ComplateAsync(CancellationToken cancellationToken);
    void Complate();
}
