using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.MeetingRequestRepositories;

public interface IMeetingRequestRepository
{
    Task<MeetingRequest> Add(MeetingRequest resource, CancellationToken cancellationToken);
    Task<MeetingRequest> Update(MeetingRequest resource, CancellationToken cancellationToken);
    Task<MeetingRequest> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<MeetingRequest>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<MeetingRequest> GetById(long id, CancellationToken cancellationToken);
    Task<MeetingRequest> SetDone(long id, CancellationToken cancellationToken);
    Task<Paginate<MeetingRequest>> MeetingInWeek(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
}
