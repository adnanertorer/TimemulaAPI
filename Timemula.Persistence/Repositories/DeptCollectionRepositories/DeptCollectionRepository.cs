using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.AccountingTransactionRepositories;
using Timemula.Application.Repositories.CashBoxTransactionRepositories;
using Timemula.Application.Repositories.DeptCollectionRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;

namespace Timemula.Persistence.Repositories.DeptCollectionRepositories;

public class DeptCollectionRepository(TimemulaDbContext context, IUnitOfWork unitOfWork, IAccountingTransactionRepositoy repo,
    ICashBoxTransactionRepository cashBoxTransactionRepository) : BaseRepository(context, unitOfWork), IDeptCollectionRepository
{
    public async Task<DeptCollection> Add(DeptCollection resource, CancellationToken cancellationToken)
    {
        if (!resource.CashBoxId.HasValue)
            throw new ArgumentNullException("Kasa id nulll olamaz");

        await _context.DeptCollections.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        var accountingTransaction = new AccountingTransaction()
        {
            Balance = 0,
            Claim = resource.CollectionAmount,
            CustomerId = resource.CustomerId,
            Debt = 0,
            RelatingId = string.Empty,
            AccountingTransactionTypeId = (int)TransactionTypeEnum.Tahsilat,
            PersonType = (int)PersonTypeEnum.Customer
        };
        await repo.Add(accountingTransaction, cancellationToken);

        var boxTransaction = new CashBoxTransaction()
        {
            CashBoxId = resource.CashBoxId.Value,
            Cost = resource.CollectionAmount,
            TransactionTypeId = (int)CashBoxTransactionEnum.Income
        };
        await cashBoxTransactionRepository.Add(boxTransaction, cancellationToken);

        return resource;
    }

    public async Task<DeptCollection> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.DeptCollections.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<DeptCollectionModel>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var query = _context.DeptCollections
            .AsNoTracking()
            .Include(i => i.Customer)
            .Include(i => i.CashBox)
            .Where(i => i.CompanyId == companyId)
            .OrderByDescending(i => i.CreatedAt);

        var result = await query
        .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        var tempList = result.Items.Select(i => new DeptCollectionModel
        {
            Id = i.Id,
            CollectionAmount = i.CollectionAmount,
            CreatedAt = i.CreatedAt,
            CreatedBy = i.CreatedBy,
            ChangedAt = i.UpdatedAt,
            ChangedBy = i.UpdatedBy,
            CashBoxId = i.CashBoxId,
            Description = i.Description,
            CustomerId = i.CustomerId,
            Name = i.Customer.Name,
            Surname = i.Customer.Surname,
            CashBoxName = i.CashBox?.CashBoxName,
            CompanyId = i.CompanyId
        }).ToList();

        return new Paginate<DeptCollectionModel>
        {
            Items = tempList,
            Count = result.Count,
            Index = result.Index,
            Pages = result.Pages,
            Size = result.Size
        };
    }

    public async Task<DeptCollection> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.DeptCollections.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<DeptCollection> Update(DeptCollection resource, CancellationToken cancellationToken)
    {
        _context.DeptCollections.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<InstallmentDeptCollectionResource> AddInstallmentDetail(InstallmentDeptCollectionResource resource, CancellationToken cancellationToken)
    {
        var model = new DeptCollection()
        {
            CashBoxId = resource.CashBoxId,
            CollectionAmount = resource.CollectionAmount,
            CustomerId = resource.CustomerId,
            Description = resource.Description
        };
        await _context.DeptCollections.AddAsync(model, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        var accountingTransaction = new AccountingTransaction()
        {
            Balance = 0,
            Claim = resource.CollectionAmount,
            CustomerId = resource.CustomerId,
            Debt = 0,
            RelatingId = string.Empty,
            AccountingTransactionTypeId = (int)TransactionTypeEnum.TaksitTahsilat,
            PersonType = (int)PersonTypeEnum.Customer
        };
        await repo.Add(accountingTransaction, cancellationToken);
        
        var boxTransaction = new CashBoxTransaction()
        {
            CashBoxId = resource.CashBoxId,
            Cost = resource.CollectionAmount,
            TransactionTypeId = (int)CashBoxTransactionEnum.Income
        };
        await cashBoxTransactionRepository.Add(boxTransaction, cancellationToken);

        var installmentId = resource.InstallmentDetailId;

        var installmentModel = await _context.InstallmentSubs
            .FirstOrDefaultAsync(i => i.Id == installmentId, cancellationToken);
        
        if (installmentModel is null) return resource;
        
        installmentModel.IsPayment = true;
        installmentModel.PaymentAt = resource.CreatedAt;
        _context.InstallmentSubs.Update(installmentModel);
        await _unitOfWork.ComplateAsync(cancellationToken);

        return resource;
    }

    public async Task<Paginate<DeptCollectionModel>> GetByFilter(PageRequest pageRequest, DeptCollectionFilter filter, CancellationToken cancellationToken)
    {
        var resultQueryable =
            from dc in _context.DeptCollections
            join c in _context.Customers on dc.CustomerId equals c.Id
            join cb in _context.CashBoxes on dc.CashBoxId equals cb.Id
            where dc.CompanyId == filter.CompanyId
            orderby dc.CreatedAt descending
            select new
            {
                dc,
                c,
                cb
            };

        var result = await resultQueryable.Where(i => i.dc.CompanyId == filter.CompanyId)
        .OrderByDescending(i => i.dc.CreatedAt)
        .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        var tempList = result.Items.Select(i => new DeptCollectionModel
        {
            Id = i.dc.Id,
            CollectionAmount = i.dc.CollectionAmount,
            CreatedAt = i.dc.CreatedAt,
            CreatedBy = i.dc.CreatedBy,
            ChangedAt = i.dc.UpdatedAt,
            ChangedBy = i.dc.UpdatedBy,
            CashBoxId = i.dc.CashBoxId,
            Description = i.dc.Description,
            CustomerId = i.dc.CustomerId,
            Name = i.c.Name,
            Surname = i.c.Surname,
            CashBoxName = i.cb.CashBoxName
        }).Where(i => i.CompanyId == filter.CompanyId).OrderByDescending(i => i.CreatedAt).ToList();

        if (filter is { StartDate: not null, EndDate: not null })
        {
            var startDate = DateTime.Parse(filter.StartDate.Value.ToShortDateString() + " 00:00");
            var endDate = DateTime.Parse(filter.EndDate.Value.ToShortDateString() + " 23:59");
            tempList = [.. tempList.Where(i => i.CreatedAt >= startDate).Where(i => i.CreatedAt <= endDate)];
        }
        if(filter.CashBoxId != 0)
        {
            tempList = [.. tempList.Where(i => i.CashBoxId == filter.CashBoxId)];
        }
        if(filter.CustomerId != 0)
        {
            tempList = [.. tempList.Where(i => i.CustomerId == filter.CustomerId)];
        }

        return new Paginate<DeptCollectionModel>
        {
            Items = tempList,
            Count = result.Count,
            Index = result.Index,
            Pages = result.Pages,
            Size = result.Size
        };
    }
}
