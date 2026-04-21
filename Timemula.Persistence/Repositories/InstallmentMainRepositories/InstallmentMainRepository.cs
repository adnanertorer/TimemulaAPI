using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.InstallmentMainRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;

namespace Timemula.Persistence.Repositories.InstallmentMainRepositories;

public class InstallmentMainRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IInstallmentMainRepository
{
    public async Task<InstallmentMain> Add(InstallmentResultResource resource, CancellationToken cancellationToken)
    {
        var entity = Map(resource);

        await _context.InstallmentMains.AddAsync(entity, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        var model = await _context.AccountingTransactions.FirstOrDefaultAsync(i => i.Id == entity.AccountTransactionId, cancellationToken);
        if (model is null)
        {
            return entity;
        }

        model.AccountingTransactionTypeId = (int)TransactionTypeEnum.TaksitliSatis;
        model.Balance = entity.WithInterestAmount;
        _context.Update(model);
        await _unitOfWork.ComplateAsync(cancellationToken);

        return entity;
    }

    public async Task<InstallmentMain> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.InstallmentMains.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<InstallmentMainDto>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var result =
            from im in _context.InstallmentMains
            join c in _context.Customers on im.CustomerId equals c.Id
            join u in _context.AdminUsers on im.CreatedBy equals u.Id
            where im.CompanyId == companyId
            select new { im, c, u };

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<InstallmentMainDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }

        var itemsData = pagedData.Items.Select(i => new InstallmentMainDto
        {
            Id = i.im.Id,
            CustomerId = i.im.CustomerId,
            CustomerName = i.c.Name,
            CustomerSurname = i.c.Surname,
            PaymentAmount = i.im.PaymentAmount,
            InterestAmount = i.im.InterestAmount,
            MainDept = i.im.MainDept,
            WithInterestAmount = i.im.WithInterestAmount,
            TotalInstallment = i.im.TotalInstallment,
            InterestPercent = i.im.InterestPercent,
            DayNumber = i.im.DayNumber,
            CreatedBy = i.im.CreatedBy,
            CreatedAt = i.im.CreatedAt,
            CreatedByName = i.u.Name + " " + i.u.Surname
        }).ToList();

        return new Paginate<InstallmentMainDto>
        {
            Items = itemsData,
            Count = pagedData.Count,
            Index = pagedData.Index,
            Pages = pagedData.Pages,
            Size = pagedData.Size
        };
    }

    public async Task<Paginate<InstallmentMainDto>> ListByCustomer(PageRequest pageRequest, long customerId, CancellationToken cancellationToken)
    {
        var result =
            from im in _context.InstallmentMains
            join c in _context.Customers on im.CustomerId equals c.Id
            join u in _context.AdminUsers on im.CreatedBy equals u.Id
            where im.CustomerId == customerId
            select new { im, c, u };

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<InstallmentMainDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }

        var itemsData = pagedData.Items.Select(i => new InstallmentMainDto
        {
            Id = i.im.Id,
            CustomerId = i.im.CustomerId,
            CustomerName = i.c.Name,
            CustomerSurname = i.c.Surname,
            PaymentAmount = i.im.PaymentAmount,
            InterestAmount = i.im.InterestAmount,
            MainDept = i.im.MainDept,
            WithInterestAmount = i.im.WithInterestAmount,
            TotalInstallment = i.im.TotalInstallment,
            InterestPercent = i.im.InterestPercent,
            DayNumber = i.im.DayNumber,
            CreatedBy = i.im.CreatedBy,
            CreatedAt = i.im.CreatedAt,
            CreatedByName = i.u.Name + " " + i.u.Surname
        }).ToList();

        return new Paginate<InstallmentMainDto>
        {
            Items = itemsData,
            Count = pagedData.Count,
            Index = pagedData.Index,
            Pages = pagedData.Pages,
            Size = pagedData.Size
        };
    }

    public async Task<InstallmentMain> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.InstallmentMains.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<InstallmentMain> Update(InstallmentResultResource resource, CancellationToken cancellationToken)
    {
        var entity = await GetDetail(resource.MainId, cancellationToken);
        entity.CustomerId = resource.CustomerId;
        entity.DayNumber = resource.DayNumber;
        entity.InterestAmount = resource.InterestAmount;
        entity.InterestPercent = resource.InterestPercent;
        entity.MainDept = resource.MainDept;
        entity.PaymentAmount = resource.PaymentAmount;
        entity.TotalInstallment = resource.TotalInstallment;
        entity.WithInterestAmount = resource.WithInterestAmount;
        entity.AccountTransactionId = resource.TransactionId;

        _context.InstallmentMains.Update(entity);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return entity;
    }

    private static InstallmentMain Map(InstallmentResultResource resource) => new()
    {
        CustomerId = resource.CustomerId,
        DayNumber = resource.DayNumber,
        InterestAmount = resource.InterestAmount,
        InterestPercent = resource.InterestPercent,
        MainDept = resource.MainDept,
        PaymentAmount = resource.PaymentAmount,
        TotalInstallment = resource.TotalInstallment,
        WithInterestAmount = resource.WithInterestAmount,
        AccountTransactionId = resource.TransactionId,
        CreatedAt = resource.CreatedAt,
        CreatedBy = resource.CreatedBy
    };
}
