using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SalaryTypeRepositories;
using Timemula.Application.Services.Features.SalaryTypeServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.SalaryTypeServices;

public class SalaryTypeService(
    ISalaryTypeRepository repo,
    ILogger<SalaryTypeService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ISalaryTypeService
{
    public Task<BaseResponse<SalaryType>> Add(SalaryTypeModel salaryType, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = new SalaryType {
                SalaryTypeName = salaryType.SalaryTypeName,
                IsActive = salaryType.IsActive
            };
            return await repo.Add(entity, cancellationToken); });

    public Task<BaseResponse<SalaryType>> Update(SalaryTypeModel salaryType, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(salaryType.Id, cancellationToken);
            entity.SalaryTypeName = salaryType.SalaryTypeName;
            entity.IsActive = salaryType.IsActive;
            return await repo.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<SalaryType>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<SalaryType>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<SalaryType>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));
}
