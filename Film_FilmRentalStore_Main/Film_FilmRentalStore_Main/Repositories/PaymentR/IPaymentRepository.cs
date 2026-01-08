using Film_FilmRentalStore_Main.DTOs;

namespace Film_FilmRentalStore_Main.Repositories.PaymentR
{
    public interface IPaymentRepository
    {
        Task<List<PaymentDTO>> GetAllPaymentsAsync();
        Task AddPaymentAsync(PaymentDTO payment);

        Task<IEnumerable<RevenueDTO>> GetRevenueDateWiseAsync();

        Task<IEnumerable<RevenueDTO>> GetRevenueDateWiseByStoreAsync(int storeId);

        Task<IEnumerable<RevenueDTO>> GetRevenueFilmWiseAsync();

        Task<RevenueDTO> GetRevenueByFilmAsync(int filmId);

        Task<IEnumerable<RevenueDTO>> GetRevenueByStoreFilmsAsync(int storeId);


    }
}
