//using AutoMapper;
//using Film_FilmRentalStore_Main.Controllers;
//using Film_FilmRentalStore_Main.DTOs;
//using Film_FilmRentalStore_Main.Repositories.StoreR;
//using Microsoft.AspNetCore.Mvc;
//using Moq;
//using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Film_FilmRentalStore_Main.Controllers;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Repositories.StoreR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Film_FilmRentalStore_Main.Testing
{
    public class StoreControllerTests
    {

        private readonly Mock<IStoreRepository> _repo = new();
        private readonly Mock<IMapper> _mapper = new();

        private StoreController CreateController() =>
            new StoreController(_repo.Object, _mapper.Object);

        // ---------- GET /api/store (GetAllStores) ----------
        [Fact]
        public async Task GetAllStores_ReturnsOk_WhenDataExists()
        {
            var data = new List<StoreDTO>
            {
                new StoreDTO { StoreId = 1, ManagerStaffId = 2, AddressId = 3, LastUpdate = DateTime.UtcNow }
            };
            _repo.Setup(r => r.GetAllStoresAsync()).ReturnsAsync(data);

            var controller = CreateController();
            var result = await controller.GetAllStores();

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsAssignableFrom<IEnumerable<StoreDTO>>(ok.Value);
            Assert.Single(payload);
        }

        [Fact]
        public async Task GetAllStores_Returns500_WhenRepositoryThrows()
        {
            _repo.Setup(r => r.GetAllStoresAsync()).ThrowsAsync(new InvalidOperationException("DB error"));

            var controller = CreateController();
            var result = await controller.GetAllStores();

            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        // ---------- POST /api/store/post (AddStore) ----------
        [Fact]
        public async Task AddStore_ReturnsBadRequest_WhenBodyIsNull()
        {
            var controller = CreateController();
            var result = await controller.AddStore(null);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Store data is null", bad.Value);
        }

        [Fact]
        public async Task AddStore_ReturnsOk_WhenValid()
        {
            var dto = new StoreDTO { ManagerStaffId = 1, AddressId = 1, LastUpdate = DateTime.UtcNow };
            _repo.Setup(r => r.AddStoreAsync(dto)).ReturnsAsync("Store added successfully");

            var controller = CreateController();
            var result = await controller.AddStore(dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Store added successfully", ok.Value);
        }

        // ---------- GET /api/store/city/{city} (GetStoresByCity) ----------
        [Fact]
        public async Task GetStoresByCity_ReturnsOk_WhenDataExists()
        {
            string city = "Hyderabad";
            var data = new List<StoreDTO>
            {
                new StoreDTO { StoreId = 2, ManagerStaffId = 5, AddressId = 20, LastUpdate = DateTime.UtcNow }
            };
            _repo.Setup(r => r.GetStoresByCityAsync(city)).ReturnsAsync(data);

            var controller = CreateController();
            var result = await controller.GetStoresByCity(city);

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsAssignableFrom<IEnumerable<StoreDTO>>(ok.Value);
            Assert.Single(payload);
        }

        [Fact]
        public async Task GetStoresByCity_ThrowsKeyNotFound_WhenEmpty()
        {
            string city = "NoCity";
            _repo.Setup(r => r.GetStoresByCityAsync(city)).ReturnsAsync(new List<StoreDTO>());

            var controller = CreateController();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetStoresByCity(city));
        }

        // ---------- GET /api/store/country/{country} (GetStoresByCountry) ----------
        [Fact]
        public async Task GetStoresByCountry_ReturnsOk_WhenDataExists()
        {
            string country = "India";
            var data = new List<StoreDTO>
            {
                new StoreDTO { StoreId = 3, ManagerStaffId = 6, AddressId = 12, LastUpdate = DateTime.UtcNow }
            };
            _repo.Setup(r => r.GetStoresByCountryAsync(country)).ReturnsAsync(data);

            var controller = CreateController();
            var result = await controller.GetStoresByCountry(country);

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsAssignableFrom<IEnumerable<StoreDTO>>(ok.Value);
            Assert.Single(payload);
        }

        [Fact]
        public async Task GetStoresByCountry_ThrowsKeyNotFound_WhenEmpty()
        {
            string country = "Nowhere";
            _repo.Setup(r => r.GetStoresByCountryAsync(country)).ReturnsAsync(new List<StoreDTO>());

            var controller = CreateController();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetStoresByCountry(country));
        }

        // ---------- GET /api/store/phone/{phone} (GetStoreByPhone) ----------
        [Fact]
        public async Task GetStoreByPhone_ReturnsBadRequest_WhenPhoneInvalid()
        {
            string phone = "12345"; // length != 10
            var controller = CreateController();

            var result = await controller.GetStoreByPhone(phone);

            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Enter 10 digit phone no.", bad.Value);
        }

        [Fact]
        public async Task GetStoreByPhone_ReturnsOk_WhenDataExists()
        {
            string phone = "1234567890";
            var data = new List<StoreDTO>
            {
                new StoreDTO { StoreId = 4, ManagerStaffId = 2, AddressId = 99, LastUpdate = DateTime.UtcNow }
            };
            _repo.Setup(r => r.GetStoreByPhoneAsync(phone)).ReturnsAsync(data);

            var controller = CreateController();
            var result = await controller.GetStoreByPhone(phone);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsAssignableFrom<IEnumerable<StoreDTO>>(ok.Value);
            Assert.Single(payload);
        }

        [Fact]
        public async Task GetStoreByPhone_ThrowsKeyNotFound_WhenEmpty()
        {
            string phone = "1234567890";
            _repo.Setup(r => r.GetStoreByPhoneAsync(phone)).ReturnsAsync(new List<StoreDTO>());

            var controller = CreateController();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetStoreByPhone(phone));
        }

        // ---------- GET /api/store/{storeId}/manager (GetManagerByStore) ----------
        [Fact]
        public async Task GetManagerByStore_ReturnsOk_WhenFound()
        {
            int storeId = 3;
            var manager = new StaffDTO { StaffId = 5, FirstName = "MGR", LastName = "ONE", Email = "mgr@ex.com" };
            _repo.Setup(r => r.GetManagerByStoreAsync(storeId)).ReturnsAsync(manager);

            var controller = CreateController();
            var result = await controller.GetManagerByStore(storeId);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal(5, payload.StaffId);
        }

        [Fact]
        public async Task GetManagerByStore_ThrowsKeyNotFound_WhenNull()
        {
            int storeId = 3;
            _repo.Setup(r => r.GetManagerByStoreAsync(storeId)).ReturnsAsync((StaffDTO)null);

            var controller = CreateController();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetManagerByStore(storeId));
        }

        // ---------- GET /api/store/managers details and store (GetAllStoreManagers) ----------
        [Fact]
        public async Task GetAllStoreManagers_ReturnsOk_WhenDataExists()
        {
            var data = new List<StoreManagerDetailDTO>
            {
                new StoreManagerDetailDTO
                {
                    ManagerFirstName = "PREETHI",
                    ManagerLastName = "PANDHRE",
                    Email = "preethi@ex.com",
                    Phone = "9999999999",
                    Address = "Address 1",
                    City = "Hyderabad"
                }
            };
            _repo.Setup(r => r.GetAllStoreManagersAsync()).ReturnsAsync(data);

            var controller = CreateController();
            var result = await controller.GetAllStoreManagers();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsAssignableFrom<IEnumerable<StoreManagerDetailDTO>>(ok.Value);
            Assert.Single(payload);
        }

        [Fact]
        public async Task GetAllStoreManagers_ThrowsKeyNotFound_WhenEmpty()
        {
            _repo.Setup(r => r.GetAllStoreManagersAsync()).ReturnsAsync(new List<StoreManagerDetailDTO>());

            var controller = CreateController();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetAllStoreManagers());
        }
    }
}
