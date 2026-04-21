using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;


namespace Timemula.Application.Repositories.PaymentRepositories;

public interface IPaymentRepository
{
    Task<Payment> Add(Payment resource, CancellationToken cancellationToken);
    Task<Payment> Update(Payment resource, CancellationToken cancellationToken);
    Task<Payment> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<Payment>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Paginate<Payment>> ListByFilter(PageRequest pageRequest, PaymentFilter filter, CancellationToken cancellationToken);
    Task<Payment> GetDetail(long id, CancellationToken cancellationToken);
}
