using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.PackageClassroomRepositories;
using Timemula.Application.Services.Features.PackageClassroomServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.PackageClassroomServices;

public class PackageClassroomService(
    IPackageClassroomRepository repo,
    ILogger<PackageClassroomService> logger,
    ICurrentUser currentUser)
            : BaseService(logger, currentUser), IPackageClassroomService
{
    public Task<BaseResponse<PackageClassroom>> Add(PackageClassroomModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new PackageClassroom
            {
                ClassroomId = resource.ClassroomId,
                LessonId = resource.LessonId,
                MinCapacity = resource.MinCapacity,
                MaxCapacity = resource.MaxCapacity,
                Priority = resource.Priority,
                IsDeleted = false
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<PackageClassroom>> AddSetup(ClassroomForLessonModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            resource.CreatedBy = UserId;
            return await repo.AddSetup(resource, cancellationToken);
        });

    public Task<BaseResponse<PackageClassroom>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long lessonId, long classroomId, CancellationToken cancellationToken)
        => Execute(() => repo.IsExists(lessonId, classroomId, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken)
        => Execute(() => repo.IsExists(id, cancellationToken));

    public Task<BaseResponse<Paginate<PackageClassroom>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<PackageClassroom>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<PackageClassroom>> Update(PackageClassroomModel resource, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.Priority = resource.Priority;
            entity.MinCapacity = resource.MinCapacity;
            entity.MaxCapacity = resource.MaxCapacity;
            entity.ClassroomId = resource.ClassroomId;
            entity.LessonId = resource.LessonId;
            
            return await repo.Update(entity, cancellationToken); });
}
