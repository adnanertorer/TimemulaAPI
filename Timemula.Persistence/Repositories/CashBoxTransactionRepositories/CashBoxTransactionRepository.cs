using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Domain.Enums;
using Timemula.Domain.Entities;
using Timemula.Application.Repositories.CashBoxTransactionRepositories;
using System.Threading;
using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain;

namespace Timemula.Persistence.Repositories.CashBoxTransactionRepositories;

public class CashBoxTransactionRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), ICashBoxTransactionRepository
{
    public async Task<CashBoxTransaction> Add(CashBoxTransaction resource, CancellationToken cancellationToken)
    {
        await _context.CashBoxTransactions.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<CashBoxTransaction> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.CashBoxTransactions.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<CashBoxTransactionModel>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var result = await _context.CashBoxTransactions
            .AsNoTracking()
            .Include(x => x.CashBox)
            .Include(x => x.CashBoxTransactionType)
            .Where(x => x.CompanyId == companyId)
            .Select(x => new CashBoxTransactionModel
            {
                Id = x.Id,
                CashBoxId = x.CashBoxId,
                CashBoxName = x.CashBox.CashBoxName,
                TransactionTypeId = x.CashBoxTransactionType.Id,
                TransactionType = x.CashBoxTransactionType.TransactionType,
                Cost = x.Cost,
                CreatedAt = x.CreatedAt,
                CreatedBy = x.CreatedBy
            })
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        return result;
    }

    public async Task<IEnumerable<CashBoxReportResource>> CashBoxGeneralReport(long companyId, CancellationToken cancellationToken)
    {
        var list = new List<CashBoxReportResource>();
        var cashBoxes = await _context.CashBoxes
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.CashBoxName)
            .ToListAsync(cancellationToken);
        
        foreach (var id in cashBoxes.Select(item => item.Id))
        {
            var totalIncome = await _context.CashBoxTransactions
                .AsNoTracking()
                .Where(i => i.TransactionTypeId == (int)CashBoxTransactionEnum.Income && i.CashBoxId == id && i.CompanyId == companyId)
                .SumAsync(i=>i.Cost, cancellationToken);
            
            var totalExpenses = await _context.CashBoxTransactions
                .AsNoTracking()
                .Where(i => i.TransactionTypeId == (int)CashBoxTransactionEnum.Expense && i.CashBoxId == id  && i.CompanyId == companyId)
                .SumAsync(i => i.Cost, cancellationToken);
            
            var cashBox = await _context.CashBoxes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
            
            if (cashBox == null) continue;
            
            var resource = new CashBoxReportResource()
            {
                CashBoxName = cashBox.CashBoxName,
                TotalExpence = totalExpenses,
                TotalIncome = totalIncome
            };
            list.Add(resource);
        }
        return list;
    }

    public async Task<Paginate<CashBoxTransactionModel>> ListByFilter(CashBoxFilter filter, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var query = _context.CashBoxTransactions
    .AsNoTracking()
    .Include(x => x.CashBox)
    .Include(x => x.CashBoxTransactionType)
    .Where(x => x.CompanyId == filter.CompanyId)
    .AsQueryable();

        if (filter.CashBoxId != 0)
        {
            query = query.Where(x => x.CashBoxId == filter.CashBoxId);
        }

        if (filter.TransactionTypeId != 0)
        {
            query = query.Where(x => x.TransactionTypeId == filter.TransactionTypeId);
        }

        if (filter.StartDate.HasValue && filter.FinishDate.HasValue)
        {
            query = query.Where(x =>
                x.CreatedAt >= filter.StartDate.Value &&
                x.CreatedAt <= filter.FinishDate.Value);
        }

        var result = await query.OrderBy(x => x.CreatedAt)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        var items = result.Items.Select(x => new CashBoxTransactionModel
        {
            Id = x.Id,
            CashBoxId = x.CashBoxId,
            CashBoxName = x.CashBox.CashBoxName,
            TransactionTypeId = x.CashBoxTransactionType.Id,
            TransactionType = x.CashBoxTransactionType.TransactionType,
            Cost = x.Cost,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy
        }).ToList();

        return new Paginate<CashBoxTransactionModel>
        {
            Count = result.Count,
            Items = items,
            Index = result.Index,
            Pages = result.Pages,
            Size = result.Size
        };
    }

    public async Task<CashBoxTransaction> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.CashBoxTransactions.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<IEnumerable<CashBoxTransactionType>> TransactionTypes(CancellationToken cancellationToken)
    {
        return await _context.CashBoxTransactionTypes
            .AsNoTracking()
            .OrderBy(i => i.TransactionType)
            .ToListAsync(cancellationToken);
    }

    public async Task<CashBoxTransaction> Update(CashBoxTransaction resource, CancellationToken cancellationToken)
    {
        _context.CashBoxTransactions.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
