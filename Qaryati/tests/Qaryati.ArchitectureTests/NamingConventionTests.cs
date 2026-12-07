using System.Reflection;

namespace Qaryati.ArchitectureTests;

public class NamingConventionTests
{
    private static readonly Assembly Application = typeof(Qaryati.Application.Services.Interfaces.IVillageService).Assembly;
    private static readonly Assembly Api = typeof(Program).Assembly;

    [Fact]
    public void Controllers_ShouldEndWithController()
    {
        var controllers = Api.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsNested
                && !t.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false)
                && t.Namespace?.Contains(".Controllers") == true);

        Assert.All(controllers, c => Assert.EndsWith("Controller", c.Name));
    }

    [Fact]
    public void ServiceInterfaces_ShouldStartWithI()
    {
        var interfaces = Application.GetTypes()
            .Where(t => t.IsInterface && t.Namespace?.Contains(".Services.Interfaces") == true);

        Assert.All(interfaces, i => Assert.StartsWith("I", i.Name));
    }

    [Fact]
    public void ServiceImplementations_ShouldEndWithService()
    {
        var services = Application.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsNested
                && !t.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false)
                && t.Namespace?.Contains(".Services.Classes") == true);

        Assert.All(services, s => Assert.EndsWith("Service", s.Name));
    }
}
