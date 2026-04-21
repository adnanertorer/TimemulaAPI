using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Application.Services.Features.AccountingTransactionServices;

public interface IAccountingTransactionService
{
    Task<BaseResponse<AccountingTransaction>> Add(AccountingTransactionRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<AccountingTransactionTemp>> AddTemp(AccountingTransactionTempRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<AccountingTransaction>> Update(AccountingTransactionRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<AccountingTransaction>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<AccountingTransactionModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<AccountingTransactionModel>>> ListByCustomer(PageRequestWithCustomerId pageRequestWithCustomerId, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<AccountingTransactionModel>>> GetSales(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerBalanceModel>>> GetCustomerDepts(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<GeneralCustomerBalanceDto>> GetCustomerDeptDetail(long customerId, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CurrentBalanceModel>>> GetMyDepts(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<AccountingTransaction>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<AccountingTransactionModel>>> GetByFilter(PageRequestWithFilterAccounting pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<GeneralCustomerBalanceDto>>> GetGeneralCustomerBalance(PageRequest pageRequest, CancellationToken cancellationToken);
    BaseResponse<Paginate<CurrentLastBalanceModel>> GetCustomerCurrentDepts(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<AccountsStatusResource>> AccountsStatus(CancellationToken cancellationToken);
    Task<BaseResponse<AccountingTransaction>> AdjustmentAccount(long id, CancellationToken cancellationToken);
}
