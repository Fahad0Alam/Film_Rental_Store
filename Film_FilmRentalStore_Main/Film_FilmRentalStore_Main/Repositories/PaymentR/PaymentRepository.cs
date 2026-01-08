using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;

namespace Film_FilmRentalStore_Main.Repositories.PaymentR
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public PaymentRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PaymentDTO>> GetAllPaymentsAsync()
        {
            return await _context.Payments
                .Select(p => new PaymentDTO
                {
                    PaymentId = p.PaymentId,
                    CustomerId = p.CustomerId,
                    StaffId = p.StaffId,
                    RentalId = p.RentalId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    LastUpdate = p.LastUpdate
                })
                .ToListAsync();
        }
        public async Task AddPaymentAsync(PaymentDTO paymentDto)
        {
            var payment = _mapper.Map<Models.Payment>(paymentDto);
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RevenueDTO>> GetRevenueDateWiseAsync()
        {
            return await _context.Payments
                .GroupBy(p => p.PaymentDate.Date)
                .Select(g => new RevenueDTO
                {
                    PaymentDate = g.Key,
                    TotalRevenue = g.Sum(p => p.Amount)
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<RevenueDTO>> GetRevenueDateWiseByStoreAsync(int storeId)
        {
            return await _context.Payments
                .Join(_context.Staff, p => p.StaffId, s => s.StaffId, (p, s) => new { p, s })
                .Where(ps => ps.s.StoreId == storeId)
                .GroupBy(ps => ps.p.PaymentDate.Date)
                .Select(g => new RevenueDTO
                {
                    PaymentDate = g.Key,
                    TotalRevenue = g.Sum(ps => ps.p.Amount)
                })
                .ToListAsync();
        }


        public async Task<IEnumerable<RevenueDTO>> GetRevenueFilmWiseAsync()
        {
            return await _context.Payments
                .Where(p => p.Rental != null)
                .GroupBy(p => p.Rental.Inventory.Film.Title)
                .Select(g => new RevenueDTO
                {
                    FilmTitle = g.Key,
                    TotalRevenue = g.Sum(p => p.Amount)
                }).ToListAsync();
        }

        public async Task<RevenueDTO> GetRevenueByFilmAsync(int filmId)
        {
            return await _context.Payments
                .Where(p => p.Rental != null && p.Rental.Inventory.FilmId == filmId)
                .GroupBy(p => p.Rental.Inventory.Film.Title)
                .Select(g => new RevenueDTO
                {
                    FilmTitle = g.Key,
                    TotalRevenue = g.Sum(p => p.Amount)
                }).FirstOrDefaultAsync();
        }
















        public async Task<IEnumerable<RevenueDTO>> GetRevenueByStoreFilmsAsync(int storeId)
        {
            return await _context.Payments
                .Where(p => p.Staff.StoreId == storeId && p.Rental != null)
                .GroupBy(p => p.Rental.Inventory.Film.Title)
                .Select(g => new RevenueDTO
                {
                    FilmTitle = g.Key,
                    TotalRevenue = g.Sum(p => p.Amount)
                }).ToListAsync();
        }

    }
}
