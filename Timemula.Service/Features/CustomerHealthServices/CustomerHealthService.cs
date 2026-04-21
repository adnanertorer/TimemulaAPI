using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CustomerHealthRepositories;
using Timemula.Application.Services.Features.CustomerHealthServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CustomerHealthServices;

public class CustomerHealthService(
    ICustomerHealthRepository customerHealthRepository,
    ILogger<CustomerHealthService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ICustomerHealthService
{
    public Task<BaseResponse<CustomerHealth>> Add(CustomerHealthModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new CustomerHealth
            {
                CustomerId = resource.CustomerId,
                MainDiseaseId = resource.MainDiseaseId,
                SubDiseaseId = resource.SubDiseaseId,
                Description = resource.Description
            };
            return await customerHealthRepository.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<CustomerHealth>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => customerHealthRepository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<CustomerHealth>>> List(long customerId, CancellationToken cancellationToken)
        => Execute(() => customerHealthRepository.List(customerId, cancellationToken));

    public Task<BaseResponse<CustomerHealth>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => customerHealthRepository.Remove(id, cancellationToken));

    public Task<BaseResponse<CustomerHealth>> Update(CustomerHealthModel resource, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await customerHealthRepository.GetDetail(resource.Id, cancellationToken);
            entity.Description = resource.Description;
            entity.CustomerId = resource.CustomerId;
            entity.MainDiseaseId = resource.MainDiseaseId;
            entity.SubDiseaseId = resource.SubDiseaseId;
             return await customerHealthRepository.Update(entity, cancellationToken);
        });
}
