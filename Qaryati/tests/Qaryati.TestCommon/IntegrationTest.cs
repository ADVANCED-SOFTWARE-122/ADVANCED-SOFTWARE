using Qaryati.Contracts.DTO.Responses.Villages;
using Xunit;

namespace Qaryati.TestCommon;

// truncates the village tables before every test, ids restart from 1
public abstract class IntegrationTest(QaryatiApiFactory factory) : IAsyncLifetime
{
    protected readonly QaryatiApiFactory Factory = factory;

    public Task InitializeAsync() => Factory.ResetDataAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
