using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.AccountingTransactionRepositories;
using Timemula.Application.Repositories.InstallmentSubRepositories;
using Timemula.Domain.Entities;
using Timemula.Domain;

namespace Timemula.Persistence.Repositories.InstallmentSubRepositories;

public class InstallmentSubRepository(TimemulaDbContext context, IUnitOfWork unitOfWork, IAccountingTransactionRepositoy accountingTransactionRepository) : 
    BaseRepository(context, unitOfWork), IInstallmentSubRepository
{
    public async Task<InstallmentResultResource> Add(InstallmentResultResource resource, CancellationToken cancellationToken)
    {
        foreach (var item in resource.transactions)
        {
            item.RelatingId = "";
            await accountingTransactionRepository.Add(item, cancellationToken);
        }
        foreach (var sub in resource.PaymentDates.Select(item => new InstallmentSub
                 {
                     CreatedBy = resource.CreatedBy,
                     InstallmentMainId = resource.MainId,
                     IsPayment = false,
                     PaymentAmount = resource.PaymentAmount,
                     PaymentAt = null,
                     PaymentDate = item
                 }))
        {
            await _context.InstallmentSubs.AddAsync(sub, cancellationToken);
        }
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<InstallmentSub> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.InstallmentSubs.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<InstallmentSubDto>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var result =
            from sub in _context.InstallmentSubs
            join main in _context.InstallmentMains on sub.InstallmentMainId equals main.Id
            join customer in _context.Customers on main.CustomerId equals customer.Id
            where sub.CompanyId == companyId
            select new { sub, main, customer };

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<InstallmentSubDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }

        var itemsData = pagedData.Items.Select(i => new InstallmentSubDto
        {
            Id = i.sub.Id,
            InstallmentMainId = i.sub.InstallmentMainId,
            PaymentDate = i.sub.PaymentDate,
            PaymentAmount = i.sub.PaymentAmount,
            IsPayment = i.sub.IsPayment,
            PaymentAt = i.sub.PaymentAt,
            CustomerId = i.customer.Id,
            Name = i.customer.Name,
            Surname = i.customer.Surname,
            CreatedBy = i.sub.CreatedBy
        }
        ).OrderBy(i => i.InstallmentMainId).ThenBy(i => i.PaymentDate).ToList();


        return new Paginate<InstallmentSubDto>
        {
            Items = itemsData,
            Count = pagedData.Count,
            Index = pagedData.Index,
            Pages = pagedData.Pages,
            Size = pagedData.Size,
        };
    }

    public async Task<Paginate<InstallmentSubDto>> ListByMain(PageRequest pageRequest, long installmentMainId, CancellationToken cancellationToken)
    {
        var result = 
            from sub in _context.InstallmentSubs
            join main in _context.InstallmentMains on sub.InstallmentMainId equals main.Id
            join customer in _context.Customers on main.CustomerId equals customer.Id
            where sub.InstallmentMainId == installmentMainId
            select new { sub, main, customer };

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<InstallmentSubDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }

        var itemsData = pagedData.Items.Select(i => new InstallmentSubDto
        {
            Id = i.sub.Id,
            InstallmentMainId = i.sub.InstallmentMainId,
            PaymentDate = i.sub.PaymentDate,
            PaymentAmount = i.sub.PaymentAmount,
            IsPayment = i.sub.IsPayment,
            PaymentAt = i.sub.PaymentAt,
            CustomerId = i.customer.Id,
            Name = i.customer.Name,
            Surname = i.customer.Surname,
            CreatedBy = i.sub.CreatedBy
        }
        ).OrderBy(i => i.PaymentDate).ToList();

        return new Paginate<InstallmentSubDto>
        {
            Items = itemsData,
            Count = pagedData.Count,
            Index = pagedData.Index,
            Pages = pagedData.Pages,
            Size = pagedData.Size,
        };
    }

    public async Task<InstallmentSub> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.InstallmentSubs.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<InstallmentSub> Update(InstallmentSub resource, CancellationToken cancellationToken)
    {
        _context.InstallmentSubs.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
