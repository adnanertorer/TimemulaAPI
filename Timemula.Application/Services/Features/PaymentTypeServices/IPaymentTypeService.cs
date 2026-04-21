using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.PaymentTypeServices;

public interface IPaymentTypeService
{
    Task<BaseResponse<PaymentType>> Add(PaymentTypeModel paymentType, CancellationToken cancellationToken);
    Task<BaseResponse<PaymentType>> Update(PaymentTypeModel paymentType, CancellationToken cancellationToken);
    Task<BaseResponse<PaymentType>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<PaymentType>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<PaymentType>> GetDetail(long id, CancellationToken cancellationToken);
}
