using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.EducatorDaysHoursRepositories;

public interface IEducatorDaysHoursRepository
{
    Task<EducatorDaysHour> Add(EducatorDaysHour resource, CancellationToken cancellationToken);
    Task<EducatorDaysHour> Update(EducatorDaysHour resource, CancellationToken cancellationToken);
    Task<EducatorDaysHour> Remove(long id, CancellationToken cancellationToken);
    Task<IEnumerable<EducatorDaysHour>> List(long companyId, CancellationToken cancellationToken);
    Task<EducatorDaysHour> GetDetail(long id, CancellationToken cancellationToken);
    Task<IEnumerable<EducatorDaysHour>> GetByEducator(long educatorId, CancellationToken cancellationToken);
    Task<StatusResource> IsExist(long educatorId, TimeSpan startTime, TimeSpan finishTime, int day, long companyId, CancellationToken cancellationToken);
    Task<StatusResource> IsExist(long id, CancellationToken cancellationToken);
}
