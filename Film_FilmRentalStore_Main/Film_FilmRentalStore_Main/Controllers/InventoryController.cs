using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.InventoryR;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.InventoryR;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Film_FilmRentalStore_Main.Controllers
{
    //[Authorize(Roles = "admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<InvDTO> _validator;

        public InventoryController(IInventoryRepository inventoryRepository, IMapper mapper, IValidator<InvDTO> validator)
        {
            _inventoryRepository = inventoryRepository;
            _mapper = mapper;
            _validator = validator;
        }

       // [Authorize(Roles = "admin,clerk")]
        [HttpPost("add")]
        public async Task<IActionResult> AddInventory([FromBody] InvDTO invDto)
        {
            var validationResult = await _validator.ValidateAsync(invDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            try
            {
                var inventory = _mapper.Map<Inventory>(invDto);
                await _inventoryRepository.AddInventoryAsync(inventory);
                return Ok("Record Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

       // [Authorize(Roles = "admin,clerk")]
        [HttpGet("films")]
        public async Task<IActionResult> GetAllFilmsInventory()
        {
            
                var inventories = await _inventoryRepository.GetAllFilmsInventoryAsync();
            if (inventories == null || !inventories.Any())
            {
                throw new KeyNotFoundException("Film not found");
            }
            return Ok(inventories);
            //try
            //{
            //    var inventories = await _inventoryRepository.GetAllFilmsInventoryAsync();
            //    return Ok(inventories);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new { message = ex.Message });
            //}
        }

      //  [Authorize(Roles = "admin,clerk")]
        [HttpGet("store/{id}")]
        public async Task<IActionResult> GetFilmsInventoryByStoreId(int id)
        {
            
                var inventories = await _inventoryRepository.GetFilmsInventoryByStoreIdAsync(id);
            if (inventories == null || !inventories.Any())
            {
                throw new KeyNotFoundException("Film not found");
            }
            return Ok(inventories);

            //try
            //{
            //    var inventories = await _inventoryRepository.GetFilmsInventoryByStoreIdAsync(id);
            //    return Ok(inventories);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new { message = ex.Message });
            //}
        }

       // [Authorize(Roles = "admin,clerk")]
        [HttpGet("film/{id}")]
        public async Task<IActionResult> GetFilmInventoryInAllStores(int id)
        {
           
                var inventories = await _inventoryRepository.GetFilmInventoryInAllStoresAsync(id);
            if (inventories == null || !inventories.Any())
            {
                throw new KeyNotFoundException("Film not found");
            }
            return Ok(inventories);


            //try
            //{
            //    var inventories = await _inventoryRepository.GetFilmInventoryInAllStoresAsync(id);
            //    return Ok(inventories);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new { message = ex.Message });
            //}
        }

       // [Authorize(Roles = "admin,clerk")]
        [HttpGet("film/{filmId}/store/{storeId}")]
        public async Task<IActionResult> GetFilmInventoryInStore(int filmId, int storeId)
        {
            try
            {
                var inventories = await _inventoryRepository.GetFilmInventoryInStoreAsync(filmId, storeId);

                if (inventories == null || !inventories.Any())
                {
                throw new KeyNotFoundException("This film is not available in the specified store.");
                }

                return Ok(inventories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

            //try
            //{
            //    var inventories = await _inventoryRepository.GetFilmInventoryInStoreAsync(filmId, storeId);

            //    if (inventories == null || !inventories.Any())
            //    {
            //        return NotFound(new { message = "This film is not available in the specified store." });
            //    }

            //    return Ok(inventories);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new { message = ex.Message });
            //}
    }
}



    

































//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using AutoMapper;
//using Film_FilmRentalStore_Main.DTOs;
//using Film_FilmRentalStore_Main.Models;
//using Film_FilmRentalStore_Main.Repositories.InventoryR;
//using FluentValidation;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Film_FilmRentalStore_Main.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class InventoryController : ControllerBase
//    {

//        private readonly IInventoryRepository _inventoryRepository;
//        private readonly IMapper _mapper;
//        private readonly IValidator<InvDTO> _validator;

//        public InventoryController(IInventoryRepository inventoryRepository, IMapper mapper, IValidator<InvDTO> validator)
//        {
//            _inventoryRepository = inventoryRepository;
//            _mapper = mapper;
//            _validator = validator;
//        }

//      //  [Authorize(Roles = "admin,clerk")]
//        [HttpPost("add")]
//        public async Task<IActionResult> AddInventory([FromBody] InvDTO invDto)
//        {
//            var validationResult = await _validator.ValidateAsync(invDto);
//            if (!validationResult.IsValid)
//            {
//                return BadRequest(validationResult.Errors);
//            }
//            try
//            {
//                var inventory = _mapper.Map<Inventory>(invDto);
//                await _inventoryRepository.AddInventoryAsync(inventory);
//                return Ok("Record Created Successfully");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }
//        }

//      //  [Authorize(Roles = "admin,clerk")]
//        [HttpGet("films")]
//        public async Task<IActionResult> GetAllFilmsInventory()
//        {
//            try
//            {
//                var inventories = await _inventoryRepository.GetAllFilmsInventoryAsync();
//                return Ok(inventories);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }

//     //   [Authorize(Roles = "admin,clerk")]
//        [HttpGet("store/{id}")]
//        public async Task<IActionResult> GetFilmsInventoryByStoreId(int id)
//        {
//            try
//            {
//                var inventories = await _inventoryRepository.GetFilmsInventoryByStoreIdAsync(id);
//                return Ok(inventories);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }

//     //   [Authorize(Roles = "admin,clerk")]
//        [HttpGet("film/{id}")]
//        public async Task<IActionResult> GetFilmInventoryInAllStores(int id)
//        {
//            try
//            {
//                var inventories = await _inventoryRepository.GetFilmInventoryInAllStoresAsync(id);
//                return Ok(inventories);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }

//     //   [Authorize(Roles = "admin,clerk")]
//        [HttpGet("film/{filmId}/store/{storeId}")]
//        public async Task<IActionResult> GetFilmInventoryInStore(int filmId, int storeId)
//        {
//            try
//            {
//                var inventories = await _inventoryRepository.GetFilmInventoryInStoreAsync(filmId, storeId);

//                if (inventories == null || !inventories.Any())
//                {
//                    return NotFound(new { message = "This film is not available in the specified store." });
//                }

//                return Ok(inventories);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }






































//        //private readonly FilmRentalStoreDatabaseContext _context;

//        //public InventoryController(FilmRentalStoreDatabaseContext context)
//        //{
//        //    _context = context;
//        //}

//        //// GET: api/Inventories
//        //[HttpGet]
//        //public async Task<ActionResult<IEnumerable<Inventory>>> GetInventories()
//        //{
//        //    return await _context.Inventories.ToListAsync();
//        //}

//        //// GET: api/Inventories/5
//        //[HttpGet("{id}")]
//        //public async Task<ActionResult<Inventory>> GetInventory(int id)
//        //{
//        //    var inventory = await _context.Inventories.FindAsync(id);

//        //    if (inventory == null)
//        //    {
//        //        return NotFound();
//        //    }

//        //    return inventory;
//        //}

//        //// PUT: api/Inventories/5
//        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        //[HttpPut("{id}")]
//        //public async Task<IActionResult> PutInventory(int id, Inventory inventory)
//        //{
//        //    if (id != inventory.InventoryId)
//        //    {
//        //        return BadRequest();
//        //    }

//        //    _context.Entry(inventory).State = EntityState.Modified;

//        //    try
//        //    {
//        //        await _context.SaveChangesAsync();
//        //    }
//        //    catch (DbUpdateConcurrencyException)
//        //    {
//        //        if (!InventoryExists(id))
//        //        {
//        //            return NotFound();
//        //        }
//        //        else
//        //        {
//        //            throw;
//        //        }
//        //    }

//        //    return NoContent();
//        //}

//        //// POST: api/Inventories
//        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        //[HttpPost]
//        //public async Task<ActionResult<Inventory>> PostInventory(Inventory inventory)
//        //{
//        //    _context.Inventories.Add(inventory);
//        //    await _context.SaveChangesAsync();

//        //    return CreatedAtAction("GetInventory", new { id = inventory.InventoryId }, inventory);
//        //}

//        //// DELETE: api/Inventories/5
//        //[HttpDelete("{id}")]
//        //public async Task<IActionResult> DeleteInventory(int id)
//        //{
//        //    var inventory = await _context.Inventories.FindAsync(id);
//        //    if (inventory == null)
//        //    {
//        //        return NotFound();
//        //    }

//        //    _context.Inventories.Remove(inventory);
//        //    await _context.SaveChangesAsync();

//        //    return NoContent();
//        //}

//        //[HttpPost]


//        //private bool InventoryExists(int id)
//        //{
//        //    return _context.Inventories.Any(e => e.InventoryId == id);
//        //}
//    }
//}
