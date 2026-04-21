using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.DiseaseMainRepositories;

public interface IDiseaseMainRepository
{
    Task<DiseaseMain> Add(DiseaseMain resource, CancellationToken cancellationToken);
    Task<DiseaseMain> Update(DiseaseMain resource, CancellationToken cancellationToken);
    Task<DiseaseMain> Remove(long id, CancellationToken cancellationToken);
    Task<IEnumerable<DiseaseMain>> List(long companyId, CancellationToken cancellationToken);
    Task<DiseaseMain> GetDetail(long id, CancellationToken cancellationToken);
    Task<DiseaseSub> AddSub(DiseaseSub resource, CancellationToken cancellationToken);
    Task<DiseaseSub> UpdateSub(DiseaseSub resource, CancellationToken cancellationToken);
    Task<DiseaseSub> RemoveSub(long id, CancellationToken cancellationToken);
    Task<IEnumerable<DiseaseSub>> SubList(long mainId, CancellationToken cancellationToken);
    Task<DiseaseSub> GetDetailSub(long id, CancellationToken cancellationToken);
}
