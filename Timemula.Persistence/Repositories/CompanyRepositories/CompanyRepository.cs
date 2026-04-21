using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CompanyRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;

namespace Timemula.Persistence.Repositories.CompanyRepositories;

public class CompanyRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ICompanyRepository
{
    public async Task<IEnumerable<CompanySetupStep>> UpdateSetupStep(long companyId, int step, CancellationToken cancellationToken)
    {
        var currentSteps = await _context.CompanySetupSteps.FirstOrDefaultAsync(i => i.CompanyId == companyId, cancellationToken);
        if (currentSteps is not null)
        {
            currentSteps.UpdateStep(step);
            _context.CompanySetupSteps.Update(currentSteps);
            await _unitOfWork.ComplateAsync(cancellationToken);
            return await _context.CompanySetupSteps
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId)
                .ToListAsync(cancellationToken);
        }

        return [];
    }

    public async Task<IEnumerable<CompanySetupStep>> SetupStepList(long companyId, CancellationToken cancellationToken)
    {
        var stepsCheck = await _context.CompanySetupSteps.AsNoTracking()
            .AnyAsync(i => i.CompanyId == companyId, cancellationToken);
        if (!stepsCheck)
        {
            var steps = new CompanySetupStep
            {
                CompanyId = companyId
            };
            await _context.CompanySetupSteps.AddAsync(steps, cancellationToken);
            await _unitOfWork.ComplateAsync(cancellationToken);
        }
        return await _context.CompanySetupSteps
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }

    public async Task<StatusResource> CheckSetupSteps(long companyId, int step, CancellationToken cancellationToken)
    {
        if(step == (int)SetupStepEnum.Category)
        {
            var categories = await _context.Categories.AsNoTracking()
                .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = categories,
                StatusInt = categories ? 1 : 0 
            };
        }
        else if(step == (int)SetupStepEnum.SubCategory)
        {
            var subCategories = await _context.SubCategories.AsNoTracking()
                .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = subCategories,
                StatusInt = subCategories ? 1 : 0 
            };
        }
        else if (step == (int)SetupStepEnum.Lesson)
        {
            var lessons = await _context.Lessons.AsNoTracking()
               .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = lessons,
                StatusInt = lessons ? 1 : 0
            };
        }
        else if(step == (int)SetupStepEnum.Classroom)
        {
            var classrooms = await _context.PackageClassrooms.AsNoTracking()
                .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = classrooms,
                StatusInt = classrooms ? 1 : 0 
            };
        }
        else if (step == (int)SetupStepEnum.Staff)
        {
            var staffs = await _context.Staffs.AsNoTracking()
                .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = staffs,
                StatusInt = staffs ? 1 : 0 
            };
        }
        else if (step == (int)SetupStepEnum.Educator)
        {
            var lessonEducators = await _context.LessonsEducators.AsNoTracking()
              .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = lessonEducators,
                StatusInt = lessonEducators ? 1 : 0
            };
        }
        else if (step == (int)SetupStepEnum.EducatorDayHours)
        {
               var dayHours = await _context.EducatorDaysHours.AsNoTracking()
              .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = dayHours,
                StatusInt = dayHours ? 1 : 0
            };
        }
        else if (step == (int)SetupStepEnum.Packages)
        {
            var packages = await _context.ArtPackages.AsNoTracking()
          .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = packages,
                StatusInt = packages ? 1 : 0
            };
        }
        else if (step == (int)SetupStepEnum.CashBoxes)
        {
            var cashBoxes = await _context.CashBoxes.AsNoTracking()
          .AnyAsync(i => i.CompanyId == companyId, cancellationToken);

            return new StatusResource
            {
                Status = cashBoxes,
                StatusInt = cashBoxes ? 1 : 0
            };
        }
        else
        {
            return new StatusResource
            {
                Status = false,
                StatusInt = 0
            };
        }
    }
}
