using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.Application.Dtos;

namespace Timemula.Application.Services.Features.CompanyServices;

public interface ICompanyService
{
    Task<BaseResponse<IEnumerable<CompanySetupStep>>> UpdateSetupStep(int step, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CompanySetupStep>>> SetupStepList(CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> CheckSetupSteps(int step, CancellationToken cancellationToken);
}
