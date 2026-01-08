using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;

namespace Film_FilmRentalStore_Main.Repositories.InventoryR
{
    public interface IInventoryRepository
    {
        Task AddInventoryAsync(Inventory invDto);
        Task<IEnumerable<InventoryOneDTO>> GetAllFilmsInventoryAsync();
        Task<IEnumerable<InventoryOneDTO>> GetFilmsInventoryByStoreIdAsync(int storeId);
        Task<IEnumerable<InventoryDTO>> GetFilmInventoryInAllStoresAsync(int filmId);
        Task<List<InventoryDTO>> GetFilmInventoryInStoreAsync(int filmId, int storeId);

    }
}
