
using Moq;
using Xunit;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Villages;
using VillageNameType = Qaryati.Domain.Enums.VillageNameType;
using Qaryati.Contracts.DTO.Requests.VillageNames;

namespace Qaryati.Application.UnitTests.Services;

public class VillageNameServiceTests
{
    private readonly Mock<IVillageNameRepository> _repository = new();

    private VillageNameService Create()
    {
        return new VillageNameService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_NoNames_ReturnsEmptyList()
    {
        int villageId = 1;

        _repository.Setup(x => x.GetAllAsync(villageId)).ReturnsAsync(new List<VillageName>());

        var result = await Create().GetAllAsync(villageId);

        Assert.NotNull(result);
        Assert.Empty(result);

        _repository.Verify(x => x.GetAllAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_OneName_ReturnsName()
    {
        int villageId = 1;

        var name = new VillageName
        {
            Id = 1,
            VillageId = villageId,
            Name = "Nablus",
            Language = "English",
            Type = (VillageNameType)0,
            SourceId = 2
        };

        _repository.Setup(x => x.GetAllAsync(villageId)).ReturnsAsync(new List<VillageName> { name });

        var result = await Create().GetAllAsync(villageId);

        Assert.Single(result);
        Assert.Equal(name.Id, result[0].Id);
        Assert.Equal(name.VillageId, result[0].VillageId);
        Assert.Equal(name.Name, result[0].Name);
        Assert.Equal(name.Language, result[0].Language);
        Assert.Equal((Qaryati.Contracts.Enums.Villages.VillageNameType)name.Type, result[0].Type);
        Assert.Equal(name.SourceId, result[0].SourceId);

        _repository.Verify(x => x.GetAllAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_MultipleNames_ReturnsAllNames()
    {
        int villageId = 1;

        var names = new List<VillageName>
    {
        new VillageName
        {
            Id = 1,
            VillageId = villageId,
            Name = "Nablus",
            Language = "English",
            Type = (VillageNameType)0,
            SourceId = 2
        },
        new VillageName
        {
            Id = 2,
            VillageId = villageId,
            Name = "نابلس",
            Language = "Arabic",
            Type = (VillageNameType)1,
            SourceId = null
        },
        new VillageName
        {
            Id = 3,
            VillageId = villageId,
            Name = "Neapolis",
            Language = "Latin",
            Type = (VillageNameType)2,
            SourceId = 3
        }
    };

        _repository.Setup(x => x.GetAllAsync(villageId)).ReturnsAsync(names);

        var result = await Create().GetAllAsync(villageId);

        Assert.Equal(3, result.Count);

        Assert.Equal(names[0].Id, result[0].Id);
        Assert.Equal(names[0].Name, result[0].Name);
        Assert.Equal(names[0].Language, result[0].Language);
        Assert.Equal((Qaryati.Contracts.Enums.Villages.VillageNameType)names[0].Type, result[0].Type);
        Assert.Equal(names[0].SourceId, result[0].SourceId);

        Assert.Equal(names[1].Id, result[1].Id);
        Assert.Equal(names[1].Name, result[1].Name);
        Assert.Equal(names[1].Language, result[1].Language);
        Assert.Equal((Qaryati.Contracts.Enums.Villages.VillageNameType)names[1].Type, result[1].Type);
        Assert.Null(result[1].SourceId);

        Assert.Equal(names[2].Id, result[2].Id);
        Assert.Equal(names[2].Name, result[2].Name);
        Assert.Equal(names[2].Language, result[2].Language);
        Assert.Equal((Qaryati.Contracts.Enums.Villages.VillageNameType)names[2].Type, result[2].Type);
        Assert.Equal(names[2].SourceId, result[2].SourceId);

        _repository.Verify(x => x.GetAllAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task GetByIdAsync_NameExists_ReturnsName()
    {
        int id = 1;

        var name = new VillageName
        {
            Id = id,
            VillageId = 10,
            Name = "Nablus",
            Language = "English",
            Type = (VillageNameType)1,
            SourceId = 2
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(name);

        var result = await Create().GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(name.Id, result.Id);
        Assert.Equal(name.VillageId, result.VillageId);
        Assert.Equal(name.Name, result.Name);
        Assert.Equal(name.Language, result.Language);
        Assert.Equal((Qaryati.Contracts.Enums.Villages.VillageNameType)name.Type, result.Type);
        Assert.Equal(name.SourceId, result.SourceId);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_NameNotFound_ReturnsNull()
    {
        int id = 999;

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((VillageName?)null);

        var result = await Create().GetByIdAsync(id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedName()
    {
        int villageId = 10;

        var request = new CreateVillageNameRequest
        {
            Name = "Nablus",
            Language = "English",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 2
        };

        VillageName? addedEntity = null;

        _repository.Setup(x => x.AddAsync(It.IsAny<VillageName>())).Callback<VillageName>(x => addedEntity = x).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().CreateAsync(villageId, request);

        Assert.NotNull(addedEntity);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Language, result.Language);
        Assert.Equal(request.Type, result.Type);
        Assert.Equal(request.SourceId, result.SourceId);
        Assert.Equal(addedEntity.Id, result.Id);

        _repository.Verify(x => x.AddAsync(It.IsAny<VillageName>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CallsAddAndSaveChanges()
    {
        int villageId = 10;

        var request = new CreateVillageNameRequest
        {
            Name = "Nablus",
            Language = "English",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 2
        };

        var callOrder = new List<string>();

        _repository.Setup(x => x.AddAsync(It.IsAny<VillageName>())).Callback<VillageName>(x => callOrder.Add("Add")).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Callback(() => callOrder.Add("Save")).Returns(Task.CompletedTask);

        await Create().CreateAsync(villageId, request);

        Assert.Equal(new[] { "Add", "Save" }, callOrder);

        _repository.Verify(x => x.AddAsync(It.Is<VillageName>(n => n.VillageId == villageId && n.Name == request.Name && n.Language == request.Language && (int)n.Type == (int)request.Type && n.SourceId == request.SourceId)), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_NullSourceId_CreatesNameSuccessfully()
    {
        int villageId = 10;

        var request = new CreateVillageNameRequest
        {
            Name = "نابلس",
            Language = "Arabic",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)0,
            SourceId = null
        };

        VillageName? addedEntity = null;

        _repository.Setup(x => x.AddAsync(It.IsAny<VillageName>())).Callback<VillageName>(x => addedEntity = x).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().CreateAsync(villageId, request);

        Assert.NotNull(addedEntity);
        Assert.Null(addedEntity.SourceId);
        Assert.Null(result.SourceId);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Language, result.Language);
        Assert.Equal(request.Type, result.Type);

        _repository.Verify(x => x.AddAsync(It.IsAny<VillageName>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_RepositoryThrows_PropagatesException()
    {
        int villageId = 10;

        var request = new CreateVillageNameRequest
        {
            Name = "Nablus",
            Language = "English",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 2
        };

        _repository.Setup(x => x.AddAsync(It.IsAny<VillageName>())).ThrowsAsync(new InvalidOperationException("Database error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().CreateAsync(villageId, request));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.AddAsync(It.IsAny<VillageName>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task UpdateAsync_NameExists_UpdatesSuccessfully()
    {
        int id = 1;

        var entity = new VillageName
        {
            Id = id,
            VillageId = 10,
            Name = "Old Name",
            Language = "English",
            Type = (VillageNameType)0,
            SourceId = 2
        };

        var request = new UpdateVillageNameRequest
        {
            Name = "New Name",
            Language = "Arabic",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 3
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(entity);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Language, result.Language);
        Assert.Equal(request.Type, result.Type);
        Assert.Equal(request.SourceId, result.SourceId);
        Assert.Equal(request.Name, entity.Name);
        Assert.Equal(request.Language, entity.Language);
        Assert.Equal((int)request.Type, (int)entity.Type);
        Assert.Equal(request.SourceId, entity.SourceId);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_NameNotFound_ReturnsNull()
    {
        int id = 999;

        var request = new UpdateVillageNameRequest
        {
            Name = "New Name",
            Language = "English",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 2
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((VillageName?)null);

        var result = await Create().UpdateAsync(id, request);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_NullSourceId_UpdatesSuccessfully()
    {
        int id = 1;

        var entity = new VillageName
        {
            Id = id,
            VillageId = 10,
            Name = "Old Name",
            Language = "English",
            Type = (VillageNameType)0,
            SourceId = 5
        };

        var request = new UpdateVillageNameRequest
        {
            Name = "Updated Name",
            Language = "English",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = null
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(entity);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Null(result.SourceId);
        Assert.Null(entity.SourceId);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Language, result.Language);
        Assert.Equal(request.Type, result.Type);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SaveChangesThrows_PropagatesException()
    {
        int id = 1;

        var entity = new VillageName
        {
            Id = id,
            VillageId = 10,
            Name = "Old Name",
            Language = "English",
            Type = (VillageNameType)0,
            SourceId = 2
        };

        var request = new UpdateVillageNameRequest
        {
            Name = "New Name",
            Language = "Arabic",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 3
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(entity);
        _repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException("Database error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().UpdateAsync(id, request));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_PreservesIdAndVillageId()
    {
        int id = 1;
        int villageId = 10;

        var entity = new VillageName
        {
            Id = id,
            VillageId = villageId,
            Name = "Old Name",
            Language = "English",
            Type = (VillageNameType)0,
            SourceId = 2
        };

        var request = new UpdateVillageNameRequest
        {
            Name = "New Name",
            Language = "Arabic",
            Type = (Qaryati.Contracts.Enums.Villages.VillageNameType)1,
            SourceId = 3
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(entity);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal(id, entity.Id);
        Assert.Equal(villageId, entity.VillageId);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_NameExists_ReturnsTrue()
    {
        int id = 1;

        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().DeleteAsync(id);

        Assert.True(result);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_NameNotFound_ReturnsFalse()
    {
        int id = 999;

        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(false);

        var result = await Create().DeleteAsync(id);

        Assert.False(result);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_DeleteThrows_PropagatesException()
    {
        int id = 1;

        _repository.Setup(x => x.DeleteAsync(id)).ThrowsAsync(new InvalidOperationException("Database error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().DeleteAsync(id));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_SaveChangesThrows_PropagatesException()
    {
        int id = 1;

        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException("Save failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().DeleteAsync(id));

        Assert.Equal("Save failed", exception.Message);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


}
