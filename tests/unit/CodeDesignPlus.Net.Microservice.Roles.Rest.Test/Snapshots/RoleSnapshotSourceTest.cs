using CodeDesignPlus.Net.Core.Abstractions.Snapshots;
using CodeDesignPlus.Net.ValueObjects.Common;
using CodeDesignPlus.Net.Microservice.Roles.Rest.Snapshots;
using CodeDesignPlus.Net.Microservice.Roles.Domain;
using CodeDesignPlus.Net.Microservice.Roles.Domain.DomainEvents;
using CodeDesignPlus.Net.Microservice.Roles.Domain.Repositories;
using Xunit;

namespace CodeDesignPlus.Net.Microservice.Roles.Rest.Test.Snapshots;

/// <summary>
/// La foto de los roles que piden las copias al arrancar: con ella Organización arma la plantilla de puesta en marcha y
/// valida la carga (pendings/748).
/// </summary>
public class RoleSnapshotSourceTest
{
    /// <summary>
    /// Las copias piden la foto por esta clave (agregado y evento); si cambia, la petición no la contesta nadie.
    /// </summary>
    [Fact]
    public void SnapshotKey_RoleSnapshotDomainEvent_IsTheOneTheCopiesRequest()
    {
        // Act
        var key = SnapshotKey.Of(typeof(RoleSnapshotDomainEvent));

        // Assert
        Assert.Equal(new SnapshotKey(null, "RoleAggregate", "RoleSnapshotDomainEvent"), key);
    }

    /// <summary>
    /// La foto lleva el nombre que la plantilla pone en su lista desplegable.
    /// </summary>
    [Fact]
    public void TakeSnapshot_ActiveRole_CarriesItsName()
    {
        // Arrange
        var item = New();

        // Act
        var snapshot = item.TakeSnapshot();

        // Assert
        Assert.Equal((item.Id, "Propietario", true, false), (snapshot.AggregateId, snapshot.Name, snapshot.IsActive, snapshot.IsDeleted));
    }

    /// <summary>
    /// Un registro borrado sigue en la foto, marcado: así la copia lo quita aunque no estuviera escuchando al borrarse.
    /// </summary>
    [Fact]
    public void TakeSnapshot_DeletedRole_CarriesIsDeleted()
    {
        // Arrange
        var item = New();
        item.Delete(Guid.NewGuid());

        // Act
        var snapshot = item.TakeSnapshot();

        // Assert
        Assert.True(snapshot.IsDeleted);
    }

    /// <summary>
    /// El catálogo es de la plataforma: la foto viaja sin copropiedad.
    /// </summary>
    [Fact]
    public void TakeSnapshot_AnyRole_TravelsWithoutTenant()
    {
        // Act
        var snapshot = New().TakeSnapshot();

        // Assert
        Assert.Equal(Guid.Empty, snapshot.Tenant);
    }

    /// <summary>
    /// La foto la publica el SDK dirigida a quien la pidió: no puede salir también a todos los consumidores en vivo.
    /// </summary>
    [Fact]
    public void TakeSnapshot_AnyRole_DoesNotAddItToTheAggregateEvents()
    {
        // Arrange
        var item = New();
        item.GetAndClearEvents();

        // Act
        item.TakeSnapshot();

        // Assert
        Assert.Empty(item.GetAndClearEvents());
    }

    /// <summary>
    /// Cada registro de la página sale en la foto, también el borrado.
    /// </summary>
    [Fact]
    public async Task GetPageAsync_PageWithADeletedRole_ReturnsOneSnapshotEach()
    {
        // Arrange
        var deleted = New();
        deleted.Delete(Guid.NewGuid());
        var items = new List<RoleAggregate> { New(), deleted };
        var repository = new Mock<IRoleRepository>();
        repository.Setup(x => x.GetSnapshotPageAsync(2, 100, It.IsAny<CancellationToken>())).ReturnsAsync(items);

        // Act
        var page = await new RoleSnapshotSource(repository.Object).GetPageAsync(Guid.NewGuid(), 2, 100, CancellationToken.None);

        // Assert
        Assert.Equal(items.Select(x => (x.Id, x.IsDeleted)), page.Select(x => (x.AggregateId, x.IsDeleted)));
    }

    private static RoleAggregate New() => RoleAggregate.Create(Guid.NewGuid(), "Propietario", "Dueño de una unidad", Guid.NewGuid());
}
