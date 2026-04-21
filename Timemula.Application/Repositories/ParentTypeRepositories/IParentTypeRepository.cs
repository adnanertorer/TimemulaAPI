using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.ParentTypeRepositories;

public interface IParentTypeRepository
{
    Task<ParentType> Add(ParentType parentType, CancellationToken cancellationToken);
    Task<ParentType> Update(ParentType parentType, CancellationToken cancellationToken);
    Task<ParentType> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<ParentType>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<ParentType> GetDetail(long id, CancellationToken cancellationToken);
}