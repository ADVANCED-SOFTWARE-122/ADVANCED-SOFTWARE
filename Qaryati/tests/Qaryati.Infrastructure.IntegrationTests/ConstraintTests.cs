using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Persistence;
using Xunit;

namespace Qaryati.Infrastructure.IntegrationTests;

public class ConstraintTests
{
    [Fact]
    public async Task VillageSlug_UniqueIndex_RejectsDuplicates()
    {
        var slug = $"constraint-slug-{Guid.NewGuid():N}"[..30];

        await using (var context = await TestDb.CreateContextAsync())
        {
            context.Villages.Add(new Village
            {
                Name = "First", Slug = slug, Governorate = "Irbid",
                CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }

        await using (var context = await TestDb.CreateContextAsync())
        {
            context.Villages.Add(new Village
            {
                Name = "Second", Slug = slug, Governorate = "Irbid",
                CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow
            });

            await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        }
    }

    [Fact]
    public async Task Identity_Email_UniqueIndex_RejectsDuplicates()
    {
        var email = $"dup-{Guid.NewGuid():N}@qaryati.test";

        await using (var context = await TestDb.CreateContextAsync())
        {
            context.Users.Add(new ApplicationUser
            {
                Id = Guid.NewGuid(), UserName = email, NormalizedUserName = email.ToUpperInvariant(),
                Email = email, NormalizedEmail = email.ToUpperInvariant(), EmailConfirmed = true
            });
            await context.SaveChangesAsync();
        }

        await using (var context = await TestDb.CreateContextAsync())
        {
            context.Users.Add(new ApplicationUser
            {
                Id = Guid.NewGuid(), UserName = email, NormalizedUserName = email.ToUpperInvariant(),
                Email = email, NormalizedEmail = email.ToUpperInvariant(), EmailConfirmed = true
            });

            await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        }
    }

    [Fact]
    public async Task VillageName_ForeignKey_RejectsUnknownVillage()
    {
        await using var context = await TestDb.CreateContextAsync();

        context.VillageNames.Add(new VillageName
        {
            VillageId = 987654321, Name = "Orphan", Language = "ar",
            Type = Domain.Enums.VillageNameType.Historical
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
