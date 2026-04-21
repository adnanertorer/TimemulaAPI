using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.MeetingRequestServices;

public interface IMeetingRequestService
{
    Task<BaseResponse<MeetingRequest>> Add(MeetingRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<MeetingRequest>> Update(MeetingRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<MeetingRequest>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<MeetingRequest>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<MeetingRequest>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<MeetingRequest>> SetDone(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<MeetingRequest>>> MeetingInWeek(PageRequest pageRequest, CancellationToken cancellationToken);
}
