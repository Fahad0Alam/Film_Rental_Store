




using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Film_FilmRentalStore_Main.Controllers;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.InventoryR;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

public class InventoryController_ImportantTests
{
    // IMPORTANT: Mock<> not interface
    private readonly Mock<IInventoryRepository> _repo = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IValidator<InvDTO>> _validator = new();

    private InventoryController CreateController() =>
        new InventoryController(_repo.Object, _mapper.Object, _validator.Object);

    [Fact]
    public async Task GetAllFilmsInventory_ReturnsOk_WhenDataExists()
    {
        var data = new List<InventoryOneDTO>
        {
            new InventoryOneDTO { FilmTitle = "ACADEMY DINOSAUR", Copies = 7 }
        };

        // Setup on the mock object
        _repo.Setup(r => r.GetAllFilmsInventoryAsync())
             .ReturnsAsync(data);

        var controller = CreateController();
        var result = await controller.GetAllFilmsInventory();

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsAssignableFrom<IEnumerable<InventoryOneDTO>>(ok.Value);
        Assert.Single(payload);
    }

    [Fact]
    public async Task GetAllFilmsInventory_ThrowsKeyNotFound_WhenEmpty()
    {
        _repo.Setup(r => r.GetAllFilmsInventoryAsync())
             .ReturnsAsync(new List<InventoryOneDTO>());

        var controller = CreateController();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetAllFilmsInventory());
    }

    [Fact]
    public async Task GetFilmsInventoryByStoreId_ReturnsOk_WhenDataExists()
    {
        int storeId = 1;
        var data = new List<InventoryOneDTO>
        {
            new InventoryOneDTO { FilmTitle = "ACE GOLDFINGER", Copies = 2 }
        };

        _repo.Setup(r => r.GetFilmsInventoryByStoreIdAsync(storeId))
             .ReturnsAsync(data);

        var controller = CreateController();
        var result = await controller.GetFilmsInventoryByStoreId(storeId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsAssignableFrom<IEnumerable<InventoryOneDTO>>(ok.Value);
        Assert.Single(payload);
    }

    [Fact]
    public async Task GetFilmsInventoryByStoreId_ThrowsKeyNotFound_WhenEmpty()
    {
        int storeId = 99;

        _repo.Setup(r => r.GetFilmsInventoryByStoreIdAsync(storeId))
             .ReturnsAsync(new List<InventoryOneDTO>());

        var controller = CreateController();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetFilmsInventoryByStoreId(storeId));
    }

    [Fact]
    public async Task GetFilmInventoryInAllStores_ReturnsOk_WhenDataExists()
    {
        int filmId = 10;
        var data = new List<InventoryDTO>
        {
            new InventoryDTO { StoreAddress = "Hyderabad", Copies = 4 },
            new InventoryDTO { StoreAddress = "Bengaluru", Copies = 3 }
        };

        _repo.Setup(r => r.GetFilmInventoryInAllStoresAsync(filmId))
             .ReturnsAsync(data);

        var controller = CreateController();
        var result = await controller.GetFilmInventoryInAllStores(filmId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsAssignableFrom<IEnumerable<InventoryDTO>>(ok.Value);
        Assert.Equal(2, payload.Count());
    }

    [Fact]
    public async Task GetFilmInventoryInAllStores_ThrowsKeyNotFound_WhenEmpty()
    {
        int filmId = 10;

        _repo.Setup(r => r.GetFilmInventoryInAllStoresAsync(filmId))
             .ReturnsAsync(new List<InventoryDTO>());

        var controller = CreateController();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetFilmInventoryInAllStores(filmId));
    }

    [Fact]
    public async Task GetFilmInventoryInStore_ReturnsOk_WhenDataExists()
    {
        int filmId = 10, storeId = 2;
        var list = new List<InventoryDTO>
        {
            new InventoryDTO { StoreAddress = "Hyderabad", Copies = 1 },
            new InventoryDTO { StoreAddress = "Hyderabad", Copies = 1 }
        };

        _repo.Setup(r => r.GetFilmInventoryInStoreAsync(filmId, storeId))
             .ReturnsAsync(list);

        var controller = CreateController();
        var result = await controller.GetFilmInventoryInStore(filmId, storeId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsAssignableFrom<IEnumerable<InventoryDTO>>(ok.Value);
        Assert.Equal(2, payload.Count());
    }

    //[Fact]
    //public async Task GetFilmInventoryInStore_ThrowsKeyNotFound_WhenEmpty()
    //{
    //    int filmId = 999, storeId = 999;

    //    _repo.Setup(r => r.GetFilmInventoryInStoreAsync(filmId, storeId))
    //         .ReturnsAsync(new List<InventoryDTO>());

    //    var controller = CreateController();
    //    await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetFilmInventoryInStore(filmId, storeId));
    //}
}

// Minimal DTOs to compile tests (remove if you reference real DTOs from your main project)
public class InventoryOneDTO
{
    public string FilmTitle { get; set; } = string.Empty;
    public int Copies { get; set; }
}
public class InventoryDTO
{
    public string StoreAddress { get; set; } = string.Empty;
    public int Copies { get; set; }
}
