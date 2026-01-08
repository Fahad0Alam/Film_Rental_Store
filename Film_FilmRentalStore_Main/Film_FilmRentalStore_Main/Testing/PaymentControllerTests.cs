

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FluentValidation;
using FluentValidation.Results;

using FilmRentalStoreProject.Controllers;
using Film_FilmRentalStore_Main.Repositories.PaymentR;
using Film_FilmRentalStore_Main.DTOs;

namespace Film_FilmRentalStore_Main.Testing
{
    public class PaymentControllerTests
    {
        private readonly Mock<IPaymentRepository> _repoMock = new();
        private readonly Mock<IValidator<PaymentDTO>> _validatorMock = new();

        private PaymentController CreateSut() => new PaymentController(_repoMock.Object, _validatorMock.Object);

        // 1) POST: add (validation fails -> BadRequest with errors)
        [Fact]
        public async Task AddPayment_WhenValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var dto = new PaymentDTO
            {
                CustomerId = 0,
                StaffId = 0,
                RentalId = null,
                Amount = 0m,
                PaymentDate = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow
            };

            _validatorMock
                .Setup(v => v.ValidateAsync(dto, default))
                .ReturnsAsync(new ValidationResult(new List<ValidationFailure>
                {
                    new ValidationFailure("CustomerId", "Customer ID must be greater than zero.")
                }));

            var sut = CreateSut();

            // Act
            var result = await sut.AddPayment(dto);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsAssignableFrom<IEnumerable<ValidationFailure>>(bad.Value);
            Assert.Contains(errors, e => e.PropertyName == "CustomerId");
            _repoMock.Verify(r => r.AddPaymentAsync(It.IsAny<PaymentDTO>()), Times.Never);
        }

        // 2) POST: add (valid -> Ok and repo called)
        [Fact]
        public async Task AddPayment_WhenValid_ReturnsOk_AndSaves()
        {
            // Arrange
            var dto = new PaymentDTO
            {
                CustomerId = 1,
                StaffId = 2,
                RentalId = 3,
                Amount = 9.99m,
                PaymentDate = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow
            };

            _validatorMock
                .Setup(v => v.ValidateAsync(dto, default))
                .ReturnsAsync(new ValidationResult());

            _repoMock.Setup(r => r.AddPaymentAsync(dto)).Returns(Task.CompletedTask);

            var sut = CreateSut();

            // Act
            var result = await sut.AddPayment(dto);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Payment added successfully.", ok.Value);
            _repoMock.Verify(r => r.AddPaymentAsync(dto), Times.Once);
        }

        // 3) GET: revenue/datewise (success -> Ok with payload)
        [Fact]
        public async Task GetRevenueDateWise_ReturnsOk_WithData()
        {
            var data = new List<RevenueDTO>
            {
                new RevenueDTO { PaymentDate = DateTime.UtcNow.Date, TotalRevenue = 100m },
                new RevenueDTO { PaymentDate = DateTime.UtcNow.Date.AddDays(-1), TotalRevenue = 50m }
            };
            _repoMock.Setup(r => r.GetRevenueDateWiseAsync()).ReturnsAsync(data);

            var sut = CreateSut();

            var result = await sut.GetRevenueDateWise();

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsAssignableFrom<IEnumerable<RevenueDTO>>(ok.Value);
            Assert.Equal(2, payload.Count());
        }

        // 4) GET: revenue/datewise (repo throws -> StatusCode 500)
        [Fact]
        public async Task GetRevenueDateWise_WhenRepoThrows_Returns500()
        {
            _repoMock.Setup(r => r.GetRevenueDateWiseAsync())
                     .ThrowsAsync(new Exception("boom"));

            var sut = CreateSut();

            var result = await sut.GetRevenueDateWise();

            var status = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, status.StatusCode);
        }

        // 5) GET: revenue/datewise/{storeId} (empty -> throws KeyNotFound)
        [Fact]
        public async Task GetRevenueDateWiseByStore_WhenEmpty_ThrowsKeyNotFound()
        {
            _repoMock.Setup(r => r.GetRevenueDateWiseByStoreAsync(7))
                     .ReturnsAsync(Enumerable.Empty<RevenueDTO>());

            var sut = CreateSut();

            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetRevenueDateWiseByStore(7));
        }

        // 6) GET: revenue/datewise/{storeId} (success -> Ok)
        [Fact]
        public async Task GetRevenueDateWiseByStore_WhenFound_ReturnsOk()
        {
            var list = new List<RevenueDTO>
            {
                new RevenueDTO { PaymentDate = DateTime.UtcNow.Date, TotalRevenue = 123.45m }
            };
            _repoMock.Setup(r => r.GetRevenueDateWiseByStoreAsync(1)).ReturnsAsync(list);

            var sut = CreateSut();

            var result = await sut.GetRevenueDateWiseByStore(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsAssignableFrom<IEnumerable<RevenueDTO>>(ok.Value);
            Assert.Single(payload);
        }

        // 7) GET: revenue/filmwise (success -> Ok)
        [Fact]
        public async Task GetRevenueFilmWise_ReturnsOk_WithData()
        {
            var list = new List<RevenueDTO>
            {
                new RevenueDTO { FilmTitle = "Film A", TotalRevenue = 75m },
                new RevenueDTO { FilmTitle = "Film B", TotalRevenue = 25m }
            };
            _repoMock.Setup(r => r.GetRevenueFilmWiseAsync()).ReturnsAsync(list);

            var sut = CreateSut();

            var result = await sut.GetRevenueFilmWise();

            var ok = Assert.IsType<OkObjectResult>(result);
            var payload = Assert.IsAssignableFrom<IEnumerable<RevenueDTO>>(ok.Value);
            Assert.Equal(2, payload.Count());
        }

        // 8) GET: revenue/filmwise (repo throws -> StatusCode 500)
        [Fact]
        public async Task GetRevenueFilmWise_WhenRepoThrows_Returns500()
        {
            _repoMock.Setup(r => r.GetRevenueFilmWiseAsync())
                     .ThrowsAsync(new Exception("db error"));

            var sut = CreateSut();

            var result = await sut.GetRevenueFilmWise();

            var status = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, status.StatusCode);
        }

        // 9) GET: revenue/film/{id} (null -> throws KeyNotFound)
        [Fact]
        public async Task GetRevenueByFilm_WhenNull_ThrowsKeyNotFound()
        {
            _repoMock.Setup(r => r.GetRevenueByFilmAsync(99)).ReturnsAsync((RevenueDTO)null!);

            var sut = CreateSut();

            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetRevenueByFilm(99));
        }

        // 10) GET: revenue/films/store/{id} (empty -> throws KeyNotFound; success -> Ok)
        [Fact]
        public async Task GetRevenueByStoreFilms_EmptyThrows_AndFoundReturnsOk()
        {
            // empty
            _repoMock.Setup(r => r.GetRevenueByStoreFilmsAsync(5))
                     .ReturnsAsync(Enumerable.Empty<RevenueDTO>());
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetRevenueByStoreFilms(5));

            // found
            var list = new List<RevenueDTO>
            {
                new RevenueDTO { FilmTitle = "Film X", TotalRevenue = 200m }
            };
            _repoMock.Setup(r => r.GetRevenueByStoreFilmsAsync(2)).ReturnsAsync(list);

            var okResult = await sut.GetRevenueByStoreFilms(2);
            var ok = Assert.IsType<OkObjectResult>(okResult);
            var payload = Assert.IsAssignableFrom<IEnumerable<RevenueDTO>>(ok.Value);
            Assert.Single(payload);
        }
    }
}


