using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.AccountingTransactionRepositories;
using Timemula.Application.Repositories.CashBoxTransactionRepositories;
using Timemula.Application.Repositories.PaymentRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;

namespace Timemula.Persistence.Repositories.PaymentRepositories;

public class PaymentRepository(TimemulaDbContext context, IUnitOfWork unitOfWork, IAccountingTransactionRepositoy repo,
    ICashBoxTransactionRepository cashBoxTransactionRepository) : BaseRepository(context, unitOfWork), IPaymentRepository
{
    public async Task<Payment> Add(Payment resource, CancellationToken cancellationToken)
    {
        var accountingTransaction = new AccountingTransaction()
        {
            Balance = 0,
            Claim = 0,
            CustomerId = resource.SupplierId,
            Debt = resource.PaymentAmount,
            RelatingId = "",
            AccountingTransactionTypeId = (int)TransactionTypeEnum.Odeme,
            PersonType = (int)PersonTypeEnum.Supplier
        };
        
        await repo.Add(accountingTransaction, cancellationToken);

        var boxTransaction = new CashBoxTransaction()
        {
            CashBoxId = resource.CashBoxId ?? 0,
            Cost = resource.PaymentAmount,
            TransactionTypeId = (int)CashBoxTransactionEnum.Expense
        };
        await cashBoxTransactionRepository.Add(boxTransaction, cancellationToken);

        await _context.Payments.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        return resource;
    }

    public async Task<Payment> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.Payments.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<Payment>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.Payments
            .Include(i=>i.Supplier)
            .Include(i=>i.CashBox)
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderByDescending(i => i.CreatedAt)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<Payment>> ListByFilter(PageRequest pageRequest, PaymentFilter filter, CancellationToken cancellationToken)
    {
        var list = _context.Payments
            .Include(i => i.Supplier)
            .Include(i => i.CashBox)
            .AsNoTracking()
            .Where(i => i.CompanyId == filter.CompanyId);
        
        if(filter.CashBoxId != 0)
        {
            list = list.Where(i => i.CashBoxId == filter.CashBoxId);
        }

        if (filter is { StartDate: not null, EndDate: not null })
        {
            var firstDate = DateTime.Parse(filter.StartDate.Value.ToShortDateString() + " 00:00");
            var endDate = DateTime.Parse(filter.EndDate.Value.ToShortDateString() + " 23:59");
            list = list
                .Where(i => i.CreatedAt >= firstDate)
                .Where(i => i.CreatedAt <= endDate);
        }

        return await list.OrderBy(i => i.CreatedAt).ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Payment> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.Payments.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Payment> Update(Payment resource, CancellationToken cancellationToken)
    {
        _context.Payments.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
