using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Application.Repositories.CustomerRepositories;
using System.Threading;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;
using Timemula.Domain;

namespace Timemula.Persistence.Repositories.CustomerRepositories;

public class CustomerRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ICustomerRepository
{
    public async Task<List<Customer>> AddFakeDatas(List<Customer> data, CancellationToken cancellationToken)
    {
        await _context.Customers.AddRangeAsync(data, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return data;
    }

    public async Task<Customer> Add(CustomerModel customer, CancellationToken cancellationToken)
    {
        var model = new Customer
        {
            Address = customer.Address,
            BirthDate = customer.BirthDate,
            BirthPlace = customer.BirthPlace,
            BloodGroupId = customer.BloodGroupId,
            CitizenIdentityNumber = customer.CitizenIdentityNumber,
            CreatedAt = customer.CreatedAt,
            CreatedBy = customer.CreatedBy,
            Disease = customer.Disease,
            Email = customer.Email,
            EmailRequest = customer.EmailRequest,
            FacebookAddress = customer.FacebookAddress,
            Gender = customer.Gender,
            Gsm = customer.Gsm,
            InstagramAddress = customer.InstagramAddress,
            IsActive = customer.IsActive,
            IsAdult = customer.IsAdult,
            LinkedinAddress = customer.LinkedinAddress,
            Name = customer.Name,
            ParentEmail = customer.ParentEmail,
            ParentName = customer.ParentName,
            ParentProf = customer.ParentProf,
            ParentSurname = customer.ParentSurname,
            ParentTypeId = customer.ParentTypeId,
            Phone = customer.Phone,
            SearchResourceId = customer.SearchResourceId,
            SmsRequest = customer.SmsRequest,
            Surname = customer.Surname
        };

        await _context.Customers.AddAsync(model, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return model;
    }

    public async Task<Customer> Update(CustomerModel customer, CancellationToken cancellationToken)
    {
        var entity = await GetDetail(customer.Id, cancellationToken);

        entity.Address = customer.Address;
        entity.BirthDate = customer.BirthDate;
        entity.BirthPlace = customer.BirthPlace;
        entity.BloodGroupId = customer.BloodGroupId;
        entity.CitizenIdentityNumber = customer.CitizenIdentityNumber;
        entity.Disease = customer.Disease;
        entity.Email = customer.Email;
        entity.EmailRequest = customer.EmailRequest;
        entity.FacebookAddress = customer.FacebookAddress;
        entity.Gender = customer.Gender;
        entity.Gsm = customer.Gsm;
        entity.InstagramAddress = customer.InstagramAddress;
        entity.IsActive = customer.IsActive;
        entity.IsAdult = customer.IsAdult;
        entity.LinkedinAddress = customer.LinkedinAddress;
        entity.Name = customer.Name;
        entity.ParentEmail = customer.ParentEmail;
        entity.ParentName = customer.ParentName;
        entity.ParentProf = customer.ParentProf;
        entity.ParentSurname = customer.ParentSurname;
        entity.ParentTypeId = customer.ParentTypeId;
        entity.Phone = customer.Phone;
        entity.SearchResourceId = customer.SearchResourceId;
        entity.SmsRequest = customer.SmsRequest;
        entity.Surname = customer.Surname;

        _context.Customers.Update(entity);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return entity;
    }

    public async Task<Customer> Remove(long id, CancellationToken cancellationToken)
    {
        var customer = await GetDetail(id, cancellationToken);
        _context.Customers.Remove(customer);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return customer;
    }

    public async Task<Paginate<Customer>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.Customers
            .Include(i => i.BloodGroup)
            .Include(i => i.ParentType)
            .Include(i => i.SearchResource)
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Customer> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.Customers.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Gender>> GetGenders(CancellationToken cancellationToken)
    {
        return await _context.Genders.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Paginate<Customer>> GetByFilter(PageRequest pageRequest, FilterCustomer resource, CancellationToken cancellationToken)
    {
        var paginated = await List(pageRequest, resource.CompanyId, cancellationToken);

        if(!paginated.Items.Any())
        {
            return paginated;
        }

        var list = paginated.Items.AsQueryable();

        if (!string.IsNullOrEmpty(resource.Address))
        {
            list = list.Where(i => i.Address.Contains(resource.Address));
        }
        if (!string.IsNullOrEmpty(resource.Name))
        {
            list = list.Where(i => i.Name.StartsWith(resource.Name));
        }
        if (!string.IsNullOrEmpty(resource.Surname))
        {
            list = list.Where(i => i.Surname.StartsWith(resource.Surname));
        }
        if(resource.Gender != 0)
        {
            list = list.Where(i => i.Gender == resource.Gender);
        }
        if(resource.IsAdult != 0)
        {
            var status = resource.IsAdult == 1;
            list = list.Where(i => i.IsAdult == status);
        }
        if (!string.IsNullOrEmpty(resource.IdentityNumber))
        {
            list = list.Where(i => i.CitizenIdentityNumber == resource.IdentityNumber);
        }

        var result = list.ToList();

        return new Paginate<Customer>
        {
            Count = paginated.Count,
            Index = paginated.Index,
            Items = result,
            Pages = paginated.Pages,
            Size = paginated.Size
        };
    }

    public async Task<IEnumerable<Customer>> BirthDayInWeek(long companyId, CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var thisWeekStart = today.AddDays(-(int)today.DayOfWeek);
        var thisWeekEnd = thisWeekStart.AddDays(7).AddSeconds(-1);
        
        return await _context.Customers
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .Where(i => i.BirthDate >= thisWeekStart)
            .Where(i => i.BirthDate <= thisWeekEnd)
            .ToListAsync(cancellationToken);
    }
}
