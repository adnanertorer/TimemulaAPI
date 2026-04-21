using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Domain.Abstracts;

namespace Timemula.Persistence.Interceptors;

public sealed class SaveChangeInterceptor(IHttpContextAccessor accessor) : SaveChangesInterceptor
{
    private long? GetUserId()
    {
        var id = accessor.HttpContext?
            .User?
            .FindFirst(ClaimTypes.UserData)?
            .Value;

        if (long.TryParse(id, out long userId))
            return userId;

        return null;
    }

    private long? GetCompanyId()
    {
        var id = accessor.HttpContext?
            .User?
            .FindFirst("CompanyId")?
            .Value;

        if (long.TryParse(id, out var companyId))
            return companyId;

        return null;
    }

    private void HandleChangeTracker(ChangeTracker changeTracker)
    {
        var userId = GetUserId();
        var companyId = GetCompanyId();

        var deletedEntities = changeTracker
            .Entries()
            .Where(e => e.State == EntityState.Deleted && e.Entity is IAuditEntity);

        foreach (var entry in deletedEntities)
        {
            entry.State = EntityState.Modified;

            var entity = (IAuditEntity)entry.Entity;
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = userId;
        }

        var addedEntities = changeTracker.Entries()
            .Where(i => i.State == EntityState.Added && i.Entity is IAuditEntity);

        foreach (var entry in addedEntities)
        {
            var entity = (IAuditEntity)entry.Entity;
            entity.CompanyId = companyId ?? 0;
            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = userId ?? 0;
            entity.IsDeleted = false;
        }

        var updatedEntities = changeTracker.Entries()
            .Where(i => i.State == EntityState.Modified && i.Entity is IAuditEntity);

        foreach (var entry in updatedEntities)
        {
            var entity = (IAuditEntity)entry.Entity;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = userId ?? 0;
        }
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context != null)
            HandleChangeTracker(eventData.Context.ChangeTracker);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context != null)
            HandleChangeTracker(eventData.Context.ChangeTracker);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void ConvertDateTimesToUtc(DbContext? context)
    {
        if (context is null) return;

        var entries = context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in entries)
        {
            var properties = entry.Properties
                .Where(p => p.Metadata.ClrType == typeof(DateTime) || p.Metadata.ClrType == typeof(DateTime?));

            foreach (var property in properties)
            {
                if (property.CurrentValue is DateTime dateTime)
                {
                    // Unspecified veya Local olanları Utc’a çevir
                    if (dateTime.Kind != DateTimeKind.Utc)
                        property.CurrentValue = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                }
            }
        }
    }
}
