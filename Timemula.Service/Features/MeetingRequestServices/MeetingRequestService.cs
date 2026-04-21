using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.MeetingRequestRepositories;
using Timemula.Application.Services.Features.MeetingRequestServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.MeetingRequestServices;

public class MeetingRequestService(
    IMeetingRequestRepository repo,
    ILogger<MeetingRequestService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IMeetingRequestService
{
    public Task<BaseResponse<MeetingRequest>> Add(MeetingRequestModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new MeetingRequest
            {
                RequestByName = resource.RequestByName,
                MeetingDate = resource.MeetingDate,
                Title = resource.Title,
                RequestDescription = resource.RequestDescription,
                IsDone = resource.IsDone,
                RelationStaff = resource.RelationStaff,
                IsDeleted = false
            };
            
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<MeetingRequest>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetById(id, cancellationToken));

    public Task<BaseResponse<Paginate<MeetingRequest>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<MeetingRequest>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<MeetingRequest>> SetDone(long id, CancellationToken cancellationToken)
        => Execute(() => repo.SetDone(id, cancellationToken));

    public Task<BaseResponse<Paginate<MeetingRequest>>> MeetingInWeek(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.MeetingInWeek(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<MeetingRequest>> Update(MeetingRequestModel resource, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await repo.GetById(resource.Id, cancellationToken);
            entity.IsDone = resource.IsDone;
            entity.RequestDescription = resource.RequestDescription;
            entity.MeetingDate = resource.MeetingDate;
            entity.RelationStaff = resource.RelationStaff;
            entity.RequestByName = resource.RequestByName;
            entity.Title = resource.Title;
           
            return await repo.Update(entity, cancellationToken); });
}
