using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SubServiceClassroomRepositories;
using Timemula.Application.Services.Features.SubServiceClassroomServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.SubServiceClassroomServices;

public class SubServiceClassroomService(
    ISubServiceClassroomRepository repo,
    ILogger<SubServiceClassroomService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ISubServiceClassroomService
{
    public Task<BaseResponse<SubServiceClassroom>> Add(SubServiceClassroomModel s, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = new SubServiceClassroom
            {
                IsActive = s.IsActive,
                SubServiceId = s.SubServiceId,
                ClassroomId = s.ClassroomId,
                Priority = s.Priority
            };
            return await repo.Add(entity, cancellationToken); });

    public Task<BaseResponse<SubServiceClassroom>> Update(SubServiceClassroomModel s, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await repo.GetDetail(s.Id, cancellationToken);
            entity.Priority = s.Priority;
            entity.IsActive = s.IsActive;
            entity.SubServiceId = s.SubServiceId;
            entity.ClassroomId = s.ClassroomId;
            return await repo.Update(entity, cancellationToken); });
    public Task<BaseResponse<SubServiceClassroom>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<SubServiceClassroom>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<SubServiceClassroom>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));
}
