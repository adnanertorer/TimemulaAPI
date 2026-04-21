using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.CustomerLessonTempRepositories
{
    public interface ICustomerLessonTempRepository
    {
        Task<CustomerLessonsTemp> Add(CustomerLessonsTemp resource, CancellationToken cancellationToken);
        Task<CustomerLessonsTemp> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<CustomerLessonsTemp>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<CustomerLessonsTemp> GetDetail(long id, CancellationToken cancellationToken);
        Task<IEnumerable<CustomerLessonsTemp>> AddRange(List<CustomerLessonsTemp> resource, CancellationToken cancellationToken);
        Task<CustomerDay> AddCustomerDay(CustomerDay customerDay, CancellationToken cancellationToken);
    }
}
