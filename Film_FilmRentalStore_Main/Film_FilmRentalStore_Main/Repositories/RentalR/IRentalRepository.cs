using Film_FilmRentalStore_Main.DTO;
using Film_FilmRentalStore_Main.DTOs;

namespace Film_FilmRentalStore_Main.Repositories.RentalR
{
    public interface IRentalRepository
    {
        Task<IEnumerable<RentalDTO>> GetAllRentalsAsync();
        Task AddRentalAsync(RentalDTO rentalDto);
        Task<IEnumerable<RentalDTO>> GetRentalsByCustomerIdAsync(int customerId);
        Task<IEnumerable<RentalDTO>> GetTopTenMostRentedFilmsAsync();
        Task<IEnumerable<RentalDTO>> GetTopTenMostRentedFilmsByStoreIdAsync(int storeId);
        Task<IEnumerable<CustomerDTO>> GetCustomersWithOverdueRentalsByStoreIdAsync(int storeId);
        Task UpdateRentalReturnDateAsync(int rentalId, DateTime returnDate);

        Task<IEnumerable<CustomerDTO>> GetCustomersKeptRentalMoreThan20Days();
    }
}
