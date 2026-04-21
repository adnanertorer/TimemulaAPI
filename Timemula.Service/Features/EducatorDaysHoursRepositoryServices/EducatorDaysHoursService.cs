using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.EducatorDaysHoursRepositories;
using Timemula.Application.Services.Features.EducatorDaysHoursRepositoryServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.EducatorDaysHoursRepositoryServices;

public class EducatorDaysHoursService(
    IEducatorDaysHoursRepository repository,
    ILogger<EducatorDaysHoursService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IEducatorDaysHoursService
{
    public Task<BaseResponse<EducatorDaysHour>> Add(EducatorDaysHourModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new EducatorDaysHour
            {
                EducatorId = resource.EducatorId,
                Day = resource.Day,
                StartTime = resource.StartTime,
                FinishTime = resource.FinishTime
            };
            return await repository.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<IEnumerable<EducatorDaysHour>>> GetByEducator(long educatorId, CancellationToken cancellationToken)
        => Execute(() => repository.GetByEducator(educatorId, cancellationToken));

    public Task<BaseResponse<EducatorDaysHour>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<EducatorDaysHour>>> List(CancellationToken cancellationToken)
        => Execute(() => repository.List(UserId, cancellationToken));

    public Task<BaseResponse<EducatorDaysHour>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repository.Remove(id, cancellationToken));

    public Task<BaseResponse<EducatorDaysHour>> Update(EducatorDaysHourModel resource, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await repository.GetDetail(resource.Id, cancellationToken);
            entity.EducatorId = resource.EducatorId;
            entity.Day = resource.Day;
            entity.StartTime = resource.StartTime;
            entity.FinishTime = resource.FinishTime;
            return await repository.Update(entity, cancellationToken); });

    public Task<BaseResponse<StatusResource>> IsExists(long educatorId, TimeSpan startTime, TimeSpan finishTime, int day, CancellationToken cancellationToken)
        => Execute(() => repository.IsExist(educatorId, startTime, finishTime, day, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken)
        => Execute(() => repository.IsExist(id, cancellationToken));
}
