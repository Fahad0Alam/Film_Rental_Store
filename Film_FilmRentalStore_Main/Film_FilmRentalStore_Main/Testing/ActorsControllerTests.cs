using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.Controllers;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Repositories.ActorR;
using Film_FilmRentalStore_Main.Validation;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Film_FilmRentalStore_Main.UnitTesting
{
    public class ActorsControllerTests
    {
        private readonly Mock<IActorRepository> _repoMock;
        private readonly IValidator<ActorDTO> _validator;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILogger<ActorsController>> _loggerMock;

        public ActorsControllerTests()
        {
            _repoMock = new Mock<IActorRepository>(MockBehavior.Strict);
            _validator = new ActorDTOValidator(); // Use real validator
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILogger<ActorsController>>();
        }

        private ActorsController CreateController()
        {
            return new ActorsController(_repoMock.Object, _validator, _mapperMock.Object, _loggerMock.Object);
        }

        private static ActorDTO ValidActorDto() => new ActorDTO
        {
            FirstName = "RaviKumar",
            LastName = "Grandhe",
            LastUpdate = DateTime.UtcNow.AddMinutes(-5)
        };

        private static ActorDTO InvalidActorDto() => new ActorDTO
        {
            FirstName = "",                 // invalid: empty
            LastName = "Ab",                // invalid: < 4 chars
            LastUpdate = DateTime.UtcNow.AddMinutes(10) // invalid: future
        };

        // POST: /api/actors/post
        [Fact]
        public async Task AddActor_ReturnsOk_OnValidDto()
        {
            // Arrange
            var controller = CreateController();
            var dto = ValidActorDto();

            _repoMock.Setup(r => r.AddActorAsync(dto))
                     .Returns(Task.CompletedTask);

            // Act
            var result = await controller.AddActor(dto);

            // Assert
            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.StatusCode.Should().Be(StatusCodes.Status200OK);
            ok.Value.Should().BeEquivalentTo(new { Message = "Record Created Successfully" });

            _repoMock.Verify(r => r.AddActorAsync(dto), Times.Once);
        }

        [Fact]
        public async Task AddActor_ReturnsBadRequest_OnInvalidDto()
        {
            // Arrange
            var controller = CreateController();
            var dto = InvalidActorDto();

            // No repo call expected because validation fails before repository
            // Act
            var result = await controller.AddActor(dto);

            // Assert
            var bad = result as BadRequestObjectResult;
            bad.Should().NotBeNull();
            bad!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            bad.Value.Should().NotBeNull();

            _repoMock.Verify(r => r.AddActorAsync(It.IsAny<ActorDTO>()), Times.Never);
        }

        [Fact]
        public async Task AddActor_Returns500_WhenRepositoryThrows()
        {
            // Arrange
            var controller = CreateController();
            var dto = ValidActorDto();

            _repoMock.Setup(r => r.AddActorAsync(dto))
                     .ThrowsAsync(new Exception("DB down"));

            // Act
            var result = await controller.AddActor(dto);

            // Assert
            var objRes = result as ObjectResult;
            objRes.Should().NotBeNull();
            objRes!.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
            objRes.Value.Should().BeEquivalentTo(new
            {
                timeStamp = objRes.Value!.GetType().GetProperty("timeStamp")!.GetValue(objRes.Value),
                message = "Validation failed"
            });

            _repoMock.Verify(r => r.AddActorAsync(dto), Times.Once);
        }


        // GET: /api/actors/lastname/{ln}
        [Fact]
        public async Task GetActorsByLastName_ReturnsOk_WhenFound()
        {
            // Arrange
            var controller = CreateController();
            var ln = "Bachchan";
            var expected = new List<ActorDTO>
            {
                new ActorDTO { FirstName = "Amitabh", LastName = ln, LastUpdate = DateTime.UtcNow.AddDays(-1) },
                new ActorDTO { FirstName = "Abhishek", LastName = ln, LastUpdate = DateTime.UtcNow.AddDays(-2) },
            };

            _repoMock.Setup(r => r.GetActorsByLastNameAsync(ln))
                     .ReturnsAsync(expected);

            // Act
            var result = await controller.GetActorsByLastName(ln);

            // Assert
            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
            var payload = ok!.Value as IEnumerable<ActorDTO>;
            payload.Should().NotBeNull();
            payload!.Should().HaveCount(2);

            _repoMock.Verify(r => r.GetActorsByLastNameAsync(ln), Times.Once);
        }

        [Fact]
        public async Task GetActorsByLastName_ThrowsException_WhenNoneFound()
        {
            // Arrange
            var controller = CreateController();
            var ln = "NoMatch";

            _repoMock.Setup(r => r.GetActorsByLastNameAsync(ln))
                     .ReturnsAsync(Enumerable.Empty<ActorDTO>());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetActorsByLastName(ln));
            ex.Message.Should().Contain($"There is no match for given last name {ln}");

            _repoMock.Verify(r => r.GetActorsByLastNameAsync(ln), Times.Once);
        }


        // GET: /api/actors/firstname/{fn}
        [Fact]
        public async Task GetActorsByFirstName_ReturnsOk_WhenFound()
        {
            // Arrange
            var controller = CreateController();
            var fn = "Ravi";
            var expected = new List<ActorDTO>
            {
                new ActorDTO { FirstName = fn, LastName = "Teja", LastUpdate = DateTime.UtcNow.AddDays(-1) }
            };

            _repoMock.Setup(r => r.GetActorsByFirstNameAsync(fn))
                     .ReturnsAsync(expected);

            // Act
            var result = await controller.GetActorsByFirstName(fn);

            // Assert
            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
            var payload = ok!.Value as IEnumerable<ActorDTO>;
            payload.Should().NotBeNull();
            payload!.Should().HaveCount(1);

            _repoMock.Verify(r => r.GetActorsByFirstNameAsync(fn), Times.Once);
        }

        [Fact]
        public async Task GetActorsByFirstName_ThrowsException_WhenNoneFound()
        {
            // Arrange
            var controller = CreateController();
            var fn = "NoMatch";

            _repoMock.Setup(r => r.GetActorsByFirstNameAsync(fn))
                     .ReturnsAsync(Enumerable.Empty<ActorDTO>());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => controller.GetActorsByFirstName(fn));
            ex.Message.Should().Contain($"There is no match for given first name {fn}");

            _repoMock.Verify(r => r.GetActorsByFirstNameAsync(fn), Times.Once);
        }


        // PUT: /api/actors/update/lastname/{id}
        [Fact]
        public async Task UpdateActorLastName_ReturnsOk_OnValidInput()
        {
            // Arrange
            var controller = CreateController();
            int id = 10;
            string lastName = "Khan";

            _repoMock.Setup(r => r.UpdateActorLastNameAsync(id, lastName))
                     .Returns(Task.CompletedTask);

            // Act
            var result = await controller.UpdateActorLastNameAsync(id, lastName);

            // Assert
            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeEquivalentTo(new { Message = "Actor Last Name Updated Successfully" });

            _repoMock.Verify(r => r.UpdateActorLastNameAsync(id, lastName), Times.Once);
        }

        [Fact]
        public async Task UpdateActorLastName_ReturnsBadRequest_WhenLastNameIsEmpty_PerControllerLogic()
        {
            // Arrange
            var controller = CreateController();
            int id = 10;
            string lastName = "   ";

            // Act
            var result = await controller.UpdateActorLastNameAsync(id, lastName);

            // Assert (controller returns OK with validation failed message)
            var ok = result as BadRequestObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().NotBeNull();
            ok.Value!.ToString().Should().Contain("Validation failed, Last name is empty");

            _repoMock.Verify(r => r.UpdateActorLastNameAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UpdateActorLastName_ReturnsBadRequest_WhenRepositoryThrows()
        {
            // Arrange
            var controller = CreateController();
            int id = 10;
            string lastName = "Khan";

            _repoMock.Setup(r => r.UpdateActorLastNameAsync(id, lastName))
                     .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await controller.UpdateActorLastNameAsync(id, lastName);

            // Assert
            var bad = result as BadRequestObjectResult;
            bad.Should().NotBeNull();
            bad!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            bad.Value!.ToString().Should().Contain("Validation failed");

            _repoMock.Verify(r => r.UpdateActorLastNameAsync(id, lastName), Times.Once);
        }


        // PUT: /api/actors/update/firstname/{id}
        [Fact]
        public async Task UpdateActorFirstName_ReturnsOk_OnValidInput()
        {
            // Arrange
            var controller = CreateController();
            int id = 11;
            string firstName = "Shah";

            _repoMock.Setup(r => r.UpdateActorFirstNameAsync(id, firstName))
                     .Returns(Task.CompletedTask);

            // Act
            var result = await controller.UpdateActorFirstNameAsync(id, firstName);

            // Assert
            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeEquivalentTo(new { Message = "Actor First Name Updated Successfully" });

            _repoMock.Verify(r => r.UpdateActorFirstNameAsync(id, firstName), Times.Once);
        }

        [Fact]
        public async Task UpdateActorFirstName_Returns500_WhenFirstNameIsEmpty_PerControllerLogic()
        {
            // Arrange
            var controller = CreateController();
            int id = 11;
            string firstName = "  ";

            // Act
            var result = await controller.UpdateActorFirstNameAsync(id, firstName);

            // Assert (controller returns 500)
            var objRes = result as ObjectResult;
            objRes.Should().NotBeNull();
            objRes!.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
            objRes.Value!.ToString().Should().Contain("Validation failed, First name is empty");

            _repoMock.Verify(r => r.UpdateActorFirstNameAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UpdateActorFirstName_ReturnsBadRequest_WhenRepositoryThrows()
        {
            // Arrange
            var controller = CreateController();
            int id = 11;
            string firstName = "Shah";

            _repoMock.Setup(r => r.UpdateActorFirstNameAsync(id, firstName))
                     .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await controller.UpdateActorFirstNameAsync(id, firstName);

            // Assert
            var bad = result as BadRequestObjectResult;
            bad.Should().NotBeNull();
            bad!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            bad.Value!.ToString().Should().Contain("Validation failed");

            _repoMock.Verify(r => r.UpdateActorFirstNameAsync(id, firstName), Times.Once);
        }


        // GET: /api/actors/{id}/films
        [Fact]
        public async Task GetFilmsByActorId_ReturnsOk_WhenFound()
        {
            // Arrange
            var controller = CreateController();
            int id = 21;
            var films = new List<FilmDTO>
            {
                new FilmDTO { FilmId = 100, Title = "Action Hero", LanguageId = 1, RentalDuration = 3, RentalRate = 2.99m, ReplacementCost = 10m, LastUpdate = DateTime.UtcNow.AddDays(-1) },
                new FilmDTO { FilmId = 101, Title = "Drama King", LanguageId = 1, RentalDuration = 3, RentalRate = 2.99m, ReplacementCost = 10m, LastUpdate = DateTime.UtcNow.AddDays(-2) },
            };

            _repoMock.Setup(r => r.GetFilmsByActorIdAsync(id))
                     .ReturnsAsync(films);

            // Act
            var result = await controller.GetFilmsByActorIdAsync(id);

            // Assert
            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
            var payload = ok!.Value as IEnumerable<FilmDTO>;
            payload.Should().NotBeNull();
            payload!.Should().HaveCount(2);

            _repoMock.Verify(r => r.GetFilmsByActorIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetFilmsByActorId_ThrowsException_WhenNoneFound()
        {
            // Arrange
            var controller = CreateController();
            int id = 22;

            _repoMock.Setup(r => r.GetFilmsByActorIdAsync(id))
                     .ReturnsAsync(Enumerable.Empty<FilmDTO>());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => controller.GetFilmsByActorIdAsync(id));
            ex.Message.Should().Contain($"No film Found for the actor id {id}");

            _repoMock.Verify(r => r.GetFilmsByActorIdAsync(id), Times.Once);
        }


        // PUT: /api/actors/{id}/film
        [Fact]
        public async Task AssignFilmToActor_ReturnsOk()
        {
            // Arrange
            var controller = CreateController();
            int id = 33;
            var film = new FilmDTO
            {
                FilmId = 200,
                Title = "Mass Maharaja",
                LanguageId = 1,
                RentalDuration = 3,
                RentalRate = 2.99m,
                ReplacementCost = 10m,
                LastUpdate = DateTime.UtcNow.AddDays(-1)
            };

            _repoMock.Setup(r => r.AssignFilmToActorAsync(id, film))
                     .Returns(Task.CompletedTask);

            // Act
            var result = await controller.AssignFilmToActorAsync(id, film);

            // Assert
            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeEquivalentTo(new { Message = "Film Assigned to Actor Successfully" });

            _repoMock.Verify(r => r.AssignFilmToActorAsync(id, film), Times.Once);
        }


        // GET: /api/actors/toptenbyfilmcount
        [Fact]
        public async Task GetTopTenActorsByFilmCount_ReturnsOk()
        {

            // Arrange
            var controller = CreateController();

            var list = Enumerable.Range(1, 10)
                .Select(i => new ActorFilmCountDTO
                {
                    ActorId = i,
                    Name = $"F{i}Name L{i}Name",
                    FilmCount = 10 - i
                })
                .ToList();

            _repoMock.Setup(r => r.GetTopTenActorsByFilmCountAsync())
                     .ReturnsAsync(list);

            // Act
            var result = await controller.GetTopTenActorsByFilmCountAsync();

            // Assert
            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var payload = ok.Value as IEnumerable<ActorFilmCountDTO>;
            payload.Should().NotBeNull();
            payload!.Should().HaveCount(10);
            payload.Should().BeEquivalentTo(list); // optional deep compare

            _repoMock.Verify(r => r.GetTopTenActorsByFilmCountAsync(), Times.Once);
            _repoMock.VerifyNoOtherCalls();

        }
    }
}