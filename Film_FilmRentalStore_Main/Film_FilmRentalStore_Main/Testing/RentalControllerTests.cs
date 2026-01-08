

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentValidation;
using FluentValidation.Results;

// App namespaces from your upload:
using FilmRentalStoreProject.Controllers;
using Film_FilmRentalStore_Main.Repositories.RentalR;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.DTO;

// NOTE: This test file targets behaviors defined in your uploaded RentalController
// (throws KeyNotFoundException for certain "not found" branches; uses _context.Customers/_context.Staff).
// Reference: Rental Controller upload.  // [1](https://capgemini-my.sharepoint.com/personal/ankit_j_singh_capgemini_com2/Documents/Microsoft%20Copilot%20Chat%20Files/Rental%20Controller.txt)

namespace Film_FilmRentalStore_Main.Testing
{
    public class RentalControllerTests
    {
        private readonly Mock<IRentalRepository> _repoMock = new();
        private readonly Mock<IValidator<RentalDTO>> _validatorMock = new();

        private FilmRentalStoreDatabaseContext CreateInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<FilmRentalStoreDatabaseContext>()
                //.UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var ctx = new FilmRentalStoreDatabaseContext(options);

            // Seed minimal data shape if model differs, adjust entity names accordingly.
            return ctx;
        }

        private RentalController CreateSut(FilmRentalStoreDatabaseContext ctx)
        {
            return new RentalController(_repoMock.Object, _validatorMock.Object, ctx);
        }


        [Fact]
        public async Task AddRental_WhenValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var ctx = CreateInMemoryContext(nameof(AddRental_WhenValidationFails_ReturnsBadRequest));
            var dto = new RentalDTO
            {
                CustomerId = 0, // invalid to trigger validation
                StaffId = 0,
                RentalDate = DateTime.UtcNow,
                InventoryId = 1
            };

            _validatorMock
                .Setup(v => v.ValidateAsync(dto, default))
                .ReturnsAsync(new ValidationResult(new List<ValidationFailure>
                {
                    new ValidationFailure("CustomerId", "Customer is required.")
                }));

            var sut = CreateSut(ctx);

            // Act
            var result = await sut.AddRentalAsync(dto);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsAssignableFrom<IEnumerable<ValidationFailure>>(bad.Value);
            Assert.Contains(errors, e => e.PropertyName == "CustomerId");
            _repoMock.Verify(r => r.AddRentalAsync(It.IsAny<RentalDTO>()), Times.Never);
        }


        [Fact]
        public async Task AddRental_WhenCustomerMissing_ReturnsNotFound()
        {
            // Arrange
            var ctx = CreateInMemoryContext(nameof(AddRental_WhenCustomerMissing_ReturnsNotFound));
            // No Customers seeded -> AnyAsync => false
            ctx.Database.EnsureCreated();

            var dto = new RentalDTO
            {
                CustomerId = 777,
                StaffId = 1,
                InventoryId = 10,
                RentalDate = DateTime.UtcNow
            };

            _validatorMock.Setup(v => v.ValidateAsync(dto, default))
                          .ReturnsAsync(new ValidationResult()); // valid

            var sut = CreateSut(ctx);

            // Act
            var result = await sut.AddRentalAsync(dto);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("Customer with ID", notFound.Value!.ToString());
            _repoMock.Verify(r => r.AddRentalAsync(It.IsAny<RentalDTO>()), Times.Never);
        }






        [Fact]
        public async Task GetRentalsByCustomerId_WhenEmpty_ThrowsKeyNotFound()
        {
            _repoMock.Setup(r => r.GetRentalsByCustomerIdAsync(777))
                     .ReturnsAsync(Enumerable.Empty<RentalDTO>());

            var ctx = CreateInMemoryContext(nameof(GetRentalsByCustomerId_WhenEmpty_ThrowsKeyNotFound));
            var sut = CreateSut(ctx);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetRentalsByCustomerIdAsync(777));
        }


        [Fact]
        public async Task GetRentalsByCustomerId_WhenFound_ReturnsOk()
        {
            var list = new List<RentalDTO>
            {
                new RentalDTO { RentalId = 1, CustomerId = 5, StaffId = 2, InventoryId = 10, RentalDate = DateTime.UtcNow }
            };
            _repoMock.Setup(r => r.GetRentalsByCustomerIdAsync(5)).ReturnsAsync(list);

            var ctx = CreateInMemoryContext(nameof(GetRentalsByCustomerId_WhenFound_ReturnsOk));
            var sut = CreateSut(ctx);

            var result = await sut.GetRentalsByCustomerIdAsync(5);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsAssignableFrom<IEnumerable<RentalDTO>>(ok.Value);
            Assert.Single(payload);
        }

        // 7) GET: toptenfilms (success -> Ok)
        [Fact]
        public async Task GetTopTenMostRentedFilms_ReturnsOk_WithData()
        {
            var data = new List<RentalDTO>
            {
                new RentalDTO { RentalId = 1, InventoryId = 10, CustomerId = 3, StaffId = 1, RentalDate = DateTime.UtcNow }
            };
            _repoMock.Setup(r => r.GetTopTenMostRentedFilmsAsync()).ReturnsAsync(data);

            var ctx = CreateInMemoryContext(nameof(GetTopTenMostRentedFilms_ReturnsOk_WithData));
            var sut = CreateSut(ctx);

            var result = await sut.GetTopTenMostRentedFilmsAsync();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsAssignableFrom<IEnumerable<RentalDTO>>(ok.Value);
            Assert.Single(payload);
        }

        // 8) GET: toptenfilms/store/{id} (empty -> throws KeyNotFound)
        [Fact]
        public async Task GetTopTenMostRentedFilmsByStoreId_WhenEmpty_ThrowsKeyNotFound()
        {
            _repoMock.Setup(r => r.GetTopTenMostRentedFilmsByStoreIdAsync(9))
                     .ReturnsAsync(Enumerable.Empty<RentalDTO>());

            var ctx = CreateInMemoryContext(nameof(GetTopTenMostRentedFilmsByStoreId_WhenEmpty_ThrowsKeyNotFound));
            var sut = CreateSut(ctx);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetTopTenMostRentedFilmsByStoreIdAsync(9));
        }

        // 9) PUT: update/returndate/{id} (empty rentals -> throws; when found -> Ok)
        [Fact]
        public async Task UpdateRentalReturnDate_EmptyThrows_AndFoundReturnsOk()
        {
            var ctx = CreateInMemoryContext(nameof(UpdateRentalReturnDate_EmptyThrows_AndFoundReturnsOk));
            var sut = CreateSut(ctx);

            // empty / not found
            _repoMock.Setup(r => r.GetRentalsByCustomerIdAsync(100))
                     .ReturnsAsync(Enumerable.Empty<RentalDTO>());
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.UpdateRentalReturnDateAsync(100, DateTime.UtcNow));

            // found
            _repoMock.Setup(r => r.GetRentalsByCustomerIdAsync(5))
                     .ReturnsAsync(new List<RentalDTO> { new RentalDTO { RentalId = 1, CustomerId = 5, InventoryId = 10, StaffId = 2, RentalDate = DateTime.UtcNow } });
            _repoMock.Setup(r => r.UpdateRentalReturnDateAsync(5, It.IsAny<DateTime>())).Returns(Task.CompletedTask);

            var okResult = await sut.UpdateRentalReturnDateAsync(5, DateTime.UtcNow.AddDays(1));
            var ok = Assert.IsType<OkObjectResult>(okResult);
            Assert.Equal("Return date updated successfully.", ok.Value);
        }
    }
}
