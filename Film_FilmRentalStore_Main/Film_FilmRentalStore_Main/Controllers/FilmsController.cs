//Film controller 

using AutoMapper;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore.Repositories.FilmR;
using Film_FilmRentalStore_Main.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Film_FilmRentalStore.Controllers
{
    //[Authorize(Roles = "admin,clerk")]
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private readonly IFilmRepository _filmRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<FilmDTO> _validator;

        public FilmController(IFilmRepository filmRepository, IMapper mapper, IValidator<FilmDTO> validator)
        {
            _filmRepository = filmRepository;
            _mapper = mapper;
            _validator = validator;
        }

        // [Authorize(Roles = "admin,clerk,user")]
        // GET: api/films
        [HttpGet("/allFilms")]
        public ActionResult<IEnumerable<FilmDTO>> GetAllFilms()
        {
            var films = _filmRepository.GetAllFilms();
            return Ok(films);
        }

        // [Authorize(Roles = "admin,clerk")]
        [HttpPost("post")]
        public async Task<IActionResult> AddFilm([FromBody] FilmDTO filmDto)
        {
            var validationResult = _validator.Validate(filmDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            try
            {
                await _filmRepository.AddFilmAsync(filmDto);
                return Ok("Record Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating record: {ex.Message}");
            }
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("title/{title}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByTitle(string title)
        {
            try
            {
                var films = await _filmRepository.GetFilmsByTitleAsync(title);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);
            //try
            //{
            //    var films = await _filmRepository.GetFilmsByTitleAsync(title);
            //    return Ok(films);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
            //}
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("year/{year}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByYear(int year)
        {

                var films = await _filmRepository.GetFilmsByYearAsync(year);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);

            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
            //}
           
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("duration/gt/{rd}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByRentalDurationGreaterThan(int rd)
        {

                var films = await _filmRepository.GetFilmsByRentalDurationGreaterThanAsync(rd);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);


            
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("rate/gt/{rate}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByRentalRateGreaterThan(decimal rate)
        {

                var films = await _filmRepository.GetFilmsByRentalRateGreaterThanAsync(rate);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);


            
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("length/gt/{length}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByLengthGreaterThan(int length)
        {

                var films = await _filmRepository.GetFilmsByLengthGreaterThanAsync(length);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);

            
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("duration/lt/{rd}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByRentalDurationLessThan(int rd)
        {

                var films = await _filmRepository.GetFilmsByRentalDurationLessThanAsync(rd);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);

           
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("rate/lt/{rate}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByRentalRateLessThan(decimal rate)
        {
            try
            {
                var films = await _filmRepository.GetFilmsByRentalRateLessThanAsync(rate);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);


            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("length/lt/{length}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByLengthLessThan(int length)
        {

                var films = await _filmRepository.GetFilmsByLengthLessThanAsync(length);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);


        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("betweenyear/{from}/{to}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByReleaseYearRange(int from, int to)
        {

                var films = await _filmRepository.GetFilmsBetweenYearsAsync(from, to);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);

        }

        //  [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("rating/lt/{rating}")]
        /* public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByRatingLessThan(decimal rating)
         {
             try
             {
                 var films = await _filmRepository.GetFilmsByRatingLessThanAsync(rating);
                 return Ok(films);
             }
             catch (Exception ex)
             {
                 return StatusCode(500, $"Internal server error: {ex.Message}");
             }
         }*/

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("rating/gt/{rating}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByRatingGreaterThan(decimal rating)
        {

                var films = await _filmRepository.GetFilmsByRatingGreaterThanAsync(rating);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(films);

        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("language/{lang}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByLanguage(string lang)
        {

                var films = await _filmRepository.GetFilmsByLanguageAsync(lang);
            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");

                return Ok(films);

        }

        //  [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("countbyyear")]
        public async Task<ActionResult<IEnumerable<FilmCountByYearDTO>>> GetFilmCountByYear()
        {
            try
            {
                var filmCounts = await _filmRepository.GetFilmCountByYearAsync();
                return Ok(filmCounts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //  [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("{id}/actors")]
        public async Task<ActionResult<IEnumerable<ActorDTO>>> GetActorsByFilmId(int id)
        {

                var actors = await _filmRepository.GetActorsByFilmIdAsync(id);
            if (!actors.Any() || actors == null)
                throw new KeyNotFoundException("Film not found.");
                return Ok(actors);

        }

        //  [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("category/{categoryName}")]
        public async Task<ActionResult<IEnumerable<FilmDTO>>> GetFilmsByCategory(string categoryName)
        {
            
                var films = await _filmRepository.GetFilmsByCategoryAsync(categoryName);

            if (!films.Any() || films == null)
                throw new KeyNotFoundException("Film not found.");

                return Ok(films);

        }

        // [Authorize(Roles = "admin,clerk")]
        /* [HttpPut("{id}/actor")]
         public async Task<ActionResult> AssignActorToFilm(int id, [FromBody] ActorDTO actorDto)
         {
             var validator = new ActorDTOValidator();
             var validationResult = validator.Validate(actorDto);

             if (!validationResult.IsValid)
             {
                 return BadRequest(validationResult.Errors);
             }

             try
             {
                 await _filmRepository.AssignActorToFilmAsync(id, actorDto);
                 return NoContent();
             }
             catch (Exception ex)
             {
                 return StatusCode(500, $"Internal server error: {ex.Message}");
             }
         }
        */
        // [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/title/{id}")]
        public async Task<ActionResult> UpdateFilmTitle(int id, [FromBody] string title)
        {
            if (string.IsNullOrEmpty(title) || title.Length > 100)
            {
                return BadRequest("Title is required and cannot be longer than 100 characters.");
            }

            var films = await _filmRepository.GetFilmByIdAsync(id);
            if (films == null || !films.Any())
                throw new KeyNotFoundException("Film not found.");
            else
            {
                await _filmRepository.UpdateFilmTitleAsync(id, title);
                return NoContent();
            }


        }

        // [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/releaseyear/{id}")]
        public async Task<ActionResult> UpdateFilmReleaseYear(int id, [FromBody] int releaseYear)
        {
            if (releaseYear < 1900 || releaseYear > DateTime.Now.Year)
            {
                return BadRequest("Release year must be between 1900 and the current year.");
            }


            var films = await _filmRepository.GetFilmByIdAsync(id);
            if (films == null || !films.Any())
                throw new KeyNotFoundException("Film not found.");
            else
            {
                await _filmRepository.UpdateFilmReleaseYearAsync(id, releaseYear);
                return NoContent();
            }

        }

        // [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/rentalduration/{id}")]
        public async Task<ActionResult> UpdateFilmRentalDuration(int id, [FromBody] byte rentalDuration)
        {
            if (rentalDuration <= 0)
            {
                return BadRequest("Rental duration must be greater than 0.");
            }

            try
            {
                await _filmRepository.UpdateFilmRentalDurationAsync(id, rentalDuration);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/rentalrate/{id}")]
        public async Task<ActionResult> UpdateFilmRentalRate(int id, [FromBody] decimal rentalRate)
        {
            if (rentalRate <= 0)
            {
                return BadRequest("Rental rate must be greater than 0.");
            }

            try
            {
                await _filmRepository.UpdateFilmRentalRateAsync(id, rentalRate);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // [Authorize(Roles = "admin,clerk")]
        /* [HttpPut("update/rating/{id}")]
         public async Task<ActionResult> UpdateFilmRating(int id, [FromBody] int rating)
         {
             if (rating < 1 || rating > 10)
             {
                 return BadRequest("Rating must be between 1 and 10.");
             }

             try
             {
                 await _filmRepository.UpdateFilmRatingAsync(id, rating);
                 return NoContent();
             }
             catch (Exception ex)
             {
                 return StatusCode(500, $"Internal server error: {ex.Message}");
             }
         }
        */



        [HttpPut("update/rating/{id:int}")]
        public async Task<ActionResult> UpdateFilmRating(int id, [FromBody] int rating)
        {
            // Validate input range
            if (rating < 1 || rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            // Map 1–5 to MPAA rating strings
            string mapped = rating switch
            {
                1 => "G",
                2 => "PG",
                3 => "PG-13",
                4 => "R",
                5 => "NC-17",
                _ => "G" // unreachable due to range check, just a fallback
            };

            try
            {
                var updated = await _filmRepository.UpdateFilmRatingAsync(id, mapped); // repo expects string
                if (!updated)
                {
                    return NotFound($"Film with id {id} not found.");
                }

                return NoContent(); // or: return Ok(new { id, rating = mapped });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }




        //  [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/language/{id}")]
        public async Task<ActionResult> UpdateFilmLanguage(int id, [FromBody] string languageName)
        {
            if (string.IsNullOrWhiteSpace(languageName))
            {
                return BadRequest("Language is required.");
            }

            try
            {
                await _filmRepository.UpdateFilmLanguageAsync(id, languageName);
                return Ok(new { message = $"Film language updated to '{languageName}'." });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        //  [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/category/{id}")]
        public async Task<ActionResult> UpdateFilmCategory(int id, [FromBody] string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return BadRequest("Category is required.");
            }

            try
            {
                await _filmRepository.UpdateFilmCategoryAsync(id, categoryName);
                return Ok(new { message = $"Film category updated to '{categoryName}'." });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


    }
}
