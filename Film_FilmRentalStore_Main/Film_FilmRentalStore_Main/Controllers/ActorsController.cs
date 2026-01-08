using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.ActorR;
//using Film_FilmRentalStore_Main.Repositories.FilmR;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;

namespace Film_FilmRentalStore_Main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly IActorRepository _actorRepository;
        //private readonly IFilmRepository _filmRepository;
        private readonly IValidator<ActorDTO> _validator;
        private readonly IMapper _mapper;
        private readonly ILogger<ActorsController> _logger;

        public ActorsController(IActorRepository actorRepository, IValidator<ActorDTO> validator, IMapper mapper, ILogger<ActorsController> logger)
        {
            _actorRepository = actorRepository;
            //_filmRepository = filmRepository;
            _validator = validator;
            _mapper = mapper;
            _logger = logger;
        }

        //[Authorize(Roles = "admin,clerk")]
        [HttpPost("/api/actors/post")]
        public async Task<IActionResult> AddActor([FromBody] ActorDTO actorDto)
        {
            var validationResult = await _validator.ValidateAsync(actorDto);
            string message = "{ " + $"timeStamp = {DateTime.UtcNow}" + " message = Validation failed } ";
            if (!validationResult.IsValid)
            {
                //throw new FluentValidation.ValidationException(message);
                return BadRequest(message);
            }

            try
            {
                await _actorRepository.AddActorAsync(actorDto);
                return Ok(new { Message = "Record Created Successfully" });
            }
            catch (Exception ex)
            {

                //throw new Exception(new { timeStamp = DateTime.UtcNow, message = "Validation failed" });
                return StatusCode(StatusCodes.Status500InternalServerError, new { timeStamp = DateTime.UtcNow, message = "Validation failed" }); //,errors = ex.Message });   
            }
        }


        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("/api/actors/lastname/{ln}")]
        public async Task<ActionResult<IEnumerable<ActorDTO>>> GetActorsByLastName(string ln)
        {
            //try
            //{
            //    var actors = await _actorRepository.GetActorsByLastNameAsync(ln);
            //    return Ok(actors);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error retrieving data");
            //    return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error retrieving data: {ex.Message}" });
            //}

            var actors = await _actorRepository.GetActorsByLastNameAsync(ln);

            if (actors.Count() == 0)
                throw new KeyNotFoundException($"There is no match for given last name {ln}");

            return Ok(actors);
        }

        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("/api/actors/firstname/{fn}")]
        public async Task<ActionResult<IEnumerable<ActorDTO>>> GetActorsByFirstName(string fn)
        {
            //try
            //{
            //    //var actors = await _actorRepository.GetActorsByFirstNameAsync(fn);
            //    //return Ok(actors);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error retrieving data");
            //    return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error retrieving data: {ex.Message}" });
            //}

            var actors = await _actorRepository.GetActorsByFirstNameAsync(fn);

            if (actors.Count() == 0)
                throw new KeyNotFoundException($"There is no match for given first name {fn}");

            return Ok(actors);
        }

        //[Authorize(Roles = "admin,clerk")]

        [HttpPut("/api/actors/update/lastname/{id}")]
        public async Task<IActionResult> UpdateActorLastNameAsync(int id, [FromBody] string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
            {
                //return BadRequest(new { Message = "Last name is required." });
                return BadRequest(new { timeStamp = DateTime.UtcNow, message = "Validation failed, Last name is empty" }); //,errors = ex.Message });   

            }

            try
            {
                await _actorRepository.UpdateActorLastNameAsync(id, lastName);
                return Ok(new { Message = "Actor Last Name Updated Successfully" });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error updating record");
                //return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error updating record: {ex.Message}" });
                return BadRequest(new { timeStamp = DateTime.UtcNow, message = "Validation failed" }); //,errors = ex.Message });   

            }
        }

        //[Authorize(Roles = "admin,clerk")]
        [HttpPut("/api/actors/update/firstname/{id}")]
        public async Task<IActionResult> UpdateActorFirstNameAsync(int id, [FromBody] string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                //return BadRequest(new { Message = "First name is required." });
                return StatusCode(StatusCodes.Status500InternalServerError, new { timeStamp = DateTime.UtcNow, message = "Validation failed, First name is empty" }); //,errors = ex.Message });   
            }

            try
            {
                await _actorRepository.UpdateActorFirstNameAsync(id, firstName);
                return Ok(new { Message = "Actor First Name Updated Successfully" });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error updating record");
                //return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error updating record: {ex.Message}" });
                return BadRequest(new { timeStamp = DateTime.UtcNow, message = "Validation failed" }); //,errors = ex.Message });   
            }
        }

        [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("/api/actors/{id}/film")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByActorIdAsync(int id)
        {
            //try
            //{
            //    //var films = await _actorRepository.GetFilmsByActorIdAsync(id);
            //    //return Ok(films);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error retrieving data");
            //    return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error retrieving data: {ex.Message}" });
            //}

            var films = await _actorRepository.GetFilmsByActorIdAsync(id);

            if (films.Count() == 0)
                throw new Exception($"No film Found for the actor id {id}");

            return Ok(films);
        }

        //[Authorize(Roles = "admin,clerk")]
        [HttpPut("/api/actors/{id}/film")]
        public async Task<IActionResult> AssignFilmToActorAsync(int id, [FromBody] FilmDTO filmDto)
        {
            //try
            //{
            //    await _actorRepository.AssignFilmToActorAsync(id, filmDto);
            //    return Ok(new { Message = "Film Assigned to Actor Successfully" });
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error assigning film");
            //    return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error assigning film: {ex.Message}" });
            //}

            await _actorRepository.AssignFilmToActorAsync(id, filmDto);
            return Ok(new { Message = "Film Assigned to Actor Successfully" });
        }

        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("/api/actors/toptenbyfilmcount")]
        public async Task<ActionResult<IEnumerable<ActorDTO>>> GetTopTenActorsByFilmCountAsync()
        {
            //try
            //{
            //    var actors = await _actorRepository.GetTopTenActorsByFilmCountAsync();
            //    return Ok(actors);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error retrieving data");
            //    return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error retrieving data: {ex.Message}" });
            //}
            var actors = await _actorRepository.GetTopTenActorsByFilmCountAsync();
            return Ok(actors);
        }


        //private bool ActorExists(int id)
        //{
        //    return _context.Actors.Any(e => e.ActorId == id);
        //}
    }
}
