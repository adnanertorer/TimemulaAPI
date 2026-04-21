using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CompanyRepositories;
using Timemula.Application.Services.Features.CompanyServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CompanyServices;

public class CompanyService(
    ICompanyRepository repository,
    ILogger<CompanyService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ICompanyService
{
    public Task<BaseResponse<IEnumerable<CompanySetupStep>>> UpdateSetupStep(int step, CancellationToken cancellationToken)
        => Execute(() => repository.UpdateSetupStep(CompanyId, step, cancellationToken));

    public Task<BaseResponse<IEnumerable<CompanySetupStep>>> SetupStepList(CancellationToken cancellationToken)
        => Execute(() => repository.SetupStepList(CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> CheckSetupSteps(int step, CancellationToken cancellationToken)
        => Execute(() => repository.CheckSetupSteps(CompanyId, step, cancellationToken));
}
