using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.BusinessDtos;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Repositories.CustomerLessonRepositories;

public interface ICustomerLessonRepository
{
    Task<CustomerLesson> Add(CustomerLesson resource, CancellationToken cancellationToken);
    Task<CustomerLesson> Update(CustomerLesson resource, CancellationToken cancellationToken);
    Task<CustomerLesson> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<CustomerLesson>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<CustomerLesson> GetDetail(long id, CancellationToken cancellationToken);
    Task<IEnumerable<FilterResponse>> ListByFilter(FilterResource resource, CancellationToken cancellationToken);
    Task<IEnumerable<CustomerLesson>> AddRange(List<CustomerLesson> resource, CancellationToken cancellationToken);
    Task<Paginate<CustomerLessonModel>> ListByCustomer(PageRequest pageRequest, long customerId, CancellationToken cancellationToken);
    Task<Paginate<CustomerLessonsTempMainDto>> ListByCustomerTemp(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Paginate<CustomerLesson>> ListByPackage(PageRequest pageRequest, long customerId, string unicStrId, CancellationToken cancellationToken);
    Task<IEnumerable<FilterResponse>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken);
    Task<Paginate<CustomerLesson>> TempToActual(PageRequest pageRequest, string unicKey, long customerId, CancellationToken cancellationToken);
    Task<IEnumerable<string>> ListCustomerDayNames(long basicInfoId, CancellationToken cancellationToken);
    Task<IEnumerable<string>> GetCustomerDayDetail(string unicKey, CancellationToken cancellationToken);
    Task<IEnumerable<FilterResponse>> ApproveChange(ChangePackageResource resource, CancellationToken cancellationToken);
    Task<FilterResponse> UpdateChangeProgram(List<FilterResponse> filterResponses, CancellationToken cancellationToken);
    Task<IEnumerable<CustomerLessonTotalResource>> TotalCustomerLessons(long companyId, CancellationToken cancellationToken);
    Task<IEnumerable<TotalCustomerPackageDto>> TotalCustomerPackages(long companyId, CancellationToken cancellationToken);

}
