using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.ParticipantTypeRepositories
{
    public interface IParticipantType
    {
        Task<ParticipantType> Add(ParticipantType resource, CancellationToken cancellationToken);
        Task<ParticipantType> Update(ParticipantType resource, CancellationToken cancellationToken);
        Task<Paginate<ParticipantType>> List(PageRequest pageRequest, CancellationToken cancellationToken);
        Task<ParticipantType> Remove(long id, CancellationToken cancellationToken);
        Task<ParticipantType> GetById(long id, CancellationToken cancellationToken);
    }
}
