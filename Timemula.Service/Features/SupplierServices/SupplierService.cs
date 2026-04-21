using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SupplierRepositories;
using Timemula.Application.Services.Features.SupplierServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.SupplierServices;

public class SupplierService(
    ISupplierRepository repository,
    ILogger<SupplierService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ISupplierService
{
    public Task<BaseResponse<Supplier>> Add(SupplierModel s, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new Supplier
            {
                CompanyName = s.CompanyName,
                Authorized = s.Authorized,
                Phone = s.Phone,
                Address = s.Address,
                IsActive = s.IsActive,
                IsDeleted = false
            };
            return await repository.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<Supplier>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(async () => await repository.GetDetail(id, cancellationToken));
    public Task<BaseResponse<Paginate<Supplier>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(async () => await repository.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Supplier>> Remove(long id, CancellationToken cancellationToken)
        => Execute(async () => await repository.Remove(id, cancellationToken));

    public Task<BaseResponse<Supplier>> Update(SupplierModel s, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await repository.GetDetail(s.Id, cancellationToken);
            entity.Authorized = s.Authorized;
            entity.CompanyName = s.CompanyName;
            entity.Address = s.Address;
            entity.Phone = s.Phone;
            return await repository.Update(entity, cancellationToken); });
}
