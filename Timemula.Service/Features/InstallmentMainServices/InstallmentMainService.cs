using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.InstallmentMainRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.InstallmentMainServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.InstallmentMainServices;

public class InstallmentMainService(
    IInstallmentMainRepository repository,
    ILogger<InstallmentMainService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IInstallmentMainService
{
    public Task<BaseResponse<InstallmentMain>> Add(InstallmentResultResource resource, CancellationToken cancellationToken)
        => Execute(() => repository.Add(resource, cancellationToken));

    public Task<BaseResponse<InstallmentMain>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<InstallmentMainDto>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repository.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<InstallmentMainDto>>> ListByCustomer(PageRequestWithCustomerId request, CancellationToken cancellationToken)
        => Execute(() => repository.ListByCustomer(request.PageRequest, request.CustomerId, cancellationToken));

    public Task<BaseResponse<InstallmentMain>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repository.Remove(id, cancellationToken));

    public Task<BaseResponse<InstallmentMain>> Update(InstallmentResultResource resource, CancellationToken cancellationToken)
        => Execute(() => repository.Update(resource, cancellationToken));
}
