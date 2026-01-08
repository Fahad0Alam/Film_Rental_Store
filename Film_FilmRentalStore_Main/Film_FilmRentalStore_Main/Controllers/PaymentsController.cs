//Payment controller

using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Repositories.PaymentR;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmRentalStoreProject.Controllers
{
    //[Authorize(Roles = "admin,clerk")]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _repository;
        private readonly IValidator<PaymentDTO> _validator;

        public PaymentController(IPaymentRepository repository, IValidator<PaymentDTO> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        // [Authorize(Roles = "admin,clerk,user")]
        //[HttpGet]
        //public async Task<ActionResult<List<PaymentDTO>>> GetAllPayments()
        //{
        //    var payments = await _repository.GetAllPaymentsAsync();
        //    return Ok(payments);
        //}

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpPost("add")]
        public async Task<IActionResult> AddPayment([FromBody] PaymentDTO paymentDto)
        {
            var validationResult = await _validator.ValidateAsync(paymentDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            try
            {
                await _repository.AddPaymentAsync(paymentDto);
                return Ok("Payment added successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        ////  [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("revenue/datewise")]
        public async Task<IActionResult> GetRevenueDateWise()
        {
            try
            {
                var revenue = await _repository.GetRevenueDateWiseAsync();
                return Ok(revenue);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here as needed
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        // [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("revenue/datewise/{storeId}")]
        public async Task<IActionResult> GetRevenueDateWiseByStore(int storeId)
        {

                var revenue = await _repository.GetRevenueDateWiseByStoreAsync(storeId);
            if (revenue == null || !revenue.Any())
                throw new KeyNotFoundException("Store not found.");
                return Ok(revenue);

            //catch (Exception ex)
            //{
            //    // Log the exception (ex) here as needed
            //    return StatusCode(500, "An error occurred while processing your request.");
            //}
            
        }

        //  [Authorize(Roles = "admin,clerk,user")]
        // GET: /api/payment/revenue/filmwise
        [HttpGet("revenue/filmwise")]
        public async Task<IActionResult> GetRevenueFilmWise()
        {
            try
            {
                var revenue = await _repository.GetRevenueFilmWiseAsync();
                return Ok(revenue);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //  [Authorize(Roles = "admin,clerk,user")]
        // GET: /api/payment/revenue/film/{id}
        /*  [HttpGet("revenue/film/{id}")]
          public async Task<IActionResult> GetRevenueByFilm(int id)
          {
              try
              {
                  var revenue = await _repository.GetRevenueByFilmAsync(id);
                  return Ok(revenue);
              }
              catch (Exception ex)
              {
                  return StatusCode(500, ex.Message);
              }
          }

         */



        [HttpGet("revenue/film/{id}")]
        public async Task<IActionResult> GetRevenueByFilm(int id)
        {


            var revenue = await _repository.GetRevenueByFilmAsync(id);

            if (revenue == null)
                throw new KeyNotFoundException("Film  not found");

            return Ok(revenue);
        }




        // [Authorize(Roles = "admin,clerk,user")]
        // GET: /api/payment/revenue/films/store/{id}
        [HttpGet("revenue/films/store/{id}")]
        public async Task<IActionResult> GetRevenueByStoreFilms(int id)
        {

                var revenue = await _repository.GetRevenueByStoreFilmsAsync(id);
            if (revenue == null || !revenue.Any())
                throw new KeyNotFoundException("Store not found.");
                return Ok(revenue);
            

            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}

        }
    }
}
































//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Film_FilmRentalStore_Main.Models;

//namespace Film_FilmRentalStore_Main.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PaymentsController : ControllerBase
//    {
//        private readonly FilmRentalStoreDatabaseContext _context;

//        public PaymentsController(FilmRentalStoreDatabaseContext context)
//        {
//            _context = context;
//        }

//        // GET: api/Payments
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
//        {
//            return await _context.Payments.ToListAsync();
//        }

//        // GET: api/Payments/5
//        [HttpGet("{id}")]
//        public async Task<ActionResult<Payment>> GetPayment(int id)
//        {
//            var payment = await _context.Payments.FindAsync(id);

//            if (payment == null)
//            {
//                return NotFound();
//            }

//            return payment;
//        }

//        // PUT: api/Payments/5
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPut("{id}")]
//        public async Task<IActionResult> PutPayment(int id, Payment payment)
//        {
//            if (id != payment.PaymentId)
//            {
//                return BadRequest();
//            }

//            _context.Entry(payment).State = EntityState.Modified;

//            try
//            {
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                if (!PaymentExists(id))
//                {
//                    return NotFound();
//                }
//                else
//                {
//                    throw;
//                }
//            }

//            return NoContent();
//        }

//        // POST: api/Payments
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPost]
//        public async Task<ActionResult<Payment>> PostPayment(Payment payment)
//        {
//            _context.Payments.Add(payment);
//            await _context.SaveChangesAsync();

//            return CreatedAtAction("GetPayment", new { id = payment.PaymentId }, payment);
//        }

//        // DELETE: api/Payments/5
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeletePayment(int id)
//        {
//            var payment = await _context.Payments.FindAsync(id);
//            if (payment == null)
//            {
//                return NotFound();
//            }

//            _context.Payments.Remove(payment);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }

//        private bool PaymentExists(int id)
//        {
//            return _context.Payments.Any(e => e.PaymentId == id);
//        }
//    }
//}



