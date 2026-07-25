using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Domain.Common;

namespace Photiphy.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Stamps <see cref="IAuditable"/> bookkeeping on save, and turns deletes of
/// <see cref="IArchivable"/> entities into archives so rows are never lost.
/// Centralising this keeps handlers from having to remember it.
/// </summary>
internal sealed class AuditableEntityInterceptor(
    IUserContext userContext,
    TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        Apply(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Apply(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Apply(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        // IUserContext throws for anonymous callers, so read the optional id:
        // background work and seeding save without a user.
        var userId = userContext.UserId;

        foreach (var entry in context.ChangeTracker.Entries<IArchivable>())
        {
            ArchiveInsteadOfDelete(entry, now, userId);
        }

        foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
        {
            StampAudit(entry, now, userId);
        }
    }

    private static void ArchiveInsteadOfDelete(
        EntityEntry<IArchivable> entry,
        DateTime now,
        Guid? userId)
    {
        if (entry.State is EntityState.Deleted)
        {
            entry.State = EntityState.Modified;
            entry.Entity.ArchivedAtUtc = now;
            entry.Entity.ArchivedByUserId = userId;
            return;
        }

        // Archived directly (e.g. via AuditableEntity.Archive) without an actor.
        if (entry.State is EntityState.Modified
            && entry.Entity.ArchivedAtUtc.HasValue
            && entry.Entity.ArchivedByUserId is null)
        {
            entry.Entity.ArchivedByUserId = userId;
        }
    }

    private static void StampAudit(EntityEntry<IAuditable> entry, DateTime now, Guid? userId)
    {
        switch (entry.State)
        {
            case EntityState.Added:
                entry.Entity.CreatedAtUtc = now;
                entry.Entity.CreatedByUserId = userId;
                break;

            case EntityState.Modified:
                entry.Entity.ModifiedAtUtc = now;
                entry.Entity.ModifiedByUserId = userId;
                break;
        }
    }
}
