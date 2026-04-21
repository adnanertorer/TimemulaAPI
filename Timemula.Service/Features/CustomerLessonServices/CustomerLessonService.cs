using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CustomerLessonRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CustomerLessonServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CustomerLessonServices;

public class CustomerLessonService(
    ICustomerLessonRepository repo,
    ILogger<CustomerLessonService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ICustomerLessonService
{
    public Task<BaseResponse<CustomerLesson>> Add(CustomerLesson resource, CancellationToken cancellationToken)
    => Execute(async () => await repo.Add(resource, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLesson>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
    => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilter(FilterResource resource, CancellationToken cancellationToken)
    => Execute(() =>
    {
        resource.CompanyId = CompanyId;
        return repo.ListByFilter(resource, cancellationToken);
    });

    public Task<BaseResponse<CustomerLesson>> GetDetail(long id, CancellationToken cancellationToken)
    => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken)
    => Execute(() =>
    {
        resource.CompanyId = CompanyId;
        return repo.ListByFilterMultiTime(resource, cancellationToken);
    });

    public Task<BaseResponse<IEnumerable<CustomerLesson>>> AddRange(List<CustomerLesson> resource, CancellationToken cancellationToken)
    => Execute(async () => await repo.AddRange(resource, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLessonModel>>> ListByCustomer(PageRequestWithCustomerId pageRequest, CancellationToken cancellationToken)
    => Execute(() => repo.ListByCustomer(pageRequest.PageRequest, pageRequest.CustomerId, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLessonsTempMainDto>>> ListByCustomerTemp(PageRequest pageRequest, CancellationToken cancellationToken)
    => Execute(() => repo.ListByCustomerTemp(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLesson>>> ListByPackage(PageRequestWithCustomerIdAndUniqueKey pageRequest, CancellationToken cancellationToken)
    => Execute(() => repo.ListByPackage(pageRequest.PageRequest, pageRequest.CustomerId, pageRequest.UniqueKey, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLesson>>> TempToActual(PageRequestWithCustomerIdAndUniqueKey pageRequest, CancellationToken cancellationToken)
    => Execute(() => repo.TempToActual(pageRequest.PageRequest, pageRequest.UniqueKey, pageRequest.CustomerId, cancellationToken));

    public Task<BaseResponse<IEnumerable<string>>> ListCustomerDayNames(long basicInfoId, CancellationToken cancellationToken)
    => Execute(() => repo.ListCustomerDayNames(basicInfoId, cancellationToken));

    public Task<BaseResponse<IEnumerable<string>>> GetCustomerDayDetail(string unicKey, CancellationToken cancellationToken)
    => Execute(() => repo.GetCustomerDayDetail(unicKey, cancellationToken));

    public Task<BaseResponse<IEnumerable<FilterResponse>>> ApproveChange(ChangePackageResource resource, CancellationToken cancellationToken)
    => Execute(() =>
    {
        resource.CompanyId = CompanyId;
        return repo.ApproveChange(resource, cancellationToken);
    });

    public Task<BaseResponse<FilterResponse>> UpdateChangeProgram(List<FilterResponse> resource, CancellationToken cancellationToken)
    => Execute(() => repo.UpdateChangeProgram(resource, cancellationToken));

    public Task<BaseResponse<IEnumerable<CustomerLessonTotalResource>>> TotalCustomerLessons(CancellationToken cancellationToken)
    => Execute(() => repo.TotalCustomerLessons(CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<TotalCustomerPackageDto>>> TotalCustomerPackages(CancellationToken cancellationToken)
    => Execute(() => repo.TotalCustomerPackages(CompanyId, cancellationToken));

    public Task<BaseResponse<CustomerLesson>> Update(CustomerLesson resource, CancellationToken cancellationToken) 
        => Execute(() => repo.Update(resource, cancellationToken));

    public Task<BaseResponse<CustomerLesson>> Remove(long id, CancellationToken cancellationToken) => Execute(() => repo.Remove(id, cancellationToken));
}
