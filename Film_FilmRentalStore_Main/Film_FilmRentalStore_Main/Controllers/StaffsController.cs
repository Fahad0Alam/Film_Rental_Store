using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.StaffR;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;

namespace Film_FilmRentalStore_Main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IStaffRepository _repository;
        private readonly IValidator<StaffDTO> _validator;

        public StaffsController(IConfiguration configuration, IValidator<StaffDTO> validator, IStaffRepository repository)
        {
            _configuration = configuration;
            _validator = validator;
            _repository = repository;
        }

        [Authorize(Roles = "admin")]
        // POST: api/staff/post - Add new Staff object to DB
        [HttpPost("post")]
        public async Task<IActionResult> AddStaff([FromBody] StaffDTO dto)
        {

            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            //// Hash the password using SHA-1
            // using (var sha1 = SHA1.Create())
            // {
            //     var hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            //     dto.Password = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            // }

            var message = await _repository.AddStaffAsync(dto);

            // Publish event to Event Grid
            // await Helper.PublishToEventGrid(_configuration, dto);

            return Ok(message);

        }

        [Authorize(Roles = "admin")]
        // GET: api/staff
        [HttpGet]
        public async Task<IActionResult> GetAllStaff()
        {
            var staffList = await _repository.GetAllStaffAsync();
            if (staffList == null || !staffList.Any())
            {
                // Instead of returning NotFound, throwing an exception
                throw new KeyNotFoundException("No staff records found in the database.");
            }
            return Ok(staffList);
        }


        [Authorize(Roles = "admin")]
        // GET: api/staff/lastname/{ln} - Search Staff by last name
        [HttpGet("lastname/{ln}")]

        public async Task<IActionResult> GetByLastName(string ln)

        {

            var result = await _repository.GetByLastNameAsync(ln);
            if (result == null || !result.Any())
                throw new KeyNotFoundException($"No staff found with last name: {ln}");
            return Ok(result);
        }



        // GET: api/staff/firstname/{fn} - Search Staff by first name
        [Authorize(Roles = "admin")]
        [HttpGet("firstname/{fn}")]

        public async Task<IActionResult> GetByFirstName(string fn)

        {


            var result = await _repository.GetByFirstNameAsync(fn);
            if (result == null || !result.Any())
                throw new KeyNotFoundException($"No staff found with first name: {fn}");
            return Ok(result);

        }

        // GET: api/staff/email/{email} - Search Staff by email
        [Authorize(Roles = "admin")]
        [HttpGet("email/{email}")]

        public async Task<IActionResult> GetByEmail(string email)

        {


            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new FluentValidation.ValidationException(new[]
                {
            new FluentValidation.Results.ValidationFailure(nameof(email), $"Invalid Email format: {email}")
        });
            }
            var result = await _repository.GetByEmailAsync(email);
            return Ok(result);
        }

        // PUT: api/staff/{id}/address - Assign Address to a Staff

        [Authorize(Roles = "admin")]
        [HttpPut("{id}/address")]
        public async Task<IActionResult> AssignAddress(int id, [FromBody] int addressId)

        {
            var result = await _repository.AssignAddressAsync(id, addressId);


            if (!result)
                throw new KeyNotFoundException(
                    $"Staff with StaffId {id} and AddressId {addressId} not found.");
            return Ok(new { message = "Address assigned successfully." });


        }

        // GET: api/staff/city/{city} - Search Staff by City

        [Authorize(Roles = "admin")]
        [HttpGet("city/{city}")]
        public async Task<IActionResult> GetByCity(string city)

        {
            var result = await _repository.GetByCityAsync(city);

            if (result == null || !result.Any())
                throw new KeyNotFoundException($"No staff found in city: {city}");
            return Ok(result);
        }

        // GET: api/staff/country/{country} - Search Staff by Country

        [Authorize(Roles = "admin")]
        [HttpGet("country/{country}")]
        public async Task<IActionResult> GetByCountry(string country)
        {
            var result = await _repository.GetByCountryAsync(country);


            if (result == null || !result.Any())
                throw new KeyNotFoundException($"No staff found in country: {country}");
            return Ok(result);

        }

        // GET: api/staff/phone/{phone} - Search Staff by Phone number

        [Authorize(Roles = "admin")]
        [HttpGet("phone/{phone}")]
        public async Task<IActionResult> GetByPhone(string phone)

        {
            var result = await _repository.GetByPhoneAsync(phone);

            if (result == null)
                throw new KeyNotFoundException($"No staff found with phone number: {phone}");
            return Ok(result);

        }

        // PUT: api/staff/update/fn/{id} - Update first name of Staff

        [Authorize(Roles = "admin")]
        [HttpPut("update/fn/{id}")]
        public async Task<IActionResult> UpdateFirstName(int id, [FromBody] string fn)

        {
            var result = await _repository.UpdateFirstNameAsync(id, fn);

            if (result == null)
                throw new KeyNotFoundException($"Staff with ID {id} not found.");
            return Ok(result);


        }

        // PUT: api/staff/update/ln/{id} - Update last name of Staff

        [Authorize(Roles = "admin")]
        [HttpPut("update/ln/{id}")]
        public async Task<IActionResult> UpdateLastName(int id, [FromBody] string ln)
        {
            var result = await _repository.UpdateLastNameAsync(id, ln);

            if (result == null)
                throw new KeyNotFoundException($"Staff with ID {id} not found.");
            return Ok(result);

        }

        // PUT: api/staff/update/email/{id} - Update email of Staff

        [Authorize(Roles = "admin")]
        [HttpPut("update/email/{id}")]
        public async Task<IActionResult> UpdateEmail(int id, [FromBody] string email)
        {
            var result = await _repository.UpdateEmailAsync(id, email);

            if (result == null)
                throw new KeyNotFoundException($"Staff with ID {id} not found.");
            return Ok(result);
        }

        // PUT: api/staff/update/store/{id} - Assign Store to a Staff

        [Authorize(Roles = "admin")]
        [HttpPut("update/store/{id}")]
        public async Task<IActionResult> UpdateStore(int id, [FromBody] int storeId)
        {

            var result = await _repository.UpdateStoreAsync(id, storeId);

            if (result == null)
                throw new KeyNotFoundException($"Staff with ID {id} not found.");

            return Ok(result);
        }
        // PUT: api/staff/update/phone/{id} - Update phone number of Staff

        [Authorize(Roles = "admin")]
        [HttpPut("update/phone/{id}")]
        public async Task<IActionResult> UpdatePhone(int id, [FromBody] string phone)
        {
            var result = await _repository.UpdatePhoneAsync(id, phone);

            if (result == null)
                throw new KeyNotFoundException($"Staff with ID {id} not found.");
            return Ok(result);

        }
    }
}
