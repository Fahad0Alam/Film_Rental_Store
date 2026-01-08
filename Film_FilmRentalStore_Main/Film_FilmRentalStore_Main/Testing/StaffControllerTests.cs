
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

using Film_FilmRentalStore_Main.Controllers;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Repositories.StaffR;

namespace Film_FilmRentalStore_Main.Tests.Controllers
{
    public class StaffsControllerTests
    {
        private readonly Mock<IConfiguration> _config = new();
        private readonly Mock<IValidator<StaffDTO>> _validator = new();
        private readonly Mock<IStaffRepository> _repo = new();

        private StaffsController CreateSut()
            => new StaffsController(_config.Object, _validator.Object, _repo.Object);

        // ---------------------------------------------------------------------
        // POST: AddStaff
        // ---------------------------------------------------------------------

        [Fact]
        public async Task AddStaff_ReturnsBadRequest_WhenValidationFails()
        {

            var dto = new StaffDTO();
            var failures = new List<ValidationFailure>
            {
                new ValidationFailure(nameof(StaffDTO.FirstName), "First name is required.")
            };

            _validator
                .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult(failures));

            var sut = CreateSut();
            var result = await sut.AddStaff(dto);
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsAssignableFrom<IList<ValidationFailure>>(bad.Value);
            Assert.Single(errors);
            Assert.Equal("First name is required.", errors.First().ErrorMessage);
        }

        [Fact]
        public async Task AddStaff_ReturnsOk_WithMessage_WhenValidationPasses()
        {
            // Arrange
            var dto = new StaffDTO { FirstName = "John", LastName = "Doe", Email = "john@doe.com" };

            _validator
                .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult()); // valid

            _repo
                .Setup(r => r.AddStaffAsync(dto))
                .ReturnsAsync("Staff created successfully.");

            var sut = CreateSut();
            var result = await sut.AddStaff(dto);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Staff created successfully.", ok.Value);
        }

        // ---------------------------------------------------------------------
        // GET: GetAllStaff
        // ---------------------------------------------------------------------

        [Fact]
        public async Task GetAllStaff_ReturnsOk_WhenAny()
        {
            var list = new List<StaffDTO> { new StaffDTO { FirstName = "A" } };
            _repo.Setup(r => r.GetAllStaffAsync()).ReturnsAsync(list);

            var sut = CreateSut();

            var result = await sut.GetAllStaff();

            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsAssignableFrom<IEnumerable<StaffDTO>>(ok.Value);
            Assert.Single(data);
        }

        [Fact]
        public async Task GetAllStaff_ThrowsKeyNotFound_WhenEmpty()
        {
            _repo.Setup(r => r.GetAllStaffAsync()).ReturnsAsync(new List<StaffDTO>());

            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetAllStaff());
        }

        [Fact]
        public async Task GetAllStaff_ThrowsKeyNotFound_WhenNull()
        {
            _repo.Setup(r => r.GetAllStaffAsync()).ReturnsAsync((IEnumerable<StaffDTO>?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetAllStaff());
        }

        // ---------------------------------------------------------------------
        // GET: GetByLastName
        // ---------------------------------------------------------------------

        [Fact]
        public async Task GetByLastName_ReturnsOk_WhenFound()
        {
            var ln = "Smith";
            var list = new List<StaffDTO> { new StaffDTO { LastName = ln } };
            _repo.Setup(r => r.GetByLastNameAsync(ln)).ReturnsAsync(list);
            var sut = CreateSut();
            var result = await sut.GetByLastName(ln);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsAssignableFrom<IEnumerable<StaffDTO>>(ok.Value);
            Assert.Single(data);
        }

        [Fact]
        public async Task GetByLastName_ThrowsKeyNotFound_WhenEmpty()
        {
            var ln = "Unknown";
            _repo.Setup(r => r.GetByLastNameAsync(ln)).ReturnsAsync(new List<StaffDTO>());

            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByLastName(ln));
        }

        [Fact]
        public async Task GetByLastName_ThrowsKeyNotFound_WhenNull()
        {
            var ln = "Unknown";
            _repo.Setup(r => r.GetByLastNameAsync(ln)).ReturnsAsync((IEnumerable<StaffDTO>?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByLastName(ln));
        }

        // ---------------------------------------------------------------------
        // GET: GetByFirstName
        // ---------------------------------------------------------------------

        [Fact]
        public async Task GetByFirstName_ReturnsOk_WhenFound()
        {
            var fn = "John";
            var list = new List<StaffDTO> { new StaffDTO { FirstName = fn } };
            _repo.Setup(r => r.GetByFirstNameAsync(fn)).ReturnsAsync(list);
            var sut = CreateSut();
            var result = await sut.GetByFirstName(fn);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsAssignableFrom<IEnumerable<StaffDTO>>(ok.Value);
            Assert.Single(data);
        }

        [Fact]
        public async Task GetByFirstName_ThrowsKeyNotFound_WhenEmpty()
        {
            var fn = "Nobody";
            _repo.Setup(r => r.GetByFirstNameAsync(fn)).ReturnsAsync(new List<StaffDTO>());
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByFirstName(fn));
        }

        [Fact]
        public async Task GetByFirstName_ThrowsKeyNotFound_WhenNull()
        {
            var fn = "Nobody";
            _repo.Setup(r => r.GetByFirstNameAsync(fn)).ReturnsAsync((IEnumerable<StaffDTO>?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByFirstName(fn));
        }

        // ---------------------------------------------------------------------
        // GET: GetByEmail
        // ---------------------------------------------------------------------

        [Theory]
        [InlineData("")]
        [InlineData("invalid")]
        [InlineData("no-at-symbol")]
        public async Task GetByEmail_ThrowsFluentValidationException_WhenEmailInvalid(string email)
        {
            var sut = CreateSut();
            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => sut.GetByEmail(email));
        }

        [Fact]
        public async Task GetByEmail_ReturnsOk_WhenFound()
        {
            var email = "user@example.com";
            var staff = new StaffDTO { Email = email };
            _repo.Setup(r => r.GetByEmailAsync(email)).ReturnsAsync(staff);
            var sut = CreateSut();
            var result = await sut.GetByEmail(email);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal(email, data.Email);
        }

        [Fact]
        public async Task GetByEmail_ReturnsOk_WhenRepositoryReturnsNull()
        {
            var email = "user@example.com";
            _repo.Setup(r => r.GetByEmailAsync(email)).ReturnsAsync((StaffDTO?)null);
            var sut = CreateSut();
            var result = await sut.GetByEmail(email);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Null(ok.Value);
        }

        // ---------------------------------------------------------------------
        // PUT: AssignAddress
        // ---------------------------------------------------------------------

        [Fact]
        public async Task AssignAddress_ReturnsOk_WhenTrue()
        {
            var id = 1; var addressId = 10;
            _repo.Setup(r => r.AssignAddressAsync(id, addressId)).ReturnsAsync(true);
            var sut = CreateSut();
            var result = await sut.AssignAddress(id, addressId);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public async Task AssignAddress_ThrowsKeyNotFound_WhenFalse()
        {
            var id = 1; var addressId = 99;
            _repo.Setup(r => r.AssignAddressAsync(id, addressId)).ReturnsAsync(false);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.AssignAddress(id, addressId));
        }

        // ---------------------------------------------------------------------
        // GET: GetByCity
        // ---------------------------------------------------------------------

        [Fact]
        public async Task GetByCity_ReturnsOk_WhenFound()
        {
            var city = "Hyderabad";
            var list = new List<StaffDTO> { new StaffDTO { FirstName = "A" } };
            _repo.Setup(r => r.GetByCityAsync(city)).ReturnsAsync(list);
            var sut = CreateSut();
            var result = await sut.GetByCity(city);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsAssignableFrom<IEnumerable<StaffDTO>>(ok.Value);
            Assert.Single(data);
        }

        [Fact]
        public async Task GetByCity_ThrowsKeyNotFound_WhenEmpty()
        {
            var city = "Nowhere";
            _repo.Setup(r => r.GetByCityAsync(city)).ReturnsAsync(new List<StaffDTO>());
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByCity(city));
        }

        [Fact]
        public async Task GetByCity_ThrowsKeyNotFound_WhenNull()
        {
            var city = "Nowhere";
            _repo.Setup(r => r.GetByCityAsync(city)).ReturnsAsync((IEnumerable<StaffDTO>?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByCity(city));
        }

        // ---------------------------------------------------------------------
        // GET: GetByCountry
        // ---------------------------------------------------------------------

        [Fact]
        public async Task GetByCountry_ReturnsOk_WhenFound()
        {
            var country = "India";
            var list = new List<StaffDTO> { new StaffDTO { LastName = "B" } };
            _repo.Setup(r => r.GetByCountryAsync(country)).ReturnsAsync(list);
            var sut = CreateSut();
            var result = await sut.GetByCountry(country);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsAssignableFrom<IEnumerable<StaffDTO>>(ok.Value);
            Assert.Single(data);
        }

        [Fact]
        public async Task GetByCountry_ThrowsKeyNotFound_WhenEmpty()
        {
            var country = "Narnia";
            _repo.Setup(r => r.GetByCountryAsync(country)).ReturnsAsync(new List<StaffDTO>());
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByCountry(country));
        }

        [Fact]
        public async Task GetByCountry_ThrowsKeyNotFound_WhenNull()
        {
            var country = "Narnia";
            _repo.Setup(r => r.GetByCountryAsync(country)).ReturnsAsync((IEnumerable<StaffDTO>?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByCountry(country));
        }

        // ---------------------------------------------------------------------
        // GET: GetByPhone
        // ---------------------------------------------------------------------

        [Fact]
        public async Task GetByPhone_ReturnsOk_WhenFound()
        {
            var phone = "1234567890";
            var staff = new StaffDTO { FirstName = "P", LastName = "Q" };
            _repo.Setup(r => r.GetByPhoneAsync(phone)).ReturnsAsync(staff);
            var sut = CreateSut();
            var result = await sut.GetByPhone(phone);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal("P", data.FirstName);
            Assert.Equal("Q", data.LastName);
        }

        [Fact]
        public async Task GetByPhone_ThrowsKeyNotFound_WhenNull()
        {
            var phone = "not-exist";
            _repo.Setup(r => r.GetByPhoneAsync(phone)).ReturnsAsync((StaffDTO?)null);

            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetByPhone(phone));
        }

        // ---------------------------------------------------------------------
        // PUT: UpdateFirstName / LastName / Email / Store / Phone
        // ---------------------------------------------------------------------

        [Fact]
        public async Task UpdateFirstName_ReturnsOk_WhenUpdated()
        {
            var id = 1; var fn = "Jane";
            var updated = new StaffDTO { FirstName = fn };
            _repo.Setup(r => r.UpdateFirstNameAsync(id, fn)).ReturnsAsync(updated);
            var sut = CreateSut();
            var result = await sut.UpdateFirstName(id, fn);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal(fn, data.FirstName);
        }

        [Fact]
        public async Task UpdateFirstName_ThrowsKeyNotFound_WhenNull()
        {
            var id = 999; var fn = "X";
            _repo.Setup(r => r.UpdateFirstNameAsync(id, fn)).ReturnsAsync((StaffDTO?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.UpdateFirstName(id, fn));
        }

        [Fact]
        public async Task UpdateLastName_ReturnsOk_WhenUpdated()
        {
            var id = 1; var ln = "Smith";
            var updated = new StaffDTO { LastName = ln };
            _repo.Setup(r => r.UpdateLastNameAsync(id, ln)).ReturnsAsync(updated);

            var sut = CreateSut();
            var result = await sut.UpdateLastName(id, ln);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal(ln, data.LastName);
        }

        [Fact]
        public async Task UpdateLastName_ThrowsKeyNotFound_WhenNull()
        {
            var id = 999; var ln = "Y";
            _repo.Setup(r => r.UpdateLastNameAsync(id, ln)).ReturnsAsync((StaffDTO?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.UpdateLastName(id, ln));
        }

        [Fact]
        public async Task UpdateEmail_ReturnsOk_WhenUpdated()
        {
            var id = 1; var email = "user@domain.com";
            var updated = new StaffDTO { Email = email };
            _repo.Setup(r => r.UpdateEmailAsync(id, email)).ReturnsAsync(updated);
            var sut = CreateSut();
            var result = await sut.UpdateEmail(id, email);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal(email, data.Email);
        }

        [Fact]
        public async Task UpdateEmail_ThrowsKeyNotFound_WhenNull()
        {
            var id = 999; var email = "no@exist.com";
            _repo.Setup(r => r.UpdateEmailAsync(id, email)).ReturnsAsync((StaffDTO?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.UpdateEmail(id, email));
        }

        [Fact]
        public async Task UpdateStore_ReturnsOk_WhenUpdated()
        {
            var id = 1; var storeId = 77;
            var updated = new StaffDTO { StoreId = storeId };
            _repo.Setup(r => r.UpdateStoreAsync(id, storeId)).ReturnsAsync(updated);
            var sut = CreateSut();
            var result = await sut.UpdateStore(id, storeId);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal(storeId, data.StoreId);
        }

        [Fact]
        public async Task UpdateStore_ThrowsKeyNotFound_WhenNull()
        {
            var id = 999; var storeId = 77;
            _repo.Setup(r => r.UpdateStoreAsync(id, storeId)).ReturnsAsync((StaffDTO?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.UpdateStore(id, storeId));
        }

        [Fact]
        public async Task UpdatePhone_ReturnsOk_WhenUpdated()
        {
            var id = 1; var phone = "9876543210";
            var updated = new StaffDTO { FirstName = "Z", LastName = "W" }; // no Phone property in DTO
            _repo.Setup(r => r.UpdatePhoneAsync(id, phone)).ReturnsAsync(updated);
            var sut = CreateSut();
            var result = await sut.UpdatePhone(id, phone);
            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<StaffDTO>(ok.Value);
            Assert.Equal("Z", data.FirstName);
            Assert.Equal("W", data.LastName);
        }

        [Fact]
        public async Task UpdatePhone_ThrowsKeyNotFound_WhenNull()
        {
            var id = 999; var phone = "0000";
            _repo.Setup(r => r.UpdatePhoneAsync(id, phone)).ReturnsAsync((StaffDTO?)null);
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.UpdatePhone(id, phone));
        }
    }
}
