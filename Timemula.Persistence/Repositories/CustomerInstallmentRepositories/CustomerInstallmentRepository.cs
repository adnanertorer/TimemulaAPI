using Timemula.WebApi.Domain.Resources;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Timemula.Domain.Enums;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Application.Repositories.CustomerInstallmentRepositories;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;
using System.Threading;
using Timemula.Domain;

namespace Timemula.Persistence.Repositories.CustomerInstallmentRepositories;

public class CustomerInstallmentRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), ICustomerInstallmentRepository
{
    public InstallmentResultResource Add(CustomerInstallmentResource resource)
    {
        var installmentResultResource = new InstallmentResultResource();
        var installmentDateList = new List<DateTime>();
        var willPayment = resource.Amount;
        installmentResultResource.MainDept = resource.Amount;
        if (resource.Interest > 0)
        {
            var paymentInterest = willPayment * resource.Interest / 100;
            willPayment = willPayment + paymentInterest;
            installmentResultResource.InterestAmount = paymentInterest;
        }
        var monthlyPayment = willPayment / resource.TotalInstallment;
        for (var i = 1; i <= resource.TotalInstallment; i++)
        {
            var currentDate = DateTime.UtcNow.AddMonths(i);
            currentDate = new DateTime(currentDate.Year, currentDate.Month, resource.DayNumber);
            installmentDateList.Add(currentDate);
        }

        installmentResultResource.PaymentAmount = monthlyPayment;
        installmentResultResource.PaymentDates = installmentDateList;
        installmentResultResource.TotalInstallment = resource.TotalInstallment;
        installmentResultResource.WithInterestAmount = willPayment;
        installmentResultResource.InterestPercent = resource.Interest;
        installmentResultResource.DayNumber = resource.DayNumber;

        // yapılandırma yapılacak. Eski nakit borçtan taksitlendirilmiş borç çıkarılıp kalan borç nakit borç olarak yansıtılacak.
        if (resource.OldDebt is not > 0) return installmentResultResource;
        if (installmentResultResource.WithInterestAmount <= 0) return installmentResultResource;
        
        installmentResultResource.transactions = [];

        var cashDebt = resource.OldDebt.Value - resource.Amount;

                
        var accounting = new AccountingTransaction
        {
            Debt = 0,
            Balance = 0,
            Claim = resource.OldDebt.Value,
            CustomerId = resource.CustomerId,
            PersonType = (int)PersonTypeEnum.Customer,
            AccountingTransactionTypeId = (int)TransactionTypeEnum.Yapilandirma,
            RelatingId = resource.RelatingId // CS9035 hatasını düzeltmek için eklendi
        };

        installmentResultResource.transactions.Add(accounting);

        var accountingCash = new AccountingTransaction
        {
            Debt = cashDebt,
            Balance = 0,
            Claim = 0,
            CustomerId = resource.CustomerId,
            PersonType = (int)PersonTypeEnum.Customer,
            AccountingTransactionTypeId = (int)TransactionTypeEnum.PaketSatis,
            RelatingId = resource.RelatingId // CS9035 hatasını düzeltmek için eklendi
        };

        installmentResultResource.transactions.Add(accountingCash);

        var accountingInstallment = new AccountingTransaction
        {
            Debt = installmentResultResource.WithInterestAmount,
            Balance = 0,
            Claim = 0,
            CustomerId = resource.CustomerId,
            PersonType = (int)PersonTypeEnum.Customer,
            AccountingTransactionTypeId = (int)TransactionTypeEnum.TaksitliSatis,
            RelatingId = resource.RelatingId // CS9035 hatasını düzeltmek için eklendi
        };

        installmentResultResource.transactions.Add(accountingInstallment);
        //AccountingTransaction accountingTransaction = _context.AccountingTransactions.FirstOrDefault(i => i.CustomerId == resource.CustomerId
        //&& i.Balance == resource.OldDebt); //eski tutar ile sorgu yapilacak

        //installmentResultResource.TransactionId = accountingTransaction.Id;


        return installmentResultResource;
    }

    public InstallmentResultResource AddManuel(CustomerInstallment resource)
    {
        var installmentResultResource = new InstallmentResultResource();
        var installmentDateList = new List<DateTime>();
        var willPayment = resource.Amount;
        installmentResultResource.MainDept = resource.Amount;
        if (resource.Interest > 0)
        {
            var paymentInterest = willPayment * resource.Interest  / 100;
            willPayment = willPayment + paymentInterest;
            installmentResultResource.InterestAmount = paymentInterest;
        }
        if(resource.IsManuel == true)
        {
            if (resource.PaymentDate != null) installmentDateList.Add(resource.PaymentDate.Value);
        }

        installmentResultResource.PaymentAmount = willPayment;
        installmentResultResource.PaymentDates = installmentDateList;
        installmentResultResource.TotalInstallment = resource.TotalInstallment;
        installmentResultResource.WithInterestAmount = willPayment;
        installmentResultResource.InterestPercent = resource.Interest;
        installmentResultResource.DayNumber = resource.DayNumber;
          
        // upgrade your life U.Y.L
        // teach your mention T.Y.M,
        // teach your next  T Y N 

        return installmentResultResource;
    }

    public async Task<CustomerInstallment> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.CustomerInstallments.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<CustomerInstallmentModel>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var pagedData = await _context.CustomerInstallments
           .AsNoTracking()
           .Include(x => x.Customer)
           .Where(i => i.CompanyId == companyId)
           .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        var result = pagedData.Items.Select(x => new CustomerInstallmentModel
        {
            Id = x.Id,
            CustomerId = x.CustomerId,
            CustomerName = x.Customer.Name + " " + x.Customer.Surname,
            TotalInstallment = x.TotalInstallment,
            DayNumber = x.DayNumber,
            Interest = x.Interest,
            IsPackage = x.IsPackage,
            ServiceId = x.ServiceId,
            Amount = x.Amount,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy
        });

        return new Paginate<CustomerInstallmentModel>
        {
            Count = pagedData.Count,
            Index = pagedData.Index,
            Items = [.. result],
            Pages = pagedData.Pages,
            Size = pagedData.Size
        };
    }

    public async Task<Paginate<CustomerInstallmentModel>> ListByCustomer(long customerId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var pagedData = await _context.CustomerInstallments
           .AsNoTracking()
           .Include(x => x.Customer)
           .Where(i => i.CustomerId == customerId)
           .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        var pagedResult = pagedData.Items
           .Select(x => new CustomerInstallmentModel
           {
               Id = x.Id,
               CustomerId = x.CustomerId,
               CustomerName = x.Customer.Name + " " + x.Customer.Surname,
               TotalInstallment = x.TotalInstallment,
               DayNumber = x.DayNumber,
               Interest = x.Interest,
               IsPackage = x.IsPackage,
               ServiceId = x.ServiceId,
               Amount = x.Amount,
               CreatedAt = x.CreatedAt,
               CreatedBy = x.CreatedBy
           });

        return new Paginate<CustomerInstallmentModel>
        {
            Count = pagedData.Count,
            Index = pagedData.Index,
            Items = [.. pagedResult],
            Pages = pagedData.Pages,
            Size = pagedData.Size
        };
    }

    public async Task<CustomerInstallment> Remove(long id, CancellationToken cancellationToken)
    {
        var model = await GetDetail(id, cancellationToken);
        _context.CustomerInstallments.Remove(model);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return new CustomerInstallment();
    }

    public async Task<CustomerInstallment> Update(CustomerInstallment resource, CancellationToken cancellationToken)
    {
        _context.CustomerInstallments.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
