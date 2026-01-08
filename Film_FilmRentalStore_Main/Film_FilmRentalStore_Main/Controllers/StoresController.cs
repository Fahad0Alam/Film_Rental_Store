using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.StoreR;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Film_FilmRentalStore_Main.Validation;

namespace Film_FilmRentalStore_Main.Controllers
{
    //[Authorize(Roles = "admin,clerk")]
    [Route("api/[controller]")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        private readonly IStoreRepository _storeRepository;
        private readonly IMapper _mapper;

        public StoreController(IStoreRepository storeRepository, IMapper mapper)
        {
            _storeRepository = storeRepository;
            _mapper = mapper;
        }

     //   [Authorize(Roles = "admin,clerk")]
        [HttpGet]
        public async Task<IActionResult> GetAllStores()
        {
            try
            {
                var stores = await _storeRepository.GetAllStoresAsync();
                return Ok(stores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

      //  [Authorize(Roles = "admin,clerk")]
        [HttpPost("post")]
        public async Task<IActionResult> AddStore([FromBody] StoreDTO storeDto)
        {
            if (storeDto == null)
            {
                return BadRequest("Store data is null");
            }

            var result = await _storeRepository.AddStoreAsync(storeDto);
            return Ok(result);
        }


      //  [Authorize(Roles = "admin,clerk")]
        [HttpPut("{storeId}/address/{addressId}")]
        public async Task<IActionResult> AssignAddressToStore(int storeId, int addressId)
        {
            try
            {
                await _storeRepository.AssignAddressToStoreAsync(storeId, addressId);
                return Ok("Address Assigned to Store Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

     //   [Authorize(Roles = "admin,clerk")]
        [HttpGet("city/{city}")]
        public async Task<IActionResult> GetStoresByCity(string city)
        {

                var stores = await _storeRepository.GetStoresByCityAsync(city);
                if (stores == null || !stores.Any())
                {
                throw new KeyNotFoundException("City not found!!!!! ");
                //return NotFound($"No stores found in city: {city}");
                }
                return Ok(stores);
            //    try
            //    {
            //        var stores = await _storeRepository.GetStoresByCityAsync(city);
            //        if (stores == null || !stores.Any())
            //        {
            //            return NotFound($"No stores found in city: {city}");
            //        }
            //        return Ok(stores);
            //    }
            //    catch (Exception ex)
            //    {
            //        return StatusCode(500, $"Internal server error: {ex.Message}");
            //    }
            
        }

     //   [Authorize(Roles = "admin,clerk")]
        [HttpGet("country/{country}")]
        public async Task<IActionResult> GetStoresByCountry(string country)
        {
            //try
            //{
            //    var stores = await _storeRepository.GetStoresByCountryAsync(country);
            //    if (stores == null || !stores.Any())
            //    {
            //        return NotFound($"No stores found in country: {country}");
            //    }
            //    return Ok(stores);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
            //}

                var stores = await _storeRepository.GetStoresByCountryAsync(country);
                if (stores == null || !stores.Any())
                {
                throw new KeyNotFoundException("country not found!!!!");
                }
                return Ok(stores);





            
        }

      //  [Authorize(Roles = "admin,clerk")]
        [HttpGet("phone/{phone}")]
        public async Task<ActionResult<StoreDTO>> GetStoreByPhone(string phone)
        {
            //try
            //{
            //    var store = await _storeRepository.GetStoreByPhoneAsync(phone);
            //    return Ok(store);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
            //}


            if (phone.Length != 10)
            {
                return BadRequest("Enter 10 digit phone no.");
            }
            var store = await _storeRepository.GetStoreByPhoneAsync(phone);

            if (store == null || !store.Any())
            {
                throw new KeyNotFoundException("Phone not found!!!!");
            }
            return Ok(store);
        }

     //   [Authorize(Roles = "admin,clerk")]
        [HttpPut("update/phone/{storeId}")]
        public async Task<IActionResult> UpdateStorePhone(int storeId, [FromBody] string phone)
        {
            try
            {
                await _storeRepository.UpdateStorePhoneAsync(storeId, phone);
                return Ok("Store Phone Updated Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

     //   [Authorize(Roles = "admin,clerk")]
        [HttpPut("{storeId}/manager/{managerId}")]
        public async Task<IActionResult> AssignManagerToStore(int storeId, int managerId)
        {
            try
            {
                await _storeRepository.AssignManagerToStoreAsync(storeId, managerId);
                return Ok("Manager Assigned to Store Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

      //  [Authorize(Roles = "admin,clerk")]
        [HttpGet("{storeId}/staff")]
        public async Task<ActionResult<IEnumerable<StaffDTO>>> GetStaffByStore(int storeId)
        {
            //try
        //{
            //    var staff = await _storeRepository.GetStaffByStoreAsync(storeId);
            //    return Ok(staff);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
            //}

            var staff = await _storeRepository.GetStaffByStoreAsync(storeId);
            if (staff == null || !staff.Any())
            {
                throw new KeyNotFoundException("Staff not found at this Store");
            }
            return Ok(staff);
        }

        //  [Authorize(Roles = "admin,clerk")]
       
        //    try
        //    {
            //        var customers = await _storeRepository.GetCustomersByStoreAsync(storeId);
            //        return Ok(customers);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

      //  [Authorize(Roles = "admin,clerk")]
        [HttpGet("{storeId}/customers")]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetCustomersByStore(int storeId)
        {
                var customers = await _storeRepository.GetCustomersByStoreAsync(storeId);
            if (customers == null || !customers.Any())
            {
                throw new KeyNotFoundException("Customer not found");
            }
            return Ok(customers);
        }

      //  [Authorize(Roles = "admin,clerk")]
        [HttpGet("{storeId}/manager")]
        public async Task<ActionResult<StaffDTO>> GetManagerByStore(int storeId)
        {
            var manager = await _storeRepository.GetManagerByStoreAsync(storeId);
            if (manager == null)
            {
                throw new KeyNotFoundException("Manager not found");
            }
            return Ok(manager);
            // try
            //{
            //    var manager = await _storeRepository.GetManagerByStoreAsync(storeId);
            //    return Ok(manager);
            //}
            //catch (Exception ex)
        //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
        //}
        }


        // [Authorize(Roles = "admin,clerk")]
        [HttpGet("managers details and store")]
        [ProducesResponseType(typeof(IEnumerable<StoreManagerDetailDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<StoreManagerDetailDTO>>> GetAllStoreManagers()
        {

                var result = await _storeRepository.GetAllStoreManagersAsync();

                if (result == null || !result.Any())
                throw new KeyNotFoundException("Record not found");

                return Ok(result);


            //try
            //{
            //    var result = await _storeRepository.GetAllStoreManagersAsync();

            //    if (result == null || !result.Any())
            //        return NotFound("No manager/store details found.");

            //    return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Internal server error: {ex.Message}");
            //}
        }



    }
}
