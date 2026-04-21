using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.ParticipantRepositories
{
    public interface IParticipantRepository
    {
        Task<Participant> Add(Participant resource, CancellationToken cancellationToken);
        Task<Participant> Update(Participant resource, CancellationToken cancellationToken);
        Task<Paginate<Participant>> List(PageRequest pageRequest, CancellationToken cancellationToken);
        Task<Participant> Remove(long id, CancellationToken cancellationToken);
        Task<Participant> GetById(long id, CancellationToken cancellationToken);
    }
}
