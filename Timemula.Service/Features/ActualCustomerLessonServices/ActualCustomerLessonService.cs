using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ActualCustomerLessonRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.ActualCustomerLessonServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ActualCustomerLessonServices;

public class ActualCustomerLessonService(
    IActualCustomerLessonRepository repo,
    ICurrentUser currentUser,
    ILogger<ActualCustomerLessonService> logger)
        : BaseService(logger, currentUser), IActualCustomerLessonService
{
    public Task<BaseResponse<ActualCustomerLesson>> Add(ActualForMoveResource resource, CancellationToken cancellationToken)
        => Execute(() => {
            resource.CompanyId = CompanyId;
            return repo.Add(resource, cancellationToken); });

    public Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> ApprovedLessonsByEducator(ApprovedLessonsByEducatorRequest approvedLessonsByEducatorRequest, CancellationToken cancellationToken)
        => Execute(() => repo.ApprovedLessonsByEducator(approvedLessonsByEducatorRequest.EducatorId, approvedLessonsByEducatorRequest.PageRequest.PageIndex,
            approvedLessonsByEducatorRequest.PageRequest.PageSize, cancellationToken));

    public Task<BaseResponse<ActualCustomerLesson>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<ActualCustomerLessonMainModel>>> List(CancellationToken cancellationToken)
        => Execute(() => repo.List(CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilter(FilterResource resource, CancellationToken cancellationToken)
        => Execute(() =>
        {
            resource.CompanyId = CompanyId;
            return repo.ListByFilter(resource, cancellationToken);
        });

    public Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken)
        => Execute(() =>
        {
            resource.CompanyId = CompanyId;
            return repo.ListByFilterMultiTime(resource, cancellationToken);
        });

    public Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilterMultiTimeForAdd(SellPackageCriteria resource, CancellationToken cancellationToken)
        => Execute(() =>
        {
            resource.CompanyId = CompanyId;
            return repo.ListByFilterMultiTimeForAdd(resource, cancellationToken);
        });

    public Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> ListByPackage(GetListByPackageRequest getListByPackageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.ListByPackage(getListByPackageRequest.CustomerId, getListByPackageRequest.UnicStr,
            getListByPackageRequest.PageRequest.PageIndex, getListByPackageRequest.PageRequest.PageSize, cancellationToken));

    public Task<BaseResponse<ActualCustomerLesson>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<ActualCustomerLesson>> SetApproveLesson(long id, CancellationToken cancellationToken)
        => Execute(() => repo.SetApproveLesson(id, cancellationToken));

    public Task<BaseResponse<ActualCustomerLesson>> CancelLesson(long id, CancellationToken cancellationToken)
        => Execute(() => repo.CancelLesson(id, cancellationToken));

    public Task<BaseResponse<SetEducatorPaymentResource>> SetPaymentEducator(SetEducatorPaymentResource resource, CancellationToken cancellationToken)
        => Execute(() => repo.SetPaymentEducator(resource, cancellationToken));

    public Task<BaseResponse<ActualCustomerLesson>> Update(ActualCustomerLesson resource, CancellationToken cancellationToken)
        => Execute(() => repo.Update(resource, cancellationToken));

    public Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> GetLessonMains(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetLessonMains(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<MyInteger>> GetStudentCountInToDay(CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var count = await repo.GetStudentCountInToDay(CompanyId, cancellationToken);
            return new MyInteger { Result = count };
        });

    public Task<BaseResponse<MyInteger>> DaysBeforeEnd(CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var count = await repo.DaysBeforeEnd(CompanyId, cancellationToken);
            return new MyInteger { Result = count };
        });

    public Task<BaseResponse<Paginate<PackageCountDto>>> SaledPackages(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.SaledPackages(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> GetCurrentLessonSummary(GetCurrentLessonSummaryRequest getCurrentLessonSummaryRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetCurrentLessonSummary(getCurrentLessonSummaryRequest.StartDate, getCurrentLessonSummaryRequest.FinishDate, 
            CompanyId, getCurrentLessonSummaryRequest.PageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<ActuelCustomerLessonResource>>> GetActiveLessons(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetActiveLessons(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<IEnumerable<MainLessonAndDates>>> LessonsInWeek(CancellationToken cancellationToken)
        => Execute(() => repo.LessonsInWeek(CompanyId, cancellationToken));
}
