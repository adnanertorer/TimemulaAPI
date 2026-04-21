using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.ActualCustomerLessonRepositories
{
    public interface IActualCustomerLessonRepository
    {
        Task<ActualCustomerLesson> Add(ActualForMoveResource resource, CancellationToken cancellationToken);
        Task<ActualCustomerLesson> Update(ActualCustomerLesson resource, CancellationToken cancellationToken);
        Task<ActualCustomerLesson> Remove(long id, CancellationToken cancellationToken);
        Task<IEnumerable<ActualCustomerLessonMainModel>> List(long companyId, CancellationToken cancellationToken);
        Task<ActualCustomerLesson> GetDetail(long id, CancellationToken cancellationToken);
        Task<ActualCustomerLesson> CancelLesson(long id, CancellationToken cancellationToken);
        Task<IEnumerable<FilterResponse>> ListByFilter(FilterResource resource, CancellationToken cancellationToken);
        Task<Paginate<ActualCustomerLessonMainModel>> ListByPackage(long customerId, string unicStrId, int index, int size, CancellationToken cancellationToken);
        Task<ActualCustomerLesson> SetApproveLesson(long id, CancellationToken cancellationToken);
        Task<Paginate<ActualCustomerLessonMainModel>> ApprovedLessonsByEducator(long educatorId, int index, int size, CancellationToken cancellationToken);
        Task<SetEducatorPaymentResource> SetPaymentEducator(SetEducatorPaymentResource resource, CancellationToken cancellationToken);
        Task<IEnumerable<FilterResponse>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken);
        Task<IEnumerable<FilterResponse>> ListByFilterMultiTimeForAdd(SellPackageCriteria resource, CancellationToken cancellationToken);
        Task<Paginate<ActualCustomerLessonMainModel>> GetLessonMains(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
        Task<int> GetStudentCountInToDay(long companyId, CancellationToken cancellationToken);
        Task<int> DaysBeforeEnd(long companyId, CancellationToken cancellationToken);
        Task<Paginate<PackageCountDto>> SaledPackages(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
        Task<Paginate<ActualCustomerLessonMainModel>> GetCurrentLessonSummary(DateTime startDate, DateTime finishDate, long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
        Task<Paginate<ActuelCustomerLessonResource>> GetActiveLessons(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
        Task<IEnumerable<MainLessonAndDates>> LessonsInWeek(long companyId, CancellationToken cancellationToken);
    }
}
