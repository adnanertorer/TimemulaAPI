using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CustomerInstallmentRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CustomerInstallmentServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Service.Features.CustomerInstallmentServices;

public class CustomerInstallmentService(
    ICustomerInstallmentRepository repository,
    ILogger<CustomerInstallmentService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ICustomerInstallmentService
{
    public Task<BaseResponse<InstallmentResultResource>> Add(CustomerInstallmentResource resource)
        => Execute(() => Task.FromResult(repository.Add(resource)));

    public Task<BaseResponse<InstallmentResultResource>> AddManuel(CustomerInstallmentRequestModel resource)
        => Execute(() =>
        {
            var entity = new CustomerInstallment
            {
                CustomerId = resource.CustomerId,
                Amount = resource.Amount,
                DayNumber = resource.DayNumber,
                Interest = resource.Interest,
                IsManuel = resource.IsManuel,
                IsPackage = resource.IsPackage,
                PaymentDate = resource.PaymentDate,
                RelatingId = resource.RelatingId,
                ServiceId = resource.ServiceId,
                TotalInstallment = resource.TotalInstallment
            };
            return Task.FromResult(repository.AddManuel(entity));
        });

    public Task<BaseResponse<CustomerInstallment>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerInstallmentModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repository.List(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerInstallmentModel>>> ListByCustomer(PageRequestWithCustomerId pageRequestWithCustomer, CancellationToken cancellationToken)
        => Execute(() => repository.ListByCustomer(pageRequestWithCustomer.CustomerId, pageRequestWithCustomer.PageRequest, cancellationToken));

    public Task<BaseResponse<CustomerInstallment>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repository.Remove(id, cancellationToken));

    public Task<BaseResponse<CustomerInstallment>> Update(CustomerInstallmentRequestModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repository.GetDetail(resource.Id, cancellationToken);
            entity.IsManuel = resource.IsManuel;
            entity.DayNumber = resource.DayNumber;
            entity.Interest = resource.Interest;
            entity.TotalInstallment = resource.TotalInstallment;
            entity.Amount = resource.Amount;
            entity.CustomerId = resource.CustomerId;
            entity.DayNumber = resource.DayNumber;

            return await repository.Update(entity, cancellationToken);
        });
}
