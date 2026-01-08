using Film_FilmRentalStore_Main.DTOs;

namespace Film_FilmRentalStore_Main.Repositories.StoreR
{
    public interface IStoreRepository
    {
        Task<IEnumerable<StoreDTO>> GetAllStoresAsync();
        Task<string> AddStoreAsync(StoreDTO storeDto);
        Task AssignAddressToStoreAsync(int storeId, int addressId);
        Task<IEnumerable<StoreDTO>> GetStoresByCityAsync(string city);
        Task<IEnumerable<StoreDTO>> GetStoresByCountryAsync(string country);
        Task<List<StoreDTO>> GetStoreByPhoneAsync(string phone);
        Task UpdateStorePhoneAsync(int storeId, string phone);
        Task AssignManagerToStoreAsync(int storeId, int managerId);
        Task<IEnumerable<StaffDTO>> GetStaffByStoreAsync(int storeId);
        Task<IEnumerable<CustomerDTO>> GetCustomersByStoreAsync(int storeId);
        Task<StaffDTO> GetManagerByStoreAsync(int storeId);

        //  Task<IEnumerable<StoreDTO>> GetAllStoreManagersAsync();
        Task<IEnumerable<StoreManagerDetailDTO>> GetAllStoreManagersAsync();
    }
}
