using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.LessonEducatorRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.LessonEducatorServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.LessonEducatorServices;

public class LessonEducatorService(
    ILessonEducatorRepository repo,
    ILogger<LessonEducatorService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ILessonEducatorService
{
    public Task<BaseResponse<LessonEducator>> Add(LessonEducatorModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new LessonEducator
            {
                IsActive = resource.IsActive,
                LessonId = resource.LessonId,
                StaffId = resource.StaffId,
                SeansPrice = resource.SeansPrice,
                IsDeleted = false
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<LessonEducator>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<EducatorLessonCurrentResource>>> GetEducatorLessons(long educatorId, CancellationToken cancellationToken)
        => Execute(() => repo.GetEducatorLessons(educatorId, CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<EducatorLessonSessionModel>>> GetEducatorPackageSessions(string unicStrId, CancellationToken cancellationToken)
        => Execute(() => repo.GetEducatorPackageSessions(unicStrId, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long lessonId, long educatorId, CancellationToken cancellationToken)
        => Execute(() => repo.IsExists(lessonId, educatorId, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken)
        => Execute(() => repo.IsExists(id, cancellationToken));

    public Task<BaseResponse<Paginate<LessonEducator>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<LessonEducator>>> ListGetByLesson(PageRequestWithLessonIdRequest request, CancellationToken cancellationToken)
        => Execute(() => repo.ListGetByLesson(request.PageRequest, request.LessonId, cancellationToken));

    public Task<BaseResponse<LessonEducator>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<LessonEducator>> Update(LessonEducatorModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.StaffId = resource.StaffId;
            entity.LessonId = resource.LessonId;
            entity.SeansPrice = resource.SeansPrice;

            return await repo.Update(entity, cancellationToken);
        });
}
