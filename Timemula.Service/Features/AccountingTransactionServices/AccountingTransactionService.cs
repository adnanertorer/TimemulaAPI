using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.AccountingTransactionRepositories;
using Timemula.Application.Repositories.ErrLogRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.AccountingTransactionServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Messages;
using Timemula.Domain.Wrappers;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Service.Features.AccountingTransactionServices;

public class AccountingTransactionService(
    IAccountingTransactionRepositoy repo,
    IErrLogRepository errLogRepository,
    ILogger<AccountingTransactionService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IAccountingTransactionService
{
    public Task<BaseResponse<AccountingTransaction>> Add(AccountingTransactionRequestModel resource,
        CancellationToken cancellationToken)
        => Execute(() => repo.Add(Map(resource), cancellationToken));

    public Task<BaseResponse<AccountingTransaction>> AdjustmentAccount(long id, CancellationToken cancellationToken)
        => Execute(async () => await repo.AdjustmentAccount(id, cancellationToken));

    public Task<BaseResponse<AccountingTransactionTemp>> AddTemp(AccountingTransactionTempRequestModel resource,
        CancellationToken cancellationToken)
        => Execute(() => repo.AddTemp(Map(resource), cancellationToken));

    public Task<BaseResponse<AccountingTransaction>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<AccountingTransactionModel>>> GetSales(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetSales(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerBalanceModel>>> GetCustomerDepts(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetCustomerDepts(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<GeneralCustomerBalanceDto>> GetCustomerDeptDetail(long customerId, CancellationToken cancellationToken)
        => Execute(() => repo.GetCustomerDeptDetail(customerId, cancellationToken));

    public Task<BaseResponse<Paginate<CurrentBalanceModel>>> GetMyDepts(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetMyDepts(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<AccountingTransactionModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<AccountingTransactionModel>>> ListByCustomer(PageRequestWithCustomerId pageRequestWithCustomerId, CancellationToken cancellationToken)
        => Execute(() => repo.ListByCustomer(pageRequestWithCustomerId.CustomerId, pageRequestWithCustomerId.PageRequest, cancellationToken));

    public Task<BaseResponse<AccountingTransaction>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, UserId, cancellationToken));

    public Task<BaseResponse<AccountingTransaction>> Update(AccountingTransactionRequestModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.AccountingTransactionTypeId = resource.AccountingTransactionTypeId;
            entity.Debt = resource.Debt;
            entity.Claim = resource.Claim;
            entity.Balance = resource.Balance;
            entity.RelatingId = resource.RelatingId ?? string.Empty;
            entity.CustomerId = resource.CustomerId;
            entity.PersonType = resource.PersonType;
            entity.ProcessAt = resource.ProcessAt;
            entity.SupplierId = resource.SupplierId;

            return await repo.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<Paginate<AccountingTransactionModel>>> GetByFilter(PageRequestWithFilterAccounting pageRequest, CancellationToken cancellationToken)
        => Execute(() => {
            pageRequest.FilterAccounting.CompanyId = CompanyId;
            return repo.GetByFilter(pageRequest, cancellationToken); 
        });

    public Task<BaseResponse<Paginate<GeneralCustomerBalanceDto>>> GetGeneralCustomerBalance(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.GetGeneralCustomerBalance(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<AccountsStatusResource>> AccountsStatus(CancellationToken cancellationToken)
        => Execute(() => repo.AccountsStatus(CompanyId, cancellationToken));

    public BaseResponse<Paginate<CurrentLastBalanceModel>> GetCustomerCurrentDepts(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        try
        {
            return new BaseResponse<Paginate<CurrentLastBalanceModel>>
            {
                Success = true,
                ClientMessage = Messages.Successful,
                Message = Messages.Successful,
                DynamicClass = repo.GetCustomerCurrentDepts(CompanyId, pageRequest)
            };
        }
        catch (Exception ex)
        {
            errLogRepository.AddLog("err", ex.ToString(), cancellationToken);
            return new BaseResponse<Paginate<CurrentLastBalanceModel>>(message: ex.ToString());
        }
    }

    private static AccountingTransaction Map(AccountingTransactionRequestModel resource) => new()
    {
        Id = resource.Id,
        AccountingTransactionTypeId = resource.AccountingTransactionTypeId,
        Debt = resource.Debt,
        Claim = resource.Claim,
        Balance = resource.Balance,
        RelatingId = resource.RelatingId ?? string.Empty,
        CustomerId = resource.CustomerId,
        PersonType = resource.PersonType,
        ProcessAt = resource.ProcessAt,
        SupplierId = resource.SupplierId,
        CreatedAt = resource.CreatedAt,
        CreatedBy = resource.CreatedBy
    };

    private static AccountingTransactionTemp Map(AccountingTransactionTempRequestModel resource) => new()
    {
        Id = resource.Id,
        TransactionType = resource.TransactionType,
        Debt = resource.Debt,
        Claim = resource.Claim,
        Balance = resource.Balance,
        RelatingId = resource.RelatingId ?? string.Empty,
        UnicKey = resource.UnicKey ?? string.Empty,
        PersonType = resource.PersonType,
        CreatedAt = resource.CreatedAt,
        CreatedBy = resource.CreatedBy
    };
}
