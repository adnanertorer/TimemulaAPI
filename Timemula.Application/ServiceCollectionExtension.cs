using Microsoft.Extensions.DependencyInjection;
using Timemula.Application.BussinesConcrete;
using Timemula.Application.Security;
using Timemula.Domain.Abstracts;

namespace Timemula.Application;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IClassroomCapacityService, ClassroomCapacityService>();
        services.AddScoped<IDateSlotService, DateSlotService>();
        services.AddScoped<IEducatorAvailabilityService, EducatorAvailabilityService>();
        services.AddScoped<IFilterResponseFactory, FilterResponseFactory>();
        services.AddScoped<ILessonConflictService, LessonConflictService>();
        return services;
    }
}
