using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.PaymentTypeRepositories;

public interface IPaymentTypeRepository
{
    Task<PaymentType> Add(PaymentType paymentType, CancellationToken cancellationToken);
    Task<PaymentType> Update(PaymentType paymentType, CancellationToken cancellationToken);
    Task<PaymentType> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<PaymentType>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<PaymentType> GetDetail(long id, CancellationToken cancellationToken);
}