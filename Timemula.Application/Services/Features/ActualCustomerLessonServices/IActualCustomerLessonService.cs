using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;


namespace Timemula.Application.Services.Features.ActualCustomerLessonServices;

public interface IActualCustomerLessonService
{
    Task<BaseResponse<ActualCustomerLesson>> Add(ActualForMoveResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<ActualCustomerLesson>> Update(ActualCustomerLesson resource, CancellationToken cancellationToken);
    Task<BaseResponse<ActualCustomerLesson>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<ActualCustomerLessonMainModel>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilter(FilterResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<ActualCustomerLesson>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> ListByPackage(GetListByPackageRequest getListByPackageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<ActualCustomerLesson>> SetApproveLesson(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> ApprovedLessonsByEducator(ApprovedLessonsByEducatorRequest approvedLessonsByEducatorRequest, CancellationToken cancellationToken);
    Task<BaseResponse<SetEducatorPaymentResource>> SetPaymentEducator(SetEducatorPaymentResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<FilterResponse>>> ListByFilterMultiTimeForAdd(SellPackageCriteria resource, CancellationToken cancellationToken);
    Task<BaseResponse<ActualCustomerLesson>> CancelLesson(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> GetLessonMains(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<MyInteger>> GetStudentCountInToDay(CancellationToken cancellationToken); 
    Task<BaseResponse<MyInteger>> DaysBeforeEnd(CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<PackageCountDto>>> SaledPackages(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ActualCustomerLessonMainModel>>> GetCurrentLessonSummary(GetCurrentLessonSummaryRequest getCurrentLessonSummaryRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ActuelCustomerLessonResource>>> GetActiveLessons(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<MainLessonAndDates>>> LessonsInWeek(CancellationToken cancellationToken);
}
