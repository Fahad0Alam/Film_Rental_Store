using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;

namespace Film_FilmRentalStore_Main.Repositories.InventoryR
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public InventoryRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddInventoryAsync(Inventory invDto)
        {
            var inventory = _mapper.Map<Inventory>(invDto);
            await _context.Inventories.AddAsync(inventory);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<InventoryOneDTO>> GetAllFilmsInventoryAsync()
        {
            try
            {
                var inventories = await _context.Inventories
                    .GroupBy(i => i.Film.Title)
                    .Select(g => new InventoryOneDTO
                    {
                        FilmTitle = g.Key,
                        Copies = g.Count()
                    })
                    .ToListAsync();
                return inventories;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Error retrieving all films inventory", ex);
            }
        }


        public async Task<IEnumerable<InventoryOneDTO>> GetFilmsInventoryByStoreIdAsync(int storeId)
        {
            try
            {
                var inventories = await _context.Inventories
                    .Where(i => i.StoreId == storeId)
                    .GroupBy(i => i.Film.Title)
                    .Select(g => new InventoryOneDTO
                    {
                        FilmTitle = g.Key,
                        Copies = g.Count()
                    })
                    .ToListAsync();
                return inventories;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception($"Error retrieving inventory for store ID {storeId}", ex);
            }
        }


        public async Task<IEnumerable<InventoryDTO>> GetFilmInventoryInAllStoresAsync(int filmId)
        {
            try
            {
                var inventories = await _context.Inventories
                    .Where(i => i.FilmId == filmId)
                    .GroupBy(i => i.Store.Address.City.City1)
                    .Select(g => new InventoryDTO
                    {
                        StoreAddress = g.Key,
                        Copies = g.Count()
                    })
                    .ToListAsync();
                return inventories;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception($"Error retrieving inventory for film ID {filmId}", ex);
            }
        }


        public async Task<List<InventoryDTO>> GetFilmInventoryInStoreAsync(int filmId, int storeId)
        {
            try
            {
                var inventories = await _context.Inventories
                    .Where(i => i.FilmId == filmId && i.StoreId == storeId)
                    .Select(i => new InventoryDTO
                    {
                        StoreAddress = i.Store.Address.City.City1,
                        Copies = 1 // Each record represents one copy
                    })
                    .ToListAsync();
                return inventories;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception($"Error retrieving inventory for film ID {filmId} in store ID {storeId}", ex);
            }
        }
    }

}

