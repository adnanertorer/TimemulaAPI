using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.Application.Dtos;

namespace Timemula.Application.Services.Features.EducatorDaysHoursRepositoryServices;

public interface IEducatorDaysHoursService
{
    Task<BaseResponse<EducatorDaysHour>> Add(EducatorDaysHourModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<EducatorDaysHour>> Update(EducatorDaysHourModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<EducatorDaysHour>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorDaysHour>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<EducatorDaysHour>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorDaysHour>>> GetByEducator(long educatorId, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long educatorId, TimeSpan startTime, TimeSpan finishTime, int day, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken);
}
