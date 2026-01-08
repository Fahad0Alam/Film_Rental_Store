
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FluentValidation;
using FluentValidation.Results;

using AutoMapper;

// App namespaces (adjust if your test project uses different references)
using Film_FilmRentalStore.Controllers;
using Film_FilmRentalStore.Repositories.FilmR;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;






namespace Film_FilmRentalStore_Main.Testing
{
    public class FilmControllerTests
    {
        private readonly Mock<IFilmRepository> _repoMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IValidator<FilmDTO>> _validatorMock = new();

        private FilmController CreateSut()
        {
            return new FilmController(_repoMock.Object, _mapperMock.Object, _validatorMock.Object);
        }

        // 1) GET: /allFilms
        [Fact]
        public void GetAllFilms_ReturnsOk_WithList()
        {
            // Arrange
            var films = new List<FilmDTO>
            {
                new FilmDTO { FilmId = 1, Title = "A", RentalDuration = 3, RentalRate = 1.5m, LanguageId = 1, ReplacementCost = 10, Length = 90 },
                new FilmDTO { FilmId = 2, Title = "B", RentalDuration = 5, RentalRate = 2.0m, LanguageId = 1, ReplacementCost = 15, Length = 110 }
            };
            _repoMock.Setup(r => r.GetAllFilms()).Returns(films);
            var sut = CreateSut();

            // Act
            var result = sut.GetAllFilms();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var payload = Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value);
            Assert.Equal(2, payload.Count());
        }

        // 2) POST: /post (validation fails)
        [Fact]
        public async Task AddFilm_WhenValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var film = new FilmDTO { Title = "", RentalRate = 0, LanguageId = 0, ReplacementCost = 10, RentalDuration = 0, Length = 0 };
            _validatorMock
                .Setup(v => v.Validate(film))
                .Returns(new ValidationResult(new List<ValidationFailure>
                {
                    new ValidationFailure("Title", "Title is required.")
                }));

            var sut = CreateSut();

            // Act
            var result = await sut.AddFilm(film);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsAssignableFrom<IEnumerable<ValidationFailure>>(bad.Value);
            Assert.Contains(errors, e => e.PropertyName == "Title");
            _repoMock.Verify(r => r.AddFilmAsync(It.IsAny<FilmDTO>()), Times.Never);
        }

        // 3) POST: /post (valid)
        [Fact]
        public async Task AddFilm_WhenValid_ReturnsOk_AndSaves()
        {
            // Arrange
            var film = new FilmDTO { Title = "Valid", RentalRate = 1.5m, LanguageId = 1, ReplacementCost = 10, RentalDuration = 3, Length = 100 };
            _validatorMock
                .Setup(v => v.Validate(film))
                .Returns(new ValidationResult());

            _repoMock.Setup(r => r.AddFilmAsync(film)).Returns(Task.CompletedTask);

            var sut = CreateSut();

            // Act
            var result = await sut.AddFilm(film);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Record Created Successfully", ok.Value);
            _repoMock.Verify(r => r.AddFilmAsync(film), Times.Once);
        }

        // 4) GET: title/{title} (empty -> throw)
        //[Fact]
        //public async Task GetFilmsByTitle_WhenEmpty_ThrowsKeyNotFound()
        //{
        //    // Arrange
        //    _repoMock.Setup(r => r.GetFilmsByTitleAsync("X")).ReturnsAsync(Enumerable.Empty<FilmDTO>());
        //    var sut = CreateSut();

        //    // Act + Assert
        //    await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetFilmsByTitle("X"));
        //}

        // 5) GET: title/{title} (ok)
        [Fact]
        public async Task GetFilmsByTitle_WhenFound_ReturnsOk()
        {
            // Arrange
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 10, Title = "X", RentalRate = 1, LanguageId = 1, ReplacementCost = 5, RentalDuration = 2, Length = 80 } };
            _repoMock.Setup(r => r.GetFilmsByTitleAsync("X")).ReturnsAsync(list);
            var sut = CreateSut();

            // Act
            var result = await sut.GetFilmsByTitle("X");

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value);
            Assert.Single(data);
        }

        // 6) GET: year/{year} (empty -> throw)
        [Fact]
        public async Task GetFilmsByYear_WhenEmpty_ThrowsKeyNotFound()
        {
            _repoMock.Setup(r => r.GetFilmsByYearAsync(2001)).ReturnsAsync(Enumerable.Empty<FilmDTO>());
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetFilmsByYear(2001));
        }

        // 7) GET: duration/gt/{rd}
        [Fact]
        public async Task GetFilmsByRentalDurationGreaterThan_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", RentalDuration = 7, RentalRate = 1, LanguageId = 1, ReplacementCost = 5, Length = 60 } };
            _repoMock.Setup(r => r.GetFilmsByRentalDurationGreaterThanAsync(3)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByRentalDurationGreaterThan(3);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 8) GET: rate/gt/{rate}
        [Fact]
        public async Task GetFilmsByRentalRateGreaterThan_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", RentalDuration = 3, RentalRate = 9.99m, LanguageId = 1, ReplacementCost = 5, Length = 60 } };
            _repoMock.Setup(r => r.GetFilmsByRentalRateGreaterThanAsync(5m)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByRentalRateGreaterThan(5m);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 9) GET: length/gt/{length}
        [Fact]
        public async Task GetFilmsByLengthGreaterThan_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", RentalDuration = 3, RentalRate = 1m, LanguageId = 1, ReplacementCost = 5, Length = 120 } };
            _repoMock.Setup(r => r.GetFilmsByLengthGreaterThanAsync(100)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByLengthGreaterThan(100);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 10) GET: duration/lt/{rd}
        [Fact]
        public async Task GetFilmsByRentalDurationLessThan_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", RentalDuration = 2, RentalRate = 1m, LanguageId = 1, ReplacementCost = 5, Length = 60 } };
            _repoMock.Setup(r => r.GetFilmsByRentalDurationLessThanAsync(3)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByRentalDurationLessThan(3);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 11) GET: rate/lt/{rate}
        [Fact]
        public async Task GetFilmsByRentalRateLessThan_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", RentalDuration = 3, RentalRate = 0.99m, LanguageId = 1, ReplacementCost = 5, Length = 60 } };
            _repoMock.Setup(r => r.GetFilmsByRentalRateLessThanAsync(1m)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByRentalRateLessThan(1m);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 12) GET: length/lt/{length}
        [Fact]
        public async Task GetFilmsByLengthLessThan_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", RentalDuration = 3, RentalRate = 1m, LanguageId = 1, ReplacementCost = 5, Length = 50 } };
            _repoMock.Setup(r => r.GetFilmsByLengthLessThanAsync(60)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByLengthLessThan(60);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 13) GET: betweenyear/{from}/{to}
        [Fact]
        public async Task GetFilmsBetweenYears_ReturnsOk()
        {
            var list = new List<FilmDTO> { new FilmDTO { FilmId = 1, Title = "T", ReleaseYear = 2005, RentalDuration = 3, RentalRate = 1m, LanguageId = 1, ReplacementCost = 5, Length = 60 } };
            _repoMock.Setup(r => r.GetFilmsBetweenYearsAsync(2000, 2010)).ReturnsAsync(list);
            var sut = CreateSut();

            var result = await sut.GetFilmsByReleaseYearRange(2000, 2010);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Single(Assert.IsAssignableFrom<IEnumerable<FilmDTO>>(ok.Value));
        }

        // 14) GET: countbyyear
        [Fact]
        public async Task GetFilmCountByYear_ReturnsOkWithCounts()
        {
            var counts = new List<FilmCountByYearDTO>
            {
                new FilmCountByYearDTO { Year = "2005", Count = 3 },
                new FilmCountByYearDTO { Year = "2006", Count = 5 }
            };
            _repoMock.Setup(r => r.GetFilmCountByYearAsync()).ReturnsAsync(counts);
            var sut = CreateSut();

            var result = await sut.GetFilmCountByYear();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var data = Assert.IsAssignableFrom<IEnumerable<FilmCountByYearDTO>>(ok.Value);
            Assert.Equal(2, data.Count());
        }

        // 15) GET: {id}/actors (empty -> throw)
        [Fact]
        public async Task GetActorsByFilmId_WhenEmpty_ThrowsKeyNotFound()
        {
            _repoMock.Setup(r => r.GetActorsByFilmIdAsync(7)).ReturnsAsync(Enumerable.Empty<ActorDTO>());
            var sut = CreateSut();
            await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetActorsByFilmId(7));
        }

        // ------------------------------ PUT: Ratings ------------------------------

        // 16) PUT: update/rating/{id} (out-of-range -> bad request)
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public async Task UpdateFilmRating_WhenOutOfRange_ReturnsBadRequest(int rating)
        {
            var sut = CreateSut();

            var result = await sut.UpdateFilmRating(99, rating);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Rating must be between 1 and 5.", bad.Value);
            _repoMock.Verify(r => r.UpdateFilmRatingAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        // 17) PUT: update/rating/{id} (repo false -> NotFound)
        [Fact]
        public async Task UpdateFilmRating_WhenRepoReturnsFalse_ReturnsNotFound()
        {
            _repoMock.Setup(r => r.UpdateFilmRatingAsync(99, "PG")).ReturnsAsync(false);
            var sut = CreateSut();

            var result = await sut.UpdateFilmRating(99, 2); // 2 => PG

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("not found", notFound.Value!.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        // 18) PUT: update/rating/{id} (repo true -> NoContent)
        [Fact]
        public async Task UpdateFilmRating_WhenOk_ReturnsNoContent()
        {
            _repoMock.Setup(r => r.UpdateFilmRatingAsync(99, "R")).ReturnsAsync(true);
            var sut = CreateSut();

            var result = await sut.UpdateFilmRating(99, 4); // 4 => R

            Assert.IsType<NoContentResult>(result);
            _repoMock.Verify(r => r.UpdateFilmRatingAsync(99, "R"), Times.Once);
        }
    }
}
