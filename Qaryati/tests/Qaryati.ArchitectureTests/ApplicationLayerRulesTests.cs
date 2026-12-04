using System.Reflection;

namespace Qaryati.ArchitectureTests;

public class ApplicationLayerRulesTests
{
    private static readonly Assembly Application = typeof(Qaryati.Application.Services.Interfaces.IVillageService).Assembly;

    [Fact]
    public void Application_ShouldNotReferenceAspNetCore()
    {
        var references = Application.GetReferencedAssemblies().Select(a => a.Name).ToArray();

        // Http.Features is allowed for IFormFile abstractions; web framework references are not.
        var disallowed = references
            .Where(r => r?.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal) == true)
            .Where(r => !string.Equals(r, "Microsoft.AspNetCore.Http.Features", StringComparison.Ordinal))
            .ToArray();

        Assert.Empty(disallowed);
    }

    [Fact]
    public void Application_ShouldNotReferenceEntityFrameworkCore()
    {
        var references = Application.GetReferencedAssemblies().Select(a => a.Name).ToArray();

        Assert.DoesNotContain("Microsoft.EntityFrameworkCore", references);
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore.Relational", references);
    }
}
