namespace Timemula.Domain.Abstracts;

public interface IEducatorAvailabilityService
{
    Task<bool> IsEducatorAvailable(long educatorId, int day, TimeSpan start, TimeSpan finish, CancellationToken cancellationToken = default);
}
