using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Timemula.Domain.Enums;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.EducatorLessonCostRepositories;
using Timemula.Application.Repositories.CashBoxTransactionRepositories;
using Timemula.Application.Repositories.ActualCustomerLessonRepositories;
using Timemula.Domain.Entities;
using System.Threading;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;
using Timemula.Domain;

namespace Timemula.Persistence.Repositories.EducatorLessonCostRepositories;

public class EducatorLessonCostRepository(
    TimemulaDbContext context,
    IUnitOfWork unitOfWork,
    IActualCustomerLessonRepository repo,
    ICashBoxTransactionRepository cashBoxTransactionRepository)
    : BaseRepository(context, unitOfWork), IEducatorLessonCostRepository
{
    public async Task<EducatorCost> Add(EducatorCostModel resource, CancellationToken cancellationToken)
    {
        var cost = new EducatorCost
        {
            CashBoxId = resource.CashBoxId,
            Cost = resource.Cost,
            Description = resource.Description,
            EducatorId = resource.EducatorId,
            FinishDate = resource.FinishDate,
            LessonId = resource.LessonId,
            PackageId = resource.PackageId,
            StartDate = resource.StartDate,
            TransactionTypeId = resource.TransactionType,
            SeanceId = resource.Id,
            ApproveType = resource.ApproveType
        };

        await _context.EducatorCosts.AddAsync(cost, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        var customerLesson = await _context.CustomerLessons
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == resource.Id, cancellationToken);

        customerLesson.IsPayedToEducator = true;

        _context.CustomerLessons.Update(customerLesson);

        await _context.SaveChangesAsync(cancellationToken);

        if (resource.CashBoxId.HasValue)
        {
            var boxTransaction = new CashBoxTransaction()
            {
                CashBoxId = cost.CashBoxId ?? 0,
                Cost = cost.Cost,
                TransactionTypeId = (int)CashBoxTransactionEnum.Expense,
                SeanceId = resource.Id
            };

            await cashBoxTransactionRepository.Add(boxTransaction, cancellationToken);
        }

        var paymentResource = new SetEducatorPaymentResource
        {
            EducatorId = cost.EducatorId,
            CurrentDate = cost.CreatedAt,
            LessonId = cost.LessonId,
            CompanyId = cost.CompanyId
        };

        await repo.SetPaymentEducator(paymentResource, cancellationToken); // update actual customer lesson

        return cost;
    }

    public async Task<IEnumerable<EducatorCost>> GetByEducator(long educatorId, CancellationToken cancellationToken)
    {
        return await _context.EducatorCosts
            .Include(i => i.Staff)
            .Include(i => i.LessonPackage)
            .Include(i => i.Lesson)
            .Include(i => i.CashBox)
            .Include(i => i.Staff).ThenInclude(i => i.LessonEducators)
            .AsNoTracking()
            .Where(i => i.EducatorId == educatorId)
            .ToListAsync(cancellationToken);
    }

    private async Task<EducatorCost> GetEducatorCostDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.EducatorCosts.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<DoneLessonDto>> GetDoneLessons(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var result =
             from cl in _context.CustomerLessons
             join c in _context.Classrooms on cl.ClassroomId equals c.Id
             join s in _context.Staffs on cl.EducatorId equals s.Id
             join ap in _context.ArtPackages on cl.LessonPackageId equals ap.Id
             join l in _context.Lessons on cl.LessonId equals l.Id
             where cl.IsDone && cl.CompanyId == companyId
             select new
             {
                 cl,
                 c,
                 s,
                 ap,
                 l
             };

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<DoneLessonDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }


        var items = pagedData.Items.Select(i => new DoneLessonDto
        {
            Id = i.cl.Id,
            ClassroomId = i.cl.ClassroomId,
            ClassromName = i.c.ClassromName,
            EducatorId = i.cl.EducatorId,
            EducatorName = i.s.Name + " " + i.s.Surname,
            IsDone = i.cl.IsDone,
            ArtPackageId = i.cl.LessonPackageId,
            ArtPackageName = i.ap.LessonPackageName,
            LessonId = i.cl.LessonId,
            LessonName = i.l.LessonName,
            CurrentDate = i.cl.StartDate,
            CreatedBy = i.cl.CreatedBy,
            IsPayedToEducator = i.cl.IsPayedToEducator
        }
    ).ToList();

        return new Paginate<DoneLessonDto>
        {
            Items = items,
            Pages = pagedData.Pages,
            Size = pagedData.Size,
            Count = pagedData.Count,
            Index = pagedData.Index
        };
    }

    public async Task<Paginate<CustomerLesson>> GetDoneLessonsByEducator(PageRequest pageRequest, long educatorId, CancellationToken cancellationToken)
    {
        return await _context.CustomerLessons
            .AsNoTracking()
            .Include(i => i.Staff)
            .Include(i => i.Staff).ThenInclude(i => i.LessonEducators)
            .Include(i => i.Classroom)
            .Include(i => i.LessonPackage)
            .Include(i => i.Lesson)
            .Where(i => i.EducatorId == educatorId
            && i.IsPayedToEducator == false
            && i.IsDone == true)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<IEnumerable<EducatorCostProgramDto>> GetProgramByEducator(long educatorId, CancellationToken cancellationToken)
    {
        var result = await (
            from acl in _context.ActualCustomerLessons
            join s in _context.Staffs on acl.EducatorId equals s.Id
            join c in _context.Classrooms on acl.ClassroomId equals c.Id
            join l in _context.Lessons on acl.LessonId equals l.Id
            join ap in _context.ArtPackages on acl.LessonPackageId equals ap.Id
            join pc in _context.PackageClassrooms
                on new { acl.LessonId, acl.ClassroomId }
                equals new { pc.LessonId, pc.ClassroomId }
            where (acl.EducatorId == educatorId && acl.IsPayedToEducator == false) || acl.IsPayedToEducator == null
            group new { acl, s, c, l, ap, pc } by new
            {
                acl.LessonPackageId,
                acl.ClassroomId,
                acl.EducatorId,
                acl.StartDate,
                acl.FinishDate,
                s.Name,
                s.Surname,
                c.ClassromName,
                acl.LessonId,
                l.LessonName,
                ap.LessonPackageName,
                c.Quta,
                pc.MinCapacity,
                pc.MaxCapacity,
                acl.CreatedBy
            }
            into g
            select new EducatorCostProgramDto
            {
                LessonPackageId = g.Key.LessonPackageId,
                ClassroomId = g.Key.ClassroomId,
                EducatorId = g.Key.EducatorId,
                StartDate = g.Key.StartDate,
                FinishDate = g.Key.FinishDate,
                Name = g.Key.Name,
                Surname = g.Key.Surname,
                ClassromName = g.Key.ClassromName,
                LessonId = g.Key.LessonId,
                LessonName = g.Key.LessonName,
                LessonPackageName = g.Key.LessonPackageName,
                TotalCustomer = g.Count(),
                ClassroomQuta = g.Key.Quta,
                MinCapacity = g.Key.MinCapacity,
                MaxCapacity = g.Key.MaxCapacity,
                CreatedBy = g.Key.CreatedBy
            }
        ).ToListAsync(cancellationToken);

        return result;
    }

    public async Task<Paginate<EducatorCostDto>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var result =
            from ec in _context.EducatorCosts
            join s in _context.Staffs on ec.EducatorId equals s.Id
            join ap in _context.ArtPackages on ec.PackageId equals ap.Id
            join l in _context.Lessons on ec.LessonId equals l.Id
            join cb in _context.CashBoxes on ec.CashBoxId equals cb.Id
            where ec.CompanyId == companyId
            select new
            {
                ec, s, ap, l, cb
            };

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<EducatorCostDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }

        var itemsData = pagedData.Items.Select(i=> new EducatorCostDto
            {
                Id = i.ec.Id,
                EducatorId = i.ec.EducatorId,
                PackageId = i.ec.PackageId,
                LessonId = i.ec.LessonId,
                StartDate = i.ec.StartDate,
                FinishDate = i.ec.FinishDate,
                Cost = i.ec.Cost,
                Description = i.ec.Description,
                CreatedAt = i.ec.CreatedAt,
                CreatedBy = i.ec.CreatedBy,
                TransactionType = i.ec.TransactionTypeId,
                ChangedAt = i.ec.UpdatedAt,
                ChangedBy = i.ec.UpdatedBy,
                CashBoxId = i.ec.CashBoxId ?? 0,
                Name = i.s.Name,
                Surname = i.s.Surname,
                ArtPackageName = i.ap.LessonPackageName,
                LessonName = i.l.LessonName,
                CashBoxName = i.cb.CashBoxName
            }
        ).ToList();

        return new Paginate<EducatorCostDto>
        {
            Items = itemsData,
            Count = pagedData.Count,
            Index = pagedData.Index,
            Pages = pagedData.Pages,
            Size = pagedData.Size
        };
    }

    public async Task<Paginate<EducatorCostDto>> ListByFilter(PageRequest pageRequest, EducatorCostFilter filter, CancellationToken cancellationToken)
    {
        var result =
            from ec in _context.EducatorCosts
            join s in _context.Staffs on ec.EducatorId equals s.Id
            join ap in _context.ArtPackages on ec.PackageId equals ap.Id
            join l in _context.Lessons on ec.LessonId equals l.Id
            join cb in _context.CashBoxes on ec.CashBoxId equals cb.Id
            where ec.CompanyId == filter.CompanyId
            select new
            {
                ec, s, ap, l, cb
            };

        if (filter.StartDate.HasValue && filter.EndDate.HasValue)
        {
            var startDate = DateTime.SpecifyKind(DateTime.Parse(filter.StartDate.Value.ToShortDateString() + " 00:00"), DateTimeKind.Utc);
            var endDate = DateTime.SpecifyKind(DateTime.Parse(filter.EndDate.Value.ToShortDateString() + " 23:59"), DateTimeKind.Utc);
            result = result
                .Where(i => i.ec.CreatedAt >= startDate)
                .Where(i => i.ec.CreatedAt <= endDate);
        }
        if (filter.CashBoxId != 0)
            result = result.Where(i => i.ec.CashBoxId == filter.CashBoxId);
        if (filter.EducatorId != 0)
            result = result.Where(i => i.ec.EducatorId == filter.EducatorId);
        if (filter.PackageId != 0)
            result = result.Where(i => i.ec.PackageId == filter.PackageId);
        if (filter.LessonId != 0)
            result = result.Where(i => i.ec.LessonId == filter.LessonId);

        var pagedData = await result.ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (pagedData.Items.Count == 0)
        {
            return new Paginate<EducatorCostDto>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = pageRequest.PageSize,
            };
        }

        var itemsData = pagedData.Items.Select(i => new EducatorCostDto
        {
            Id = i.ec.Id,
            EducatorId = i.ec.EducatorId,
            PackageId = i.ec.PackageId,
            LessonId = i.ec.LessonId,
            StartDate = i.ec.StartDate,
            FinishDate = i.ec.FinishDate,
            Cost = i.ec.Cost,
            Description = i.ec.Description,
            CreatedAt = i.ec.CreatedAt,
            CreatedBy = i.ec.CreatedBy,
            TransactionType = i.ec.TransactionTypeId,
            ChangedAt = i.ec.UpdatedAt,
            ChangedBy = i.ec.UpdatedBy,
            CashBoxId = i.ec.CashBoxId ?? 0,
            Name = i.s.Name,
            Surname = i.s.Surname,
            ArtPackageName = i.ap.LessonPackageName,
            LessonName = i.l.LessonName,
            CashBoxName = i.cb.CashBoxName
        }
        ).ToList();

        return new Paginate<EducatorCostDto>
        {
            Items = itemsData,
            Count = pagedData.Count,
            Index = pagedData.Index,
            Pages = pagedData.Pages,
            Size = pagedData.Size,
        };
    }

    public async Task<EducatorCost> EducatorCostRemove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetEducatorCostDetail(id, cancellationToken);

        var customerLesson = await _context.CustomerLessons
            .FirstOrDefaultAsync(i => i.Id == resource.SeanceId, cancellationToken);

        customerLesson.IsPayedToEducator = false;
        _context.CustomerLessons.Update(customerLesson);

        var boxTransaction = await _context.CashBoxTransactions
            .FirstOrDefaultAsync(i => i.SeanceId == customerLesson.Id, cancellationToken);

        _context.CashBoxTransactions.Remove(boxTransaction);

        _context.EducatorCosts.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<EducatorLessonCost> Update(EducatorLessonCost resource, CancellationToken cancellationToken)
    {
        _context.EducatorLessonCosts.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<EarningEducatorResource> EarningEducator(long companyId, CancellationToken cancellationToken)
    {
        var earningList = new List<EarningEducatorResource>();

        var accountingTransactionList = await _context.AccountingTransactions
            .AsNoTracking()
            .Where(i =>
                i.RelatingId != null &&
                !string.IsNullOrEmpty(i.RelatingId) &&
                i.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        foreach (var item in accountingTransactionList)
        {
            var cost = item.Debt;
            var relationId = item.RelatingId;
            var actualCustomerLesson = await _context.ActualCustomerLessons
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.UnicStrId == relationId, cancellationToken);

            if (actualCustomerLesson?.EducatorId is null) continue;

            var educator = await _context.Staffs.FirstOrDefaultAsync(i => i.Id == actualCustomerLesson.EducatorId, cancellationToken);
            if (educator is null) continue;

            var educatorName = educator.Name + " " + educator.Surname;
            var earning = new EarningEducatorResource()
            {
                Cost = cost,
                EducatorId = educator.Id,
                EducatorName = educatorName
            };
            earningList.Add(earning);
        }

        if (earningList.Count != 0)
            return earningList.OrderByDescending(i => i.Cost).ToList().First();

        return new EarningEducatorResource();
    }

    public async Task<EducatorLessonCost> Remove(long id, CancellationToken cancellationToken)
    {
        var model = await _context.EducatorLessonCosts.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (model is not null)
        {
            _context.EducatorLessonCosts.Remove(model);
            await _unitOfWork.ComplateAsync(cancellationToken);
        }
        return model;
    }

    public async Task<EducatorLessonCost> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.EducatorLessonCosts.SingleOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}
