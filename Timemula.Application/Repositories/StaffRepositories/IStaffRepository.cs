using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.StaffRepositories;

public interface IStaffRepository
{
    Task<Staff> Add(StaffModel staff, CancellationToken cancellationToken);
    Task<Staff> Update(StaffModel staff, CancellationToken cancellationToken);
    Task<Staff> Remove(long id, CancellationToken cancellationToken);
    Task<IEnumerable<Staff>> List(long companyId, CancellationToken cancellationToken);
    Task<Staff> GetDetail(long id, CancellationToken cancellationToken);
    Task<IEnumerable<Staff>> EducatorList(long companyId, CancellationToken cancellationToken);
    Task<IEnumerable<EducatorStudentModel>> EducatorStudents(long educatorId, long packageId, DateTime startDate, DateTime finishDate, long companyId, CancellationToken cancellationToken);
    Task<StatusResource> IsExists(string name, string surname, long companyId, CancellationToken cancellationToken);
}