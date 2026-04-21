using System.Threading;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.Application.Dtos;

namespace Timemula.Application.Services.Features.StaffServices;

public interface IStaffService
{
    Task<BaseResponse<Staff>> Add(StaffModel staff, CancellationToken cancellationToken);
    Task<BaseResponse<Staff>> Update(StaffModel staff, CancellationToken cancellationToken);
    Task<BaseResponse<Staff>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<Staff>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<Staff>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<Staff>>> EducatorList(CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorStudentModel>>> EducatorStudents(long educatorId, long packageId, DateTime startDate, DateTime finishDate, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(string name, string surname, CancellationToken cancellationToken);
}