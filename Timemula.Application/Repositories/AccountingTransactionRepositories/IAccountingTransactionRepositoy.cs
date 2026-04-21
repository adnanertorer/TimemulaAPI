using Timemula.WebApi.Domain.Resources;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;

namespace Timemula.Application.Repositories.AccountingTransactionRepositories;

public interface IAccountingTransactionRepositoy
{
    Task<AccountingTransaction> Add(AccountingTransaction resource, CancellationToken cancellationToken);
    Task<AccountingTransactionTemp> AddTemp(AccountingTransactionTemp resource, CancellationToken cancellationToken);
    Task<AccountingTransaction> Update(AccountingTransaction resource, CancellationToken cancellationToken);
    Task<AccountingTransaction> Remove(long id, long createdBy, CancellationToken cancellationToken);
    Task<Paginate<AccountingTransactionModel>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<AccountingTransactionModel>> ListByCustomer(long customerId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<AccountingTransactionModel>> GetSales(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<GeneralCustomerBalanceDto>> GetCustomerDeptList(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<CustomerBalanceModel>> GetCustomerDepts(long createdBy, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<GeneralCustomerBalanceDto> GetCustomerDeptDetail(long customerId, CancellationToken cancellationToken);
    Task<Paginate<CurrentBalanceModel>> GetMyDepts(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<AccountingTransaction> GetDetail(long id, CancellationToken cancellationToken);
    Task<Paginate<AccountingTransactionModel>> GetByFilter(PageRequestWithFilterAccounting pageRequest, CancellationToken cancellationToken);
    Task<Paginate<GeneralCustomerBalanceDto>> GetGeneralCustomerBalance(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Paginate<CurrentLastBalanceModel> GetCustomerCurrentDepts(long companyId, PageRequest pageRequest);
    Task<AccountsStatusResource> AccountsStatus(long companyId, CancellationToken cancellationToken);
    Task<AccountingTransaction> AdjustmentAccount(long id, CancellationToken cancellationToken);
}
