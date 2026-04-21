using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.EducatorLessonCostRepositories;

public interface IEducatorLessonCostRepository
{
    Task<EducatorCost> Add(EducatorCostModel resource, CancellationToken cancellationToken);
    Task<EducatorLessonCost> Update(EducatorLessonCost resource, CancellationToken cancellationToken);
    Task<EducatorLessonCost> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<EducatorCostDto>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Paginate<EducatorCostDto>> ListByFilter(PageRequest pageRequest, EducatorCostFilter filter, CancellationToken cancellationToken);
    Task<EducatorLessonCost> GetDetail(long id, CancellationToken cancellationToken);
    Task<IEnumerable<EducatorCost>> GetByEducator(long educatorId, CancellationToken cancellationToken);
    Task<IEnumerable<EducatorCostProgramDto>> GetProgramByEducator(long educatorId, CancellationToken cancellationToken);
    Task<Paginate<DoneLessonDto>> GetDoneLessons(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Paginate<CustomerLesson>> GetDoneLessonsByEducator(PageRequest pageRequest, long educatorId, CancellationToken cancellationToken);
    Task<EarningEducatorResource> EarningEducator(long companyId, CancellationToken cancellationToken);
    Task<EducatorCost> EducatorCostRemove(long id, CancellationToken cancellationToken);
}
