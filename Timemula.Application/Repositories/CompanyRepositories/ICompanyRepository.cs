using Timemula.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Timemula.Application.Dtos;

namespace Timemula.Application.Repositories.CompanyRepositories;

public interface ICompanyRepository
{
    Task<IEnumerable<CompanySetupStep>> UpdateSetupStep(long companyId, int step, CancellationToken cancellationToken);
    Task<IEnumerable<CompanySetupStep>> SetupStepList(long companyId, CancellationToken cancellationToken);
    Task<StatusResource> CheckSetupSteps(long companyId, int step, CancellationToken cancellationToken);
}
