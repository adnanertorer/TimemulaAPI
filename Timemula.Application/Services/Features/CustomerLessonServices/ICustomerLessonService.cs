using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Timemula.Domain.Wrappers;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.BusinessDtos;
using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.RequestObjects;

namespace Timemula.Application.Services.Features.CustomerLessonServices;

public interface ICustomerLessonService
{
    Task<BaseResponse<CustomerLesson>> Add(CustomerLesson resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerLesson>> Update(CustomerLesson resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerLesson>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLesson>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilter(FilterResource resource, CancellationToken cancellationToken); 
    Task<BaseResponse<CustomerLesson>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CustomerLesson>>> AddRange(List<CustomerLesson> resource, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLessonModel>>> ListByCustomer(PageRequestWithCustomerId pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLessonsTempMainDto>>> ListByCustomerTemp(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLesson>>> ListByPackage(PageRequestWithCustomerIdAndUniqueKey pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLesson>>> TempToActual(PageRequestWithCustomerIdAndUniqueKey pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<string>>> ListCustomerDayNames(long basicInfoId, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<string>>> GetCustomerDayDetail(string unicKey, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<FilterResponse>>> ApproveChange(ChangePackageResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<FilterResponse>> UpdateChangeProgram(List<FilterResponse> resource, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CustomerLessonTotalResource>>> TotalCustomerLessons(CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<TotalCustomerPackageDto>>> TotalCustomerPackages(CancellationToken cancellationToken);
}
