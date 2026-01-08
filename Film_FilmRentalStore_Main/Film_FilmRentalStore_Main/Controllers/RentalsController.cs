
//Rental Controller 


using Film_FilmRentalStore_Main.DTO;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.RentalR;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace FilmRentalStoreProject.Controllers
{
    //[Authorize(Roles = "admin,user")]
    [Route("api/[controller]")]
    [ApiController]
    public class RentalController : ControllerBase
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IValidator<RentalDTO> _rentalValidator;
        private readonly FilmRentalStoreDatabaseContext _context;

        public RentalController(IRentalRepository rentalRepository, IValidator<RentalDTO> rentalValidator, FilmRentalStoreDatabaseContext context)
        {
            _rentalRepository = rentalRepository;
            _rentalValidator = rentalValidator;
            _context = context;
        }

        //[Authorize(Roles = "admin,clerk,user")]
        //[HttpGet]
        //public async Task<IActionResult> GetAllRentals()
        //{
        //    try
        //    {
        //        var rentals = await _rentalRepository.GetAllRentalsAsync();
        //        return Ok(rentals);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error: {ex.Message}");
        //    }
        //}

        //[Authorize(Roles = "admin,clerk,user")]
        [HttpPost("add")]
        public async Task<IActionResult> AddRentalAsync([FromBody] RentalDTO rentalDto)
        {
            Console.WriteLine($"Received RentalDTO: {JsonConvert.SerializeObject(rentalDto)}");

            // Validate input using FluentValidation
            ValidationResult validationResult = await _rentalValidator.ValidateAsync(rentalDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            try
            {
                // Check if Customer exists
                var customerExists = await _context.Customers.AnyAsync(c => c.CustomerId == rentalDto.CustomerId);
                if (!customerExists)
                {
                    return NotFound(new { message = $"Customer with ID {rentalDto.CustomerId} does not exist." });
                }

                // Check if Staff exists
                var staffExists = await _context.Staff.AnyAsync(s => s.StaffId == rentalDto.StaffId);
                if (!staffExists)
                {
                    return NotFound(new { message = $"Staff with ID {rentalDto.StaffId} does not exist." });
                }

                // Proceed with adding the rental
                await _rentalRepository.AddRentalAsync(rentalDto);
                return Ok(new { message = "Record created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }


        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("customer/{id}")]
        public async Task<ActionResult<IEnumerable<RentalDTO>>> GetRentalsByCustomerIdAsync(int id)
        {
            var rentals = await _rentalRepository.GetRentalsByCustomerIdAsync(id);
            if (rentals == null || !rentals.Any())
                throw new KeyNotFoundException("Customer not found.");
            return Ok(rentals);
        }

        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("toptenfilms")]
        public async Task<ActionResult<IEnumerable<RentalDTO>>> GetTopTenMostRentedFilmsAsync()
        {
            var rentals = await _rentalRepository.GetTopTenMostRentedFilmsAsync();
            return Ok(rentals);
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("toptenfilms/store/{id}")]
        public async Task<ActionResult<IEnumerable<RentalDTO>>> GetTopTenMostRentedFilmsByStoreIdAsync(int id)
        {
            var rentals = await _rentalRepository.GetTopTenMostRentedFilmsByStoreIdAsync(id);
            if (rentals == null || !rentals.Any())
                throw new KeyNotFoundException("Store not found.");
            return Ok(rentals);
        }

        //  [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("due/store/{id}")]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetCustomersWithOverdueRentalsByStoreId(int id)
        {
            //try
            //{
            //    var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

            //    if (customers == null || !customers.Any())
            //    {
            //        return NotFound(new { message = $"No customers with due rentals found for store ID {id}." });
            //    }

            //    return Ok(customers);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new { message = $"{ex.Message}" });
            //}
            var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

            if (customers == null || !customers.Any())
            {
                throw new KeyNotFoundException("No customers with due rentals found for store ID.");
            }

            return Ok(customers);
        }

        ////[Authorize(Roles = "admin,clerk,user")]
        [HttpPut("update/returndate/{id}")]
        public async Task<IActionResult> UpdateRentalReturnDateAsync(int id, [FromBody] DateTime returnDate)
        {
            var rental = await _rentalRepository.GetRentalsByCustomerIdAsync(id);
            if (rental == null || !rental.Any())
                throw new KeyNotFoundException("Film not found");
            else
            {
                await _rentalRepository.UpdateRentalReturnDateAsync(id, returnDate);
                return Ok("Return date updated successfully.");
            }

            }
        }
    }




        //[HttpGet("customers/avg-films")]
        //public async Task<ActionResult<IEnumerable<CustomerAvgFilmsDTO>>> GetCustomerAverageFilms(CancellationToken ct)
        //{
        //       var data = await _customerRepo.GetCustomerAverageFilmsAsync(ct);
        //    return Ok(data);
        //}

    
































































//using Film_FilmRentalStore_Main.DTO;
//using Film_FilmRentalStore_Main.DTOs;
//using Film_FilmRentalStore_Main.Models;
//using Film_FilmRentalStore_Main.Repositories.RentalR;
//using FluentValidation;
//using FluentValidation.Results;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Newtonsoft.Json;

//namespace FilmRentalStoreProject.Controllers
//{
//    //[Authorize(Roles = "admin,user")]
//    [Route("api/[controller]")]
//    [ApiController]
//    public class RentalController : ControllerBase
//    {
//        private readonly IRentalRepository _rentalRepository;
//        private readonly IValidator<RentalDTO> _rentalValidator;
//        private readonly FilmRentalStoreDatabaseContext _context;

//        public RentalController(IRentalRepository rentalRepository, IValidator<RentalDTO> rentalValidator, FilmRentalStoreDatabaseContext context)
//        {
//            _rentalRepository = rentalRepository;
//            _rentalValidator = rentalValidator;
//            _context = context;
//        }

//        //[Authorize(Roles = "admin,clerk,user")]
//        //[HttpGet]
//        //public async Task<IActionResult> GetAllRentals()
//        //{
//        //    try
//        //    {
//        //        var rentals = await _rentalRepository.GetAllRentalsAsync();
//        //        return Ok(rentals);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(500, $"Error: {ex.Message}");
//        //    }
//        //}

//        //[Authorize(Roles = "admin,clerk,user")]
//        [HttpPost("add")]
//        public async Task<IActionResult> AddRentalAsync([FromBody] RentalDTO rentalDto)
//        {
//            Console.WriteLine($"Received RentalDTO: {JsonConvert.SerializeObject(rentalDto)}");

//            // Validate input using FluentValidation
//            ValidationResult validationResult = await _rentalValidator.ValidateAsync(rentalDto);
//            if (!validationResult.IsValid)
//            {
//                return BadRequest(validationResult.Errors);
//            }

//            return rental;
//        }

//        // PUT: api/Rentals/5
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPut("{id}")]
//        public async Task<IActionResult> PutRental(int id, Rental rental)
//        {
//            if (id != rental.RentalId)
//            {
//                return BadRequest();
//            }

//            _context.Entry(rental).State = EntityState.Modified;

//            try
//            {
//                // Check if Customer exists
//                var customerExists = await _context.Customers.AnyAsync(c => c.CustomerId == rentalDto.CustomerId);
//                if (!customerExists)
//                {
//                    return NotFound(new { message = $"Customer with ID {rentalDto.CustomerId} does not exist." });
//                }

//                // Check if Staff exists
//                var staffExists = await _context.Staff.AnyAsync(s => s.StaffId == rentalDto.StaffId);
//                if (!staffExists)
//                {
//                    return NotFound(new { message = $"Staff with ID {rentalDto.StaffId} does not exist." });
//                }

//                // Proceed with adding the rental
//                await _rentalRepository.AddRentalAsync(rentalDto);
//                return Ok(new { message = "Record created successfully." });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }


//        //[Authorize(Roles = "admin,clerk,user")]
//        [HttpGet("customer/{id}")]
//        public async Task<ActionResult<IEnumerable<RentalDTO>>> GetRentalsByCustomerIdAsync(int id)
//        {
//            var rentals = await _rentalRepository.GetRentalsByCustomerIdAsync(id);
//            return Ok(rentals);
//        }

//        //[Authorize(Roles = "admin,clerk,user")]
//        [HttpGet("toptenfilms")]
//        public async Task<ActionResult<IEnumerable<RentalDTO>>> GetTopTenMostRentedFilmsAsync()
//        {
//            var rentals = await _rentalRepository.GetTopTenMostRentedFilmsAsync();
//            return Ok(rentals);
//        }

//        // [Authorize(Roles = "admin,clerk,user")]
//        [HttpGet("toptenfilms/store/{id}")]
//        public async Task<ActionResult<IEnumerable<RentalDTO>>> GetTopTenMostRentedFilmsByStoreIdAsync(int id)
//        {
//            var rentals = await _rentalRepository.GetTopTenMostRentedFilmsByStoreIdAsync(id);
//            return Ok(rentals);
//        }

//        //  [Authorize(Roles = "admin,clerk,user")]
//        [HttpGet("api/Rental/customer/morethan20days")]
//        //getcustomers with gap 20 days
//        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetCustomersKeptRentalMoreThan20Days()
//        {

//            var customers = await _rentalRepository.GetCustomersKeptRentalMoreThan20Days();

//            if (customers == null || !customers.Any())
//            {
//                return NotFound(new { message = $"No such customers found with more than 20 days gap ." });
//            }

//            return Ok(customers);
//        }


//        [HttpGet("due/store/{id}")]
//        public async Task<ActionResult<IEnumerable<CustomerDTO>>>  GetCustomersWithOverdueRentalsByStoreId(int id)
//        {
//            //try
//            //{
//            //    var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

//            //    if (customers == null || !customers.Any())
//            //    {
//            //        return NotFound(new { message = $"No customers with due rentals found for store ID {id}." });
//            //    }

//            //    return Ok(customers);
//            //}
//            //catch (Exception ex)
//            //{
//            //    return StatusCode(500, new { message = $"{ex.Message}" });
//            //}
//            var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

//            if (customers == null || !customers.Any())
//            {
//                return NotFound(new { message = $"No customers with due rentals found for store ID {id}." });
//            }

//            return Ok(customers);
//        }
//        //(int id)
//        //{
//            //try
//            //{
//            //    var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

//            //    if (customers == null || !customers.Any())
//            //    {
//            //        return NotFound(new { message = $"No customers with due rentals found for store ID {id}." });
//            //    }

//            //    return Ok(customers);
//            //}
//            //catch (Exception ex)
//            //{
//            //    return StatusCode(500, new { message = $"{ex.Message}" });
//            //}
//        //    var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

//        //    if (customers == null || !customers.Any())
//        //    {
//        //        return NotFound(new { message = $"No customers with due rentals found for store ID {id}." });
//        //    }

//        //    return Ok(customers);
//        //}












//        ////[Authorize(Roles = "admin,clerk,user")]
//        [HttpPut("update/returndate/{id}")]
//        public async Task<IActionResult> UpdateRentalReturnDateAsync(int id, [FromBody] DateTime returnDate)
//        {
//            try
//            {
//                await _rentalRepository.UpdateRentalReturnDateAsync(id, returnDate);
//                return Ok("Return date updated successfully.");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }
//        }
//    }
//}









////try
//            //{
//            //    var customers = await _rentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(id);

//            //    if (customers == null || !customers.Any())
//            //    {
//            //        return NotFound(new { message = $"No customers with due rentals found for store ID {id}." });
//            //    }

//            //    return Ok(customers);
//            //}
//            //catch (Exception ex)
//            //{
//            //    return StatusCode(500, new { message = $"{ex.Message}" });
//            //}


























































////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Threading.Tasks;
////using Microsoft.AspNetCore.Http;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.EntityFrameworkCore;
////using Film_FilmRentalStore_Main.Models;

////namespace Film_FilmRentalStore_Main.Controllers
////{
////    [Route("api/[controller]")]
////    [ApiController]
////    public class RentalsController : ControllerBase
////    {
////        private readonly FilmRentalStoreDatabaseContext _context;

////        public RentalsController(FilmRentalStoreDatabaseContext context)
////        {
////            _context = context;
////        }

////        // GET: api/Rentals
////        [HttpGet]
////        public async Task<ActionResult<IEnumerable<Rental>>> GetRentals()
////        {
////            return await _context.Rentals.ToListAsync();
////        }

////        // GET: api/Rentals/5
////        [HttpGet("{id}")]
////        public async Task<ActionResult<Rental>> GetRental(int id)
////        {
////            var rental = await _context.Rentals.FindAsync(id);

////            if (rental == null)
////            {
////                return NotFound();
////            }

////            return rental;
////        }

////        // PUT: api/Rentals/5
////        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
////        [HttpPut("{id}")]
////        public async Task<IActionResult> PutRental(int id, Rental rental)
////        {
////            if (id != rental.RentalId)
////            {
////                return BadRequest();
////            }

////            _context.Entry(rental).State = EntityState.Modified;

////            try
////            {
////                await _context.SaveChangesAsync();
////            }
////            catch (DbUpdateConcurrencyException)
////            {
////                if (!RentalExists(id))
////                {
////                    return NotFound();
////                }
////                else
////                {
////                    throw;
////                }
////            }

////            return NoContent();
////        }

////        // POST: api/Rentals
////        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
////        [HttpPost]
////        public async Task<ActionResult<Rental>> PostRental(Rental rental)
////        {
////            _context.Rentals.Add(rental);
////            await _context.SaveChangesAsync();

////            return CreatedAtAction("GetRental", new { id = rental.RentalId }, rental);
////        }

////        // DELETE: api/Rentals/5
////        [HttpDelete("{id}")]
////        public async Task<IActionResult> DeleteRental(int id)
////        {
////            var rental = await _context.Rentals.FindAsync(id);
////            if (rental == null)
////            {
////                return NotFound();
////            }

////            _context.Rentals.Remove(rental);
////            await _context.SaveChangesAsync();

////            return NoContent();
////        }

////        private bool RentalExists(int id)
////        {
////            return _context.Rentals.Any(e => e.RentalId == id);
////        }
////    }
////}
