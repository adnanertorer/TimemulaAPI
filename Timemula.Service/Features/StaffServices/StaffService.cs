using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.StaffRepositories;
using Timemula.Application.Services.Features.StaffServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.StaffServices;

public class StaffService(
    IStaffRepository repo,
    ILogger<StaffService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IStaffService
{
    public Task<BaseResponse<Staff>> Add(StaffModel staff, CancellationToken cancellationToken)
        => Execute(async () => await repo.Add(staff, cancellationToken));

    public Task<BaseResponse<Staff>> Update(StaffModel staff, CancellationToken cancellationToken)
        => Execute(() => repo.Update(staff, cancellationToken));

    public Task<BaseResponse<Staff>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<Staff>>> List(CancellationToken cancellationToken)
        => Execute(() => repo.List(CompanyId, cancellationToken));

    public Task<BaseResponse<Staff>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<Staff>>> EducatorList(CancellationToken cancellationToken)
        => Execute(() => repo.EducatorList(CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<EducatorStudentModel>>> EducatorStudents(
        long educatorId, long packageId, DateTime startDate, DateTime finishDate, CancellationToken cancellationToken)
        => Execute(() =>
            repo.EducatorStudents(educatorId, packageId, startDate, finishDate, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(string name, string surname, CancellationToken cancellationToken)
        => Execute(async () => await repo.IsExists(name, surname, CompanyId, cancellationToken));
}
