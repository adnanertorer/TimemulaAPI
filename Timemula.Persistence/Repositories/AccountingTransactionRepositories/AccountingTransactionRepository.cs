using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.AccountingTransactionRepositories;
using Timemula.Domain;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Persistence.Repositories.AccountingTransactionRepositories;

public class AccountingTransactionRepository(TimemulaDbContext context, IUnitOfWork unitOfWork, ILogger<AccountingTransactionRepository> logger) : BaseRepository(context, unitOfWork), IAccountingTransactionRepositoy
{
    public async Task<AccountingTransaction> Add(AccountingTransaction resource, CancellationToken cancellationToken)
    {
        decimal lastBalance = await GetBalanceWithAmountAsync(resource.CustomerId!.Value, resource.PersonType!.Value, 0, cancellationToken);
        switch (resource.AccountingTransactionTypeId)
        {
            case (int)TransactionTypeEnum.Tahsilat:
            case (int)TransactionTypeEnum.TaksitTahsilat:
                resource.Balance = lastBalance - resource.Claim;
                //resource.Debt = lastBalance;
                resource.Debt = 0;
                break;
            case (int)TransactionTypeEnum.PaketSatis:
            case (int)TransactionTypeEnum.UrunSatis:
                resource.Balance = lastBalance + resource.Debt;
                resource.Debt = resource.Debt;
                resource.Claim = 0;
                break;
            case (int)TransactionTypeEnum.UrunAlis:
                resource.Balance = lastBalance + resource.Claim;
                //resource.Debt = lastBalance;
                resource.Debt = 0;
                break;
            case (int)TransactionTypeEnum.Hakedis when lastBalance < 0:
                resource.Balance = lastBalance + resource.Debt;
                break;
            case (int)TransactionTypeEnum.Hakedis:
                resource.Balance = lastBalance - resource.Debt;
                break;
            case (int)TransactionTypeEnum.Odeme when lastBalance < 0:
                resource.Balance = lastBalance + resource.Claim;
                break;
            case (int)TransactionTypeEnum.Odeme:
                resource.Balance = lastBalance - resource.Debt;
                break;
            case (int)TransactionTypeEnum.Yapilandirma:
                resource.Balance = lastBalance - resource.Claim;
                //resource.Debt = lastBalance;
                resource.Claim = resource.Claim;
                break;
            case (int)TransactionTypeEnum.TaksitliSatis:
                resource.Balance = lastBalance + resource.Debt;
                resource.Debt = resource.Debt;
                resource.Claim = 0;
                break;
        }

        await _context.AccountingTransactions.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<AccountingTransaction> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.AccountingTransactions.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
    //public async Task<VCurrentBalance> GetCustomerDeptDetail(int customerId)
    //{
    //    return await _context.VCurrentBalance.FirstOrDefaultAsync(i => i.CustomerId == customerId);
    //}

    public async Task<AccountingTransaction> AdjustmentAccount(long id, CancellationToken cancellationToken)
    {
        var account = await GetDetail(id, cancellationToken);
        if (account is null)
            throw new ArgumentNullException($"Cannot find account transaction with {id}");

        var oldDebt = account.Debt;
        var oldClaim = account.Claim;
        decimal balance = 0;
        long accountOwnerId = 0;

        if (account.PersonType.HasValue)
        {
            if (account.PersonType.Value == (int)PersonTypeEnum.Customer)
            {
                if (account.CustomerId.HasValue)
                    accountOwnerId = account.CustomerId.Value;
                else
                {
                    logger.LogError($"Account transaction customer id is null with id: {id}");
                    throw new ArgumentNullException($"Account transaction customer id is null with id: {id}");
                }
                   

            }
            if (account.PersonType.Value == (int)PersonTypeEnum.Supplier)
            {
                if (account.SupplierId.HasValue)
                    accountOwnerId = account.SupplierId.Value;
                else
                {
                    logger.LogError($"Account transaction supplier id is null with id: {id}");
                    throw new ArgumentNullException($"Account transaction supplier id is null with id: {id}");
                }
            }

            var accountTransaction = new AccountingTransaction
            {
                CustomerId =
                    account.PersonType!.Value == (int)PersonTypeEnum.Customer ? accountOwnerId : null,
                SupplierId =
                account.PersonType!.Value == (int)PersonTypeEnum.Supplier ? accountOwnerId : null,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = account.CreatedBy,
                AccountingTransactionTypeId = (int)TransactionTypeEnum.Duzeltme,
                PersonType = account.PersonType,
                RelatingId = account.RelatingId,
            };

            if (oldClaim > 0)
            {
                accountTransaction.Claim = oldClaim * -1;
                accountTransaction.Debt = 0;
                accountTransaction.Balance = await GetBalanceWithAmountAsync(accountOwnerId, account.PersonType.Value,
                    accountTransaction.Claim, cancellationToken);
            }
            else
            {
                accountTransaction.Claim = 0;
                accountTransaction.Debt = oldDebt * -1;
                accountTransaction.Balance = await GetBalanceWithAmountAsync(accountOwnerId, account.PersonType.Value,
                    accountTransaction.Debt, cancellationToken);
            }

            accountTransaction.ProcessAt = DateTime.UtcNow;

            await _context.AccountingTransactions.AddAsync(accountTransaction, cancellationToken);
            await _unitOfWork.ComplateAsync(cancellationToken);

            logger.LogWarning($"Hesap düzeltmesi. owner id : {accountOwnerId} için yapılan hesap hareketi işlemi iptal edildi.");
        }
        else
        {
            logger.LogError($"Account person type is null with id: {id}");
            throw new ArgumentNullException($"Account person type is null with id: {id}");
        }

        return account;
    }

    private async Task<decimal> GetBalanceWithAmountAsync(long accountOwnerId, int personType, decimal amount, CancellationToken cancellationToken)
    {
        var totalDebt = await _context.AccountingTransactions
            .Where(i => i.CustomerId == accountOwnerId && i.PersonType == personType)
            .SumAsync(i => i.Debt, cancellationToken);

        var totalClaim = await _context.AccountingTransactions
            .Where(i => i.CustomerId == accountOwnerId && i.PersonType == personType)
            .SumAsync(i => i.Claim, cancellationToken);

        var result = totalDebt - totalClaim;
        return result + amount;
    }

    public async Task<GeneralCustomerBalanceDto> GetCustomerDeptDetail(long customerId, CancellationToken cancellationToken)
    {
        var transaction = await _context.AccountingTransactions
        .Where(i => i.CustomerId == customerId)
        .GroupBy(t => new { t.CustomerId, t.CreatedBy })
        .Select(g => new
        {
            g.Key.CustomerId,
            g.Key.CreatedBy,
            TotalDebt = g.Sum(x => x.Debt),
            TotalClaim = g.Sum(x => x.Claim),
            CurrentBalance = g.Sum(x => x.Debt) - g.Sum(x => x.Claim)
        })
        .FirstOrDefaultAsync(cancellationToken);

        if (transaction == null)
            return null;

        var installmentDebt = await (
            from im in _context.InstallmentMains
            where im.CustomerId == customerId
            from sub in _context.InstallmentSubs
            where sub.InstallmentMainId == im.Id && !sub.IsPayment
            select (decimal?)sub.PaymentAmount
        ).SumAsync(cancellationToken) ?? 0;

        var customer = await _context.Customers
            .Where(c => c.Id == customerId)
            .Select(c => new { c.Name, c.Surname })
            .FirstOrDefaultAsync(cancellationToken);

        var cashDebt = transaction.CurrentBalance - installmentDebt;

        Debug.Assert(transaction.CustomerId != null, "transaction.CustomerId != null");
        return new GeneralCustomerBalanceDto
        {
            CustomerId = transaction.CustomerId.Value,
            CurrentAccount = customer != null ? $"{customer.Name} {customer.Surname}" : "",
            TotalDebt = transaction.TotalDebt,
            TotalClaim = transaction.TotalClaim,
            CurrentBalance = transaction.CurrentBalance,
            InstallmentDebt = installmentDebt,
            CashDebt = cashDebt,
            Name = customer?.Name ?? "",
            Surname = customer?.Surname ?? "",
            CreatedBy = transaction.CreatedBy
        };
    }

    public async Task<Paginate<AccountingTransactionModel>> GetSales(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var query = from at in _context.AccountingTransactions
                    join att in _context.AccountingTransactionTypes on at.AccountingTransactionTypeId equals att.Id
                    where (at.AccountingTransactionTypeId == (int)TransactionTypeEnum.PaketSatis || at.AccountingTransactionTypeId == (int)TransactionTypeEnum.UrunSatis)
                    && at.CompanyId == companyId && at.PersonType != null
                    select new AccountingTransactionModel
                    {
                        Id = at.Id,
                        CurrentAccount = GetAccountName(at.CustomerId!.Value, at.PersonType!.Value, cancellationToken).Result.GetFullName(),
                        Debt = at.Debt,
                        Claim = at.Claim,
                        Balance = at.Balance,
                        RelatingId = at.RelatingId,
                        CreatedAt = at.CreatedAt,
                        CreatedBy = at.CreatedBy,
                        CustomerId = at.CustomerId,
                        TransactionTypeName = att.TransactionType,
                        TransactionType = at.AccountingTransactionTypeId,
                        PersonType = at.PersonType,
                        ProcessAt = at.ProcessAt,
                        SupplierId = at.SupplierId,
                        CompanyId = at.CompanyId
                    };

        return await query.Where(i => (i.TransactionType == (int)TransactionTypeEnum.PaketSatis || i.TransactionType == (int)TransactionTypeEnum.UrunSatis)
                        && i.CompanyId == companyId).ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<GeneralCustomerBalanceDto>> GetCustomerDeptList(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var transactions = _context.AccountingTransactions
        .Where(i => i.CompanyId == companyId && i.CustomerId != null && i.PersonType != null)
        .GroupBy(t => new { t.CustomerId, t.CreatedBy })
        .Select(g => new
        {
            g.Key.CustomerId,
            g.Key.CreatedBy,
            TotalDebt = g.Sum(x => x.Debt),
            TotalClaim = g.Sum(x => x.Claim),
            CurrentBalance = g.Sum(x => x.Debt) - g.Sum(x => x.Claim)
        })
        .Where(x => x.CurrentBalance > 0);

        var installmentDebtsDict = await _context.InstallmentMains
            .Select(im => new
            {
                im.CustomerId,
                InstallmentMainId = im.Id,
                im.CompanyId
            }).Where(i => i.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var allInstallmentSubs = await _context.InstallmentSubs
            .Where(sub => !sub.IsPayment && sub.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var installmentGrouped = installmentDebtsDict
            .GroupBy(x => x.CustomerId)
            .ToDictionary(
                g => g.Key,
                g =>
                    allInstallmentSubs
                        .Where(sub => g.Select(im => im.InstallmentMainId).Contains(sub.InstallmentMainId))
                        .Sum(sub => sub.PaymentAmount)
            );

        var customers = await _context.Customers
            .Where(i => i.CompanyId == companyId)
            .Select(c => new { c.Id, c.Name, c.Surname })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var resultTransactions = await transactions.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (resultTransactions.Items.Count == 0)
        {
            return new Paginate<GeneralCustomerBalanceDto>
            {
                Size = resultTransactions?.Size ?? pageRequest.PageSize,
                Index = resultTransactions?.Index ?? pageRequest.PageIndex,
                Count = resultTransactions?.Count ?? 0,
                Pages = resultTransactions?.Pages ?? 0,
                Items = Array.Empty<GeneralCustomerBalanceDto>()
            };
        }

        var mappingArr = resultTransactions.Items.Select(t =>
            {
                var customer = customers.GetValueOrDefault(t.CustomerId!.Value);
                var installmentDebt = installmentGrouped.GetValueOrDefault(t.CustomerId!.Value, 0);
                var cashDebt = t.CurrentBalance - installmentDebt;

                return new GeneralCustomerBalanceDto
                {
                    CustomerId = t.CustomerId!.Value,
                    CurrentAccount = customer != null ? $"{customer.Name} {customer.Surname}" : "",
                    TotalDebt = t.TotalDebt,
                    TotalClaim = t.TotalClaim,
                    CurrentBalance = t.CurrentBalance,
                    InstallmentDebt = installmentDebt,
                    CashDebt = cashDebt,
                    Name = customer?.Name ?? "",
                    Surname = customer?.Surname ?? "",
                    CreatedBy = t.CreatedBy
                };
            })
            .Where(i => i.CashDebt > 0 || i.InstallmentDebt > 0)
            .OrderBy(i => i.Name)
            .ToList();

        var result = new Paginate<GeneralCustomerBalanceDto>
        {
            Size = resultTransactions.Size,
            Index = resultTransactions.Index,
            Count = resultTransactions.Count,
            Pages = resultTransactions.Pages,
            Items = mappingArr
        };

        return result;
    }

    public Paginate<CurrentLastBalanceModel> GetCustomerCurrentDepts(long companyId, PageRequest pageRequest)
    {
        var result = from transaction in _context.AccountingTransactions
                     where transaction.PersonType == (int)PersonTypeEnum.Customer && transaction.CustomerId != null && transaction.PersonType != null
                     join customer in _context.Customers on transaction.CustomerId equals customer.Id
                     join transactionType in _context.AccountingTransactionTypes on transaction.AccountingTransactionTypeId equals transactionType.Id
                     join installmentMain in _context.InstallmentMains on transaction.CustomerId equals installmentMain.CustomerId into installmentGroup
                     from installmentData in installmentGroup.DefaultIfEmpty()
                     select new { transaction, customer, installmentData, transactionType };

        var list = result.ToPaginate(pageRequest.PageIndex, pageRequest.PageSize);

        var resultTransactions = list.Items.Select(x => new CurrentLastBalanceModel
        {
            Dept = x.transaction.Debt,
            Claim = x.transaction.Claim,
            Balance = x.transaction.Balance,
            CustomerId = x.transaction.CustomerId!.Value,
            TransactionType = (TransactionTypeEnum)x.transaction.AccountingTransactionTypeId,
            Name = x.customer.Name,
            Surname = x.customer.Surname,
            TransactionTypeName = x.transactionType.TransactionType,
            Id = x.transaction.Id,
            CreatedAt = x.transaction.CreatedAt,
            TotalInstallmentDebt = 0,
            CreatedBy = x.transaction.CreatedBy,
            PersonType = (PersonTypeEnum)x.transaction.PersonType!.Value,
            InstallmentMainDto = new InstallmentMainDto
            {
                Id = x.installmentData?.Id ?? 0
            }
        }
        ).ToList();

        foreach(var item in resultTransactions)
        {
            if(item.InstallmentMainDto is { Id: 0 })
            {
                continue;
            }
            item.TotalInstallmentDebt = _context.InstallmentSubs.Where(i => i.InstallmentMainId == item.InstallmentMainDto.Id && i.IsPayment == false && i.CompanyId == companyId).Sum(i => i.PaymentAmount);
        }

        if (list.Items.Count == 0)
        {
            return new Paginate<CurrentLastBalanceModel>
            {
                Size = list?.Size ?? pageRequest.PageSize,
                Index = list?.Index ?? pageRequest.PageIndex,
                Count = list?.Count ?? 0,
                Pages = list?.Pages ?? 0,
                Items = Array.Empty<CurrentLastBalanceModel>()
            };
        }

        return new Paginate<CurrentLastBalanceModel>
        {
            Size = list?.Size ?? pageRequest.PageSize,
            Index = list?.Index ?? pageRequest.PageIndex,
            Count = list?.Count ?? 0,
            Pages = list?.Pages ?? 0,
            Items = resultTransactions
        };
    }

    public async Task<Paginate<GeneralCustomerBalanceDto>> GetGeneralCustomerBalance(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var transactions = await _context.AccountingTransactions
       .Where(t => t.CompanyId == companyId && t.CustomerId != null && t.PersonType != null)
       .GroupBy(t => new { t.CustomerId, t.CreatedBy })
       .Select(g => new
       {
           g.Key.CustomerId,
           g.Key.CreatedBy,
           TotalDebt = g.Sum(x => x.Debt),
           TotalClaim = g.Sum(x => x.Claim),
           CurrentBalance = g.Sum(x => x.Debt) - g.Sum(x => x.Claim)
       })
       .Where(x => x.CurrentBalance > 0)
       .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (transactions.Items.Count == 0)
        {
            return new Paginate<GeneralCustomerBalanceDto>
            {
                Size = transactions?.Size ?? pageRequest.PageSize,
                Index = transactions?.Index ?? pageRequest.PageIndex,
                Count = transactions?.Count ?? 0,
                Pages = transactions?.Pages ?? 0,
                Items = Array.Empty<GeneralCustomerBalanceDto>()
            };
        }

        var installmentDebtPerCustomer = await (
            from im in _context.InstallmentMains
            join sub in _context.InstallmentSubs on im.Id equals sub.InstallmentMainId
            where !sub.IsPayment
            group sub by im.CustomerId into g
            select new
            {
                CustomerId = g.Key,
                TotalRemaining = g.Sum(s => s.PaymentAmount),
                CompanyId = g.Select(x => x.CompanyId).FirstOrDefault()
            }
        ).Where(i => i.CompanyId == companyId).ToDictionaryAsync(x => x.CustomerId, x => x.TotalRemaining, cancellationToken);

        var customers = await _context.Customers
            .Where(i => i.CompanyId == companyId)
            .Select(c => new { c.Id, c.Name, c.Surname })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var resultMapping = transactions.Items
            .Select(t =>
            {
                var customer = customers.GetValueOrDefault(t.CustomerId!.Value);
                var installmentDebt = installmentDebtPerCustomer.GetValueOrDefault(t.CustomerId!.Value, 0);
                var cashDebt = t.CurrentBalance - installmentDebt;

                return new GeneralCustomerBalanceDto
                {
                    CustomerId = t.CustomerId!.Value,
                    CurrentAccount = customer != null ? $"{customer.Name} {customer.Surname}" : "",
                    TotalDebt = t.TotalDebt,
                    TotalClaim = t.TotalClaim,
                    CurrentBalance = t.CurrentBalance,
                    InstallmentDebt = installmentDebt,
                    CashDebt = cashDebt,
                    Name = customer?.Name ?? "",
                    Surname = customer?.Surname ?? "",
                    CreatedBy = t.CreatedBy
                };
            })
            .Where(i => i.CashDebt > 0 || i.InstallmentDebt > 0)
            .OrderBy(i => i.Name)
            .ToList();

        var result = new Paginate<GeneralCustomerBalanceDto>
        {
            Size = transactions.Size,
            Index = transactions.Index,
            Count = transactions.Count,
            Pages = transactions.Pages,
            Items = resultMapping
        };

        return result;
    }
    //TODO: GetBalanceListByCustomer den companyid 0 geliyor
    public async Task<Paginate<CustomerBalanceModel>> GetCustomerDepts(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var accountBalances = await GetBalanceListByCustomer(companyId, pageRequest, cancellationToken);

        if (accountBalances == null || accountBalances.Items.Count == 0)
        {
            return new Paginate<CustomerBalanceModel>
            {
                Size = accountBalances?.Size ?? pageRequest.PageSize,
                Index = accountBalances?.Index ?? pageRequest.PageIndex,
                Count = accountBalances?.Count ?? 0,
                Pages = accountBalances?.Pages ?? 0,
                Items = Array.Empty<CustomerBalanceModel>()
            };
        }

        var currentTransactions = accountBalances.Items.Where(i => i.TransactionType != (int)TransactionTypeEnum.Odeme)
            .ToList();

        var result = from transactions in currentTransactions
                     join customer in _context.Customers on transactions.CustomerId equals customer.Id into customerGroup
                     from customerData in customerGroup.DefaultIfEmpty()
                     join installmentMain in _context.InstallmentMains on transactions.CustomerId equals installmentMain.CustomerId into installmentGroup
                     from installmentData in installmentGroup.DefaultIfEmpty()
                     group new { transactions, installmentData } by new
                     {
                         transactions.CurrentAccount,
                         transactions.CustomerId,
                         Id = installmentData as InstallmentMain == null ? 0 : installmentData.Id,
                         customerData.Name,
                         customerData.Surname,
                         transactions.CompanyId
                     } into grouped
                     select new CustomerBalanceModel
                     {
                         CurrentAccount = grouped.Key.CurrentAccount,
                         CurrentBalance = grouped.Sum(x => x.transactions.Debt) - grouped.Sum(x => x.transactions.Claim),
                         CustomerId = grouped.Key.CustomerId!.Value,
                         TotalDebt = grouped.Sum(x => x.transactions.Debt),
                         TotalClaim = grouped.Sum(x => x.transactions.Claim),
                         InstallmentDept = grouped.Any(x => x.installmentData != null) ? grouped.Sum(x => x.transactions.Debt) - grouped.Sum(x => x.transactions.Claim) - RemainInstallmentDebt(grouped.Key.Id, companyId) : 0,
                         CashDebt = grouped.Any(x => x.installmentData != null) ? grouped.Sum(x => x.transactions.Debt) - grouped.Sum(x => x.transactions.Claim) - RemainInstallmentDebt(grouped.Key.Id, companyId) : grouped.Sum(x => x.transactions.Debt) - grouped.Sum(x => x.transactions.Claim),
                         Name = grouped.Key.Name,
                         Surname = grouped.Key.Surname,
                         CompanyId = grouped.Key.CompanyId
                     };

        return result.Where(i => i.CompanyId == companyId && i.CashDebt > 0)
            .AsQueryable()
            .ToPaginate(pageRequest.PageIndex, pageRequest.PageSize);
    }

    private decimal RemainInstallmentDebt(long mainId, long companyId)
    {
        var sumValue = _context.InstallmentSubs.Where(i => i.InstallmentMainId == mainId && i.IsPayment == false && i.CompanyId == companyId).Sum(i => i.PaymentAmount);
        return sumValue;
    }

    private IQueryable<AccountingTransactionModel> GetBalanceQueryable(long companyId)
    {
        return _context.AccountingTransactions
            .AsNoTracking()
            .Include(i => i.AccountingTransactionType)
            .Where(i => i.CompanyId == companyId)
            .Select(i => new AccountingTransactionModel
            {
                Id = i.Id,
                CurrentAccount = string.Empty,
                Debt = i.Debt,
                Claim = i.Claim,
                Balance = i.Balance,
                RelatingId = i.RelatingId,
                CreatedAt = i.CreatedAt,
                CreatedBy = i.CreatedBy,
                CustomerId = i.CustomerId,
                TransactionTypeName = i.AccountingTransactionType.TransactionType,
                TransactionType = i.AccountingTransactionTypeId,
                PersonType = i.PersonType,
                ProcessAt = i.ProcessAt,
                SupplierId = i.SupplierId,
                WarehouseTransactionId = i.SupplierId
            });
    }

    private IQueryable<AccountingTransactionModel> GetBalanceForCustomerQueryable(long companyId)
    {
        return _context.AccountingTransactions
            .AsNoTracking()
            .Include(i => i.AccountingTransactionType)
            .Where(i => i.CompanyId == companyId && i.CustomerId != null)
            .Select(i => new AccountingTransactionModel
            {
                Id = i.Id,
                CurrentAccount = string.Empty,
                Debt = i.Debt,
                Claim = i.Claim,
                Balance = i.Balance,
                RelatingId = i.RelatingId,
                CreatedAt = i.CreatedAt,
                CreatedBy = i.CreatedBy,
                CustomerId = i.CustomerId,
                TransactionTypeName = i.AccountingTransactionType.TransactionType,
                TransactionType = i.AccountingTransactionTypeId,
                PersonType = i.PersonType,
                ProcessAt = i.ProcessAt,
                SupplierId = i.SupplierId,
                WarehouseTransactionId = i.SupplierId
            });
    }

    private IQueryable<AccountingTransactionModel> GetBalanceQueryableByCustomer(long companyId)
    {
        return _context.AccountingTransactions
            .AsNoTracking()
            .Include(i => i.AccountingTransactionType)
            .Where(i => i.CompanyId == companyId)
            .Select(i => new AccountingTransactionModel
            {
                Id = i.Id,
                CurrentAccount = string.Empty,
                Debt = i.Debt,
                Claim = i.Claim,
                Balance = i.Balance,
                RelatingId = i.RelatingId,
                CreatedAt = i.CreatedAt,
                CreatedBy = i.CreatedBy,
                CustomerId = i.CustomerId,
                TransactionTypeName = i.AccountingTransactionType.TransactionType,
                TransactionType = i.AccountingTransactionTypeId,
                PersonType = i.PersonType,
                ProcessAt = i.ProcessAt,
                SupplierId = i.SupplierId,
            });
    }


    private async Task<Paginate<AccountingTransactionModel>> GetBalanceList(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var result = GetBalanceQueryable(companyId).ToPaginate(pageRequest.PageIndex, pageRequest.PageSize);

        if (result.Items.Count == 0)
        {
            return new Paginate<AccountingTransactionModel>
            {
                Size = result?.Size ?? pageRequest.PageSize,
                Index = result?.Index ?? pageRequest.PageIndex,
                Count = result?.Count ?? 0,
                Pages = result?.Pages ?? 0,
                Items = Array.Empty<AccountingTransactionModel>()
            };
        }

        foreach (var item in result.Items)
        {
            long tempId = 0;
            if (item.CustomerId.HasValue)
                tempId = item.CustomerId!.Value;
            if (item.SupplierId.HasValue)
                tempId = item.SupplierId!.Value;
            var model = await GetAccountName(tempId, item.PersonType!.Value, cancellationToken);
            item.CurrentAccount = model.GetFullName();
        }

        return result;
    }

    private async Task<Paginate<AccountingTransactionModel>> GetBalanceListByCustomer(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {

        var result = GetBalanceQueryableByCustomer(companyId).ToPaginate(pageRequest.PageIndex, pageRequest.PageSize);

        if (result.Items.Count == 0)
        {
            return new Paginate<AccountingTransactionModel>
            {
                Size = result?.Size ?? pageRequest.PageSize,
                Index = result?.Index ?? pageRequest.PageIndex,
                Count = result?.Count ?? 0,
                Pages = result?.Pages ?? 0,
                Items = Array.Empty<AccountingTransactionModel>()
            };
        }

        foreach (var item in result.Items)
        {
            if(!item.CustomerId.HasValue)
                continue;

            var model = await GetAccountName(item.CustomerId.Value, item.PersonType!.Value, cancellationToken);
            item.CurrentAccount = model.GetFullName();
            item.CompanyId = companyId;
        }

        return result;
    }
    private async Task<IBaseIdentityObject> GetAccountName(long customerId, int personType, CancellationToken cancellationToken)
    {
        if (personType == (int)PersonTypeEnum.Customer)
        {
            return await _context.Customers.AsNoTracking().FirstOrDefaultAsync(i => i.Id == customerId, cancellationToken);
        }
        if (personType == (int)PersonTypeEnum.Supplier)
        {
            return await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(i => i.Id == customerId, cancellationToken);
        }
        if (personType == (int)PersonTypeEnum.Staff)
        {
            return await _context.Staffs.AsNoTracking().FirstOrDefaultAsync(i => i.Id == customerId, cancellationToken);
        }
        return null;
    }

    public async Task<Paginate<AccountingTransactionModel>> GetAccountTransactionsAsync(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var transactions = await _context.AccountingTransactions
            .AsNoTracking()
            .Include(x => x.AccountingTransactionType)
            .Where(i => i.CustomerId != null)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (transactions.Items.Count == 0)
        {
            return new Paginate<AccountingTransactionModel>
            {
                Size = transactions?.Size ?? pageRequest.PageSize,
                Index = transactions?.Index ?? pageRequest.PageIndex,
                Count = transactions?.Count ?? 0,
                Pages = transactions?.Pages ?? 0,
                Items = Array.Empty<AccountingTransactionModel>()
            };
        }

        var customerIds = transactions.Items.Where(x => x.PersonType == 1).Select(x => x.CustomerId).Distinct().ToList();
        var supplierIds = transactions.Items.Where(x => x.PersonType == 2).Select(x => x.CustomerId).Distinct().ToList();
        var staffIds = transactions.Items.Where(x => x.PersonType == 3).Select(x => x.CustomerId).Distinct().ToList();

        var customers = await _context.Customers
            .AsNoTracking()
            .Where(x => customerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var suppliers = await _context.Suppliers
            .AsNoTracking()
            .Where(x => supplierIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var staffs = await _context.Staffs
            .AsNoTracking()
            .Where(x => staffIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var resultMapping = transactions.Items.Select(tx =>
        {
            string currentAccount = tx.PersonType switch
            {
                1 when customers.TryGetValue(tx.CustomerId!.Value, out var customer) => $"{customer.Name} {customer.Surname}",
                2 when suppliers.TryGetValue(tx.CustomerId!.Value, out var supplier) => supplier.CompanyName,
                3 when staffs.TryGetValue(tx.CustomerId!.Value, out var staff) => $"{staff.Name} {staff.Surname}",
                _ => "Tanımsız"
            };

            return new AccountingTransactionModel
            {
                Id = tx.Id,
                CurrentAccount = currentAccount,
                Debt = tx.Debt,
                Claim = tx.Claim,
                Balance = tx.Balance,
                RelatingId = tx.RelatingId,
                CreatedAt = tx.CreatedAt,
                CreatedBy = tx.CreatedBy,
                CustomerId = tx.CustomerId!.Value,
                TransactionType = tx.AccountingTransactionTypeId,
                TransactionTypeName = tx.AccountingTransactionType!.TransactionType,
                PersonType = tx.PersonType ?? 0,
                ProcessAt = tx.ProcessAt ?? DateTime.MinValue
            };
        }).ToList();

        var result = new Paginate<AccountingTransactionModel>
        {
            Size = transactions.Size,
            Index = transactions.Index,
            Count = transactions.Count,
            Pages = transactions.Pages,
            Items = resultMapping
        };

        return result;
    }


    public async Task<Paginate<CurrentBalanceModel>> GetCurrentBalancesAsync(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var transactions = await _context.AccountingTransactions
            .AsNoTracking()
            .Where(x =>
                x.AccountingTransactionTypeId != 6 &&
                x.AccountingTransactionTypeId != 7 &&
                x.CompanyId == companyId && x.CustomerId != null)
            .GroupBy(x => new
            {
                x.CustomerId,
                x.RelatingId,
                x.AccountingTransactionTypeId,
                x.CreatedBy
            })
            .Select(g => new
            {
                g.Key.CustomerId,
                g.Key.RelatingId,
                g.Key.AccountingTransactionTypeId,
                g.Key.CreatedBy,
                TotalDebt = g.Sum(x => x.Debt),
                TotalClaim = g.Sum(x => x.Claim)
            })
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (transactions.Items.Count == 0)
        {
            return new Paginate<CurrentBalanceModel>
            {
                Size = transactions?.Size ?? pageRequest.PageSize,
                Index = transactions?.Index ?? pageRequest.PageIndex,
                Count = transactions?.Count ?? 0,
                Pages = transactions?.Pages ?? 0,
                Items = Array.Empty<CurrentBalanceModel>()
            };
        }

        var customerIds = transactions.Items.Select(x => x.CustomerId).Distinct().ToList();

        var mains = await _context.InstallmentMains
            .AsNoTracking()
            .Where(x => customerIds.Contains(x.CustomerId))
            .ToDictionaryAsync(x => x.CustomerId, cancellationToken);

        var subs = await _context.InstallmentSubs
            .AsNoTracking()
            .Where(x => x.IsPayment)
            .ToListAsync(cancellationToken);

        var customers = await _context.Customers
            .AsNoTracking()
            .Where(x => customerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);


        var resultMapping = transactions.Items.Select(x =>
        {
            mains.TryGetValue(x.CustomerId!.Value, out var main);
            customers.TryGetValue(x.CustomerId!.Value, out var customer);

            var totalPayment = subs
                .Where(s => main != null && s.InstallmentMainId == main.Id)
                .Sum(s => s.PaymentAmount);

            var remainingDebt = main != null
                ? CalculateRemainingDebt(main.Id)
                : 0;

            return new CurrentBalanceModel
            {
                CustomerId = x.CustomerId!.Value,
                CurrentAccount = customer != null ? $"{customer.Name} {customer.Surname}" : "Tanımsız",
                CurrentBalance = x.TotalDebt - x.TotalClaim,
                WithInterestAmount = main?.WithInterestAmount ?? 0,
                MainDept = main?.MainDept ?? 0,
                InstallmentId = main?.Id ?? 0,
                RelatingId = x.RelatingId,
                TotalPayment = totalPayment,
                TransactionType = x.AccountingTransactionTypeId,
                TotalInstallmentDebt = remainingDebt,
                CreatedBy = x.CreatedBy
            };
        }).ToList();

        var result = new Paginate<CurrentBalanceModel>
        {
            Size = transactions.Size,
            Index = transactions.Index,
            Count = transactions.Count,
            Pages = transactions.Pages,
            Items = resultMapping
        };

        return result;
    }

    private decimal CalculateRemainingDebt(long installmentMainId)
    {
        var withInterest = _context.InstallmentMains
            .AsNoTracking()
            .Where(x => x.Id == installmentMainId)
            .Select(x => (decimal?)x.WithInterestAmount)
            .FirstOrDefault();

        var paid = _context.InstallmentSubs
            .AsNoTracking()
            .Where(x => x.InstallmentMainId == installmentMainId && x.IsPayment)
            .Sum(x => x.PaymentAmount);

        return (withInterest ?? 0) - paid;
    }

    public async Task<Paginate<CurrentBalanceModel>> GetMyDepts(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var transactions = await _context.AccountingTransactions
            .AsNoTracking()
            .Where(x =>
                x.AccountingTransactionTypeId != 6 &&
                x.AccountingTransactionTypeId != 7 &&
                x.CompanyId == companyId && x.CustomerId != null)
            .GroupBy(x => new
            {
                x.CustomerId,
                x.RelatingId,
                x.AccountingTransactionTypeId,
                x.CreatedBy
            })
            .Select(g => new
            {
                g.Key.CustomerId,
                g.Key.RelatingId,
                g.Key.AccountingTransactionTypeId,
                g.Key.CreatedBy,
                TotalDebt = g.Sum(x => x.Debt),
                TotalClaim = g.Sum(x => x.Claim)
            })
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (transactions.Items.Count == 0)
        {
            return new Paginate<CurrentBalanceModel>
            {
                Size = transactions?.Size ?? pageRequest.PageSize,
                Index = transactions?.Index ?? pageRequest.PageIndex,
                Count = transactions?.Count ?? 0,
                Pages = transactions?.Pages ?? 0,
                Items = Array.Empty<CurrentBalanceModel>()
            };
        }

        var customerIds = transactions.Items.Select(x => x.CustomerId).Distinct().ToList();

        var mains = await _context.InstallmentMains
            .AsNoTracking()
            .Where(x => customerIds.Contains(x.CustomerId))
            .ToDictionaryAsync(x => x.CustomerId, cancellationToken);

        var subs = await _context.InstallmentSubs
            .AsNoTracking()
            .Where(x => x.IsPayment)
            .ToListAsync(cancellationToken);

        var customers = await _context.Customers
            .AsNoTracking()
            .Where(x => customerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var mappedResult = transactions.Items.Select(x =>
        {
            mains.TryGetValue(x.CustomerId!.Value, out var main);
            customers.TryGetValue(x.CustomerId!.Value, out var customer);

            var totalPayment = subs
                .Where(s => main != null && s.InstallmentMainId == main.Id)
                .Sum(s => s.PaymentAmount);

            var remainingDebt = main != null
                ? CalculateRemainingDebt(main.Id)
                : 0;

            return new CurrentBalanceModel
            {
                CustomerId = x.CustomerId!.Value,
                CurrentAccount = customer != null ? $"{customer.Name} {customer.Surname}" : "Tanımsız",
                CurrentBalance = x.TotalDebt - x.TotalClaim,
                WithInterestAmount = main?.WithInterestAmount ?? 0,
                MainDept = main?.MainDept ?? 0,
                InstallmentId = main?.Id ?? 0,
                RelatingId = x.RelatingId,
                TotalPayment = totalPayment,
                TransactionType = x.AccountingTransactionTypeId,
                TotalInstallmentDebt = remainingDebt,
                CreatedBy = x.CreatedBy
            };
        }).ToList();

        var result = new Paginate<CurrentBalanceModel>
        {
            Size = transactions.Size,
            Index = transactions.Index,
            Count = transactions.Count,
            Pages = transactions.Pages,
            Items = mappedResult
        };

        return result;
    }

    public async Task<Paginate<AccountingTransactionModel>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await GetBalanceList(companyId, pageRequest, cancellationToken);
    }

    public async Task<AccountingTransaction> Remove(long id, long createdBy, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        resource.IsDeleted = true;
        resource.DeletedBy = createdBy;
        resource.DeletedAt = DateTime.UtcNow;
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<AccountingTransaction> Update(AccountingTransaction resource, CancellationToken cancellationToken)
    {
        _context.AccountingTransactions.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Paginate<AccountingTransactionModel>> GetByFilter(PageRequestWithFilterAccounting pageRequest, CancellationToken cancellationToken)
    {
        var filterResource = pageRequest.FilterAccounting;
        var paginateRequest = pageRequest.PageRequest;

        List<AccountingTransactionModel> list;
        if (filterResource.CustomerId != 0 && filterResource.CustomerType != 0)
        {
            var query = _context.AccountingTransactions
                .Include(i => i.AccountingTransactionType)
                .AsNoTracking()
                .Where(i => i.CustomerId != null && i.PersonType != null && i.CustomerId == filterResource.CustomerId
                && i.PersonType == filterResource.CustomerType && i.CompanyId == filterResource.CompanyId);

            if (filterResource.StartTime.HasValue && filterResource.FinishTime.HasValue)
            {
                query = query.Where(i => i.CreatedAt >= filterResource.StartTime && i.CreatedAt <= filterResource.FinishTime);
            }

            if (filterResource.TransactionTypeId != 0)
            {
                query = query.Where(i => i.AccountingTransactionTypeId == filterResource.TransactionTypeId);
            }

            var queryResult = await query.ToPaginateAsync(paginateRequest.PageIndex, paginateRequest.PageSize, cancellationToken: cancellationToken);

            if (queryResult.Items.Count == 0)
            {
                return new Paginate<AccountingTransactionModel>
                {
                    Size = queryResult?.Size ?? paginateRequest.PageSize,
                    Index = queryResult?.Index ?? paginateRequest.PageIndex,
                    Count = queryResult?.Count ?? 0,
                    Pages = queryResult?.Pages ?? 0,
                    Items = Array.Empty<AccountingTransactionModel>()
                };
            }

            list = queryResult.Items.Select(at => new AccountingTransactionModel
            {
                Id = at.Id,
                CurrentAccount = GetAccountName(at.CustomerId!.Value, at.PersonType!.Value, cancellationToken).Result.GetFullName(),
                Debt = at.Debt,
                Claim = at.Claim,
                Balance = at.Balance,
                RelatingId = at.RelatingId,
                CreatedAt = at.CreatedAt,
                CreatedBy = at.CreatedBy,
                CustomerId = at.CustomerId!.Value,
                TransactionTypeName = at.AccountingTransactionType!.TransactionType,
                TransactionType = at.AccountingTransactionTypeId,
                PersonType = at.PersonType,
                ProcessAt = at.ProcessAt
            }).ToList();

            var result = new Paginate<AccountingTransactionModel>
            {
                Size = queryResult.Size,
                Index = queryResult.Index,
                Count = queryResult.Count,
                Pages = queryResult.Pages,
                Items = list
            };

            return result;
        }
        else
        {
            var query = _context.AccountingTransactions
                .Include(i => i.AccountingTransactionType)
                .AsNoTracking()
                .Where(i => i.CustomerId != null && i.PersonType != null && i.CompanyId == filterResource.CompanyId);

            if (filterResource.StartTime.HasValue && filterResource.FinishTime.HasValue)
            {
                query = query.Where(i => i.CreatedAt >= filterResource.StartTime && i.CreatedAt <= filterResource.FinishTime);
            }

            if (filterResource.TransactionTypeId != 0)
            {
                query = query.Where(i => i.AccountingTransactionTypeId == filterResource.TransactionTypeId);
            }

            var queryResult = await query.ToPaginateAsync(paginateRequest.PageIndex, paginateRequest.PageSize, cancellationToken);

            if (queryResult.Items.Count == 0)
            {
                return new Paginate<AccountingTransactionModel>
                {
                    Size = queryResult?.Size ?? paginateRequest.PageSize,
                    Index = queryResult?.Index ?? paginateRequest.PageIndex,
                    Count = queryResult?.Count ?? 0,
                    Pages = queryResult?.Pages ?? 0,
                    Items = Array.Empty<AccountingTransactionModel>()
                };
            }

            list = queryResult.Items.Select(at => new AccountingTransactionModel
            {
                Id = at.Id,
                CurrentAccount = GetAccountName(at.CustomerId!.Value, at.PersonType!.Value, cancellationToken).Result.GetFullName(),
                Debt = at.Debt,
                Claim = at.Claim,
                Balance = at.Balance,
                RelatingId = at.RelatingId,
                CreatedAt = at.CreatedAt,
                CreatedBy = at.CreatedBy,
                CustomerId = at.CustomerId!.Value,
                TransactionTypeName = at.AccountingTransactionType!.TransactionType,
                TransactionType = at.AccountingTransactionTypeId,
                PersonType = at.PersonType,
                ProcessAt = at.ProcessAt
            }).ToList();

            var result = new Paginate<AccountingTransactionModel>
            {
                Size = queryResult.Size,
                Index = queryResult.Index,
                Count = queryResult.Count,
                Pages = queryResult.Pages,
                Items = list
            };

            return result;
        }
    }

    public async Task<AccountingTransactionTemp> AddTemp(AccountingTransactionTemp resource, CancellationToken cancellationToken)
    {
        resource.Balance = 0;
        resource.Debt = resource.Debt;
        resource.Claim = 0;
        await _context.AccountingTransactionTemps.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<AccountsStatusResource> AccountsStatus(long companyId, CancellationToken cancellationToken)
    {
        var totalCompanyDept = await _context.AccountingTransactions
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .SumAsync(i => i.Claim, cancellationToken);
        var totalCustomerDept = await _context.AccountingTransactions
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .SumAsync(i => i.Debt, cancellationToken);
        return new AccountsStatusResource()
        {
            TotalCompanyDept = totalCompanyDept,
            TotalCustomerDept = totalCustomerDept
        };
    }

    public async Task<Paginate<AccountingTransactionModel>> ListByCustomer(long customerId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await GetBalanceListByCustomer(customerId, pageRequest, cancellationToken);
    }
}
