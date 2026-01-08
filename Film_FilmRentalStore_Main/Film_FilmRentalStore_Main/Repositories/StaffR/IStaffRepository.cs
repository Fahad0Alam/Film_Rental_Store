using Film_FilmRentalStore_Main.DTOs;

namespace Film_FilmRentalStore_Main.Repositories.StaffR
{
    public interface IStaffRepository
    {
        Task<IEnumerable<StaffDTO>> GetAllStaffAsync();
        Task<string> AddStaffAsync(StaffDTO staffDto);
        Task<IEnumerable<StaffDTO>> GetByLastNameAsync(string lastName);
        Task<IEnumerable<StaffDTO>> GetByFirstNameAsync(string firstName);
        Task<StaffDTO?> GetByEmailAsync(string email);
        Task<bool> AssignAddressAsync(int staffId, int addressId);
        Task<IEnumerable<StaffDTO>> GetByCityAsync(string city);
        Task<IEnumerable<StaffDTO>> GetByCountryAsync(string country);
        Task<StaffDTO?> GetByPhoneAsync(string phone);
        Task<StaffDTO?> UpdateFirstNameAsync(int id, string firstName);
        Task<StaffDTO?> UpdateLastNameAsync(int id, string lastName);
        Task<StaffDTO?> UpdateEmailAsync(int id, string email);
        Task<StaffDTO?> UpdateStoreAsync(int id, int storeId);
        Task<StaffDTO?> UpdatePhoneAsync(int id, string phone);

    }
}
