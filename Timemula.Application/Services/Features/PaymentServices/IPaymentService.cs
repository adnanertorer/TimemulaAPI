using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.PaymentServices;

public interface IPaymentService
{
    Task<BaseResponse<Payment>> Add(PaymentModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Payment>> Update(PaymentModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Payment>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Payment>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Payment>>> ListByFilter(PageRequestWithPaymentFilterRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<Payment>> GetDetail(long id, CancellationToken cancellationToken);
}
