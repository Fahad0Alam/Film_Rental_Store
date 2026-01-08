using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks;
using AutoMapper;
using BCrypt.Net;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.CustomerR;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
















namespace Film_FilmRentalStore_Main.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IValidator<CustomerDTO> _validator;
        private readonly IMapper _mapper;

        public CustomerController(ICustomerRepository repository, IValidator<CustomerDTO> validator, IMapper mapper)
        {
            _customerRepository = repository;
            _validator = validator;
            _mapper = mapper;
        }

        //[Authorize(Roles = "admin,clerk")]
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            
                var customers = await _customerRepository.GetAllCustomers();
                return Ok(customers);
            
            
        }


        

        //[Authorize(Roles = "admin,clerk")]
        // http post 


        


        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("lastname/{ln}")]
        public async Task<IActionResult> GetCustomersByLastName(string ln)
        {
            //try
            //{
            //var result = await _customerRepository.GetCustomersByLastName(ln);
            //if (result == null || !result.Any())

            //    return NotFound(new { message = $"No customers found with last name: {ln}" });

            //return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}
                var result = await _customerRepository.GetCustomersByLastName(ln);
                if (result == null || !result.Any())
                 
                throw new KeyNotFoundException($"No customers found with the last name :{ln}");
                //return NotFound(new { message = $"No customers found with last name: {ln}" });

                return Ok(result);
           
        }

        //ADDCUSTOMER customer can't addd





        [Authorize(Roles = "admin,clerk,user")]
        [HttpGet("firstname/{fn}")]
        public async Task<IActionResult> GetCustomersByFirstName(string fn)
        {
            //try
            //{
            //var result = await _customerRepository.GetCustomersByFirstName(fn);
            //if (result == null || !result.Any() )
            //    return NotFound(new { message = $"No customers found with first name: {fn}" });

            //return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}

                var result = await _customerRepository.GetCustomersByFirstName(fn);
            if (result == null || !result.Any())
                throw new KeyNotFoundException($"No customers found with the first name :{fn}");
            //return NotFound(new { message = $"No customers found with first name: {fn}" });

                return Ok(result);
            
        }

        //[Authorize(Roles = "admin,clerk,user")]
        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetCustomerByEmail(string email)
        {
            //try
            //{
            //    if (!email.Contains('@'))
            //    {
            //        //return NotFound(new { message = $"Invalid Email Format : {email}" });
            //        throw new FluentValidation.ValidationException($"no customer found with email : {email}");
            //    }
            //    var result = await _customerRepository.GetCustomerByEmail(email);
            //    if (result == null)
            //        throw new KeyNotFoundException($"no customer found with email : {email}");
            //        //return NotFound(new { message = $"No customer found with email: {email}" });

            //    return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}


           
                if (!email.Contains('@'))
                {
                    //return NotFound(new { message = $"Invalid Email Format : {email}" });
                    throw new KeyNotFoundException($"Invalid email foramt : {email}");
                }
                var result = await _customerRepository.GetCustomerByEmail(email);
                if (result == null)
                    throw new KeyNotFoundException($"no customer found with email : {email}");
                //return NotFound(new { message = $"No customer found with email: {email}" });

                return Ok(result);


           
        }


        //[Authorize(Roles = "admin,clerk")]
        [HttpGet("city/{city}")]
        public async Task<IActionResult> GetCustomersByCity(string city)
        {
            //try
            //{
                var result = await _customerRepository.GetCustomersByCity(city);
                if (result == null || !result.Any())
                throw new KeyNotFoundException(" No customers found in the city");
                   // return NotFound(new { message = $"No customers found in city: {city}" });

                return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}
            
        }

        //get customers by country name
        [HttpGet("country/{country}")]
        public async Task<IActionResult> GetCustomersByCountry(string country)
        {
            //try
            //{
                var result = await _customerRepository.GetCustomersByCountry(country);
                if (result == null || !result.Any())
                throw new KeyNotFoundException(" No customers found in the city");
            //return NotFound(new { message = $"No customers found in country: {country}" });

                return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}
            
        }
        //get active active customers
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveCustomers()
        {
            //try
            //{
                var result = await _customerRepository.GetActiveCustomers();
                return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}
           
        }

        [HttpGet("inactive")]
        public async Task<IActionResult> GetInactiveCustomers()
        {
            //try
            //{
                var result = await _customerRepository.GetInactiveCustomers();
                return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}
            
        }

        // get phone no 
        [HttpGet("phone/{phone}")]
        public async Task<IActionResult> GetCustomerByPhone(string phone)
        {
            //try
            //{
            //var customer = await _customerRepository.GetCustomersByPhone(phone);
            //if (customer == null || !customer.Any())
            //{
            //    return NotFound("Customer not found");
            //}
            //return Ok(customer);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}

                var customer = await _customerRepository.GetCustomersByPhone(phone);
                if (customer == null || !customer.Any())
                {
                    return NotFound("Customer not found");
                }
                return Ok(customer);
            
        }

        //add the customers by using Post

        //[Authorize(Roles = "admin,clerk")]
        [HttpPost("post")]
        public async Task<IActionResult> AddCustomer([FromBody] CustomerDTO customerDto)
        {
            var validationResult = await _validator.ValidateAsync(customerDto);
            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
                //return BadRequest(validationResult.Errors);
            }

            try
            {
                // Map the DTO to the model
                var customer = _mapper.Map<Customer>(customerDto);

                // Hash the password before storing it
                //customer.Password = BCrypt.Net.BCrypt.HashPassword(customerDto.Password);

                await _customerRepository.AddCustomerAsync(customer);
                return Ok("Record Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //assign address
        //[Authorize(Roles = "admin,clerk")]
        [HttpPut("{id}/address")]
        public async Task<IActionResult> AssignAddressToCustomer(int id, [FromBody] int addressId)
        {
            //try
            //{
                var result = await _customerRepository.AssignAddressToCustomer(id, addressId);
                if (!result)
                    throw new KeyNotFoundException($"Customer with customer ID {id} with  address ID {addressId} not found.");


                    //return NotFound(new { message = $"Customer with customer ID {id} with  address ID {addressId} not found." });

                return Ok(new { message = "Address assigned successfully." });
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, ex.Message);
            //}
        }

        [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/fn/{id}")]
        public async Task<IActionResult> UpdateCustomerFirstName(int id, [FromBody] string firstName)
        {
            //var customerDto = new CustomerDTO { FirstName = firstName };
            //var validationResult = await _validator.ValidateAsync(customerDto, options => options.IncludeProperties(x => x.FirstName));
            //if (!validationResult.IsValid)
            //{
            //    return BadRequest(validationResult.Errors);
            //}

            try
            {
                var result = await _customerRepository.UpdateCustomerFirstName(id, firstName);
                return result == null ? NotFound() : Ok(result);
                    
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpPut("update/ln/{id}")]
        public async Task<IActionResult> UpdateCustomerLastName(int id, [FromBody] string lastName)
        {
            //var customerDto = new CustomerDTO { LastName = lastName };
            //var validationResult = await _validator.ValidateAsync(customerDto, options => options.IncludeProperties(x => x.LastName));
            //if (!validationResult.IsValid)
            //{
            //    return BadRequest(validationResult.Errors);
            //}

            try
            {
                var result = await _customerRepository.UpdateCustomerLastName(id, lastName);
                return result == null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/email/{id}")]
        public async Task<IActionResult> UpdateCustomerEmail(int id, [FromBody] string email)
        {
            //var customerDto = new CustomerDTO { Email = email };
            //var validationResult = await _validator.ValidateAsync(customerDto, options => options.IncludeProperties(x => x.Email));
            //if (!validationResult.IsValid)
            //{
            //    return BadRequest(validationResult.Errors);
            //}

            try
            {
                var result = await _customerRepository.UpdateCustomerEmail(id, email);
                return result== null? NotFound(): Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //[Authorize(Roles = "admin,clerk")]
        //[HttpPut("{id}/address")]
        //public async Task<IActionResult> AssignAddressToCustomer(int id, [FromBody] int addressId)
        //{
        //    try
        //    {
        //        var result = await _customerRepository.AssignAddressToCustomer(id, addressId);
        //        if (!result)
        //            return NotFound(new { message = $"Customer with ID {id} or address ID {addressId} not found." });

        //        return Ok(new { message = "Address assigned successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, ex.Message);
        //    }
        //}

        [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/store/{id}")]
        public async Task<IActionResult> AssignStoreToCustomer(int id, [FromBody] int storeId)
        {
            var customerDto = new CustomerDTO { StoreId = storeId };
            var validationResult = await _validator.ValidateAsync(customerDto, options => options.IncludeProperties(x => x.StoreId));
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            try
            {
                var result = await _customerRepository.AssignStoreToCustomer(id, storeId);
                return result == null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/phone/{id}")]
        public async Task<IActionResult> UpdateCustomerPhone(int id, [FromBody] string phone)
        {
            try

            {

                var result = await _customerRepository.UpdateCustomerPhone(id, phone);

                return result == null ? NotFound() : Ok(result);

            }

            catch (Exception ex)

            {

                return StatusCode(500, $"Error: {ex.Message}");

            }
        }











    }
}



/*working code 
 


[Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly FilmRentalStoreDatabaseContext _context;

        public CustomerController(FilmRentalStoreDatabaseContext context)
        {
            _context = context;
        }

        // GET: api/Customer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
        {
            return await _context.Customers.ToListAsync();
        }

        // GET: api/Customer/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return customer;
        }

        // PUT: api/Customer/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomer(int id, Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return BadRequest();
            }

            _context.Entry(customer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Customer
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Customer>> PostCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCustomer", new { id = customer.CustomerId }, customer);
        }

        // DELETE: api/Customer/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
 */