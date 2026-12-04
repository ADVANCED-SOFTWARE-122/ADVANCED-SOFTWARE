using System.Reflection;

namespace Qaryati.ArchitectureTests;

public class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(Qaryati.Domain.Villages.Village).Assembly;
    private static readonly Assembly Application = typeof(Qaryati.Application.Services.Interfaces.IVillageService).Assembly;
    private static readonly Assembly Infrastructure = typeof(Qaryati.Infrastructure.Persistence.QaryatiDbContext).Assembly;
    private static readonly Assembly Api = typeof(Program).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOnOtherLayers()
    {
        var references = Domain.GetReferencedAssemblies().Select(a => a.Name).ToArray();

        Assert.DoesNotContain("Qaryati.Application", references);
        Assert.DoesNotContain("Qaryati.Infrastructure", references);
        Assert.DoesNotContain("Qaryati", references);
        Assert.DoesNotContain("Qaryati.Api", references);
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrApi()
    {
        var references = Application.GetReferencedAssemblies().Select(a => a.Name).ToArray();

        Assert.DoesNotContain("Qaryati.Infrastructure", references);
        Assert.DoesNotContain("Qaryati", references);
        Assert.DoesNotContain("Qaryati.Api", references);
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnApi()
    {
        var references = Infrastructure.GetReferencedAssemblies().Select(a => a.Name).ToArray();

        Assert.DoesNotContain("Qaryati", references);
        Assert.DoesNotContain("Qaryati.Api", references);
    }

    [Fact]
    public void Api_ShouldDependOnApplicationAndInfrastructure()
    {
        var references = Api.GetReferencedAssemblies().Select(a => a.Name).ToArray();

        Assert.Contains("Qaryati.Application", references);
        Assert.Contains("Qaryati.Infrastructure", references);
    }
}
