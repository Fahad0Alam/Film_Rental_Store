using AutoMapper;
using Film_FilmRentalStore_Main.DTO;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;

namespace Film_FilmRentalStore_Main.Repositories.RentalR
{
    public class RentalRepository : IRentalRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public RentalRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RentalDTO>> GetAllRentalsAsync()
        {
            return await _context.Rentals
                .Select(r => new RentalDTO
                {
                    RentalId = r.RentalId,
                    InventoryId = r.InventoryId,
                    CustomerId = r.CustomerId,
                    RentalDate = r.RentalDate,
                    ReturnDate = r.ReturnDate,
                    StaffId = r.StaffId,
                    LastUpdate = r.LastUpdate
                })
                .ToListAsync();
        }
        public async Task AddRentalAsync(RentalDTO rentalDto)
        {
            var rental = _mapper.Map<Rental>(rentalDto);
            await _context.Rentals.AddAsync(rental);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RentalDTO>> GetRentalsByCustomerIdAsync(int customerId)
        {
            var rentals = await _context.Rentals
                .Where(r => r.CustomerId == customerId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<RentalDTO>>(rentals);
        }

        public async Task<IEnumerable<RentalDTO>> GetTopTenMostRentedFilmsAsync()
        {
            var rentals = await _context.Rentals
                .GroupBy(r => r.Inventory.FilmId)
                .OrderByDescending(g => g.Count())
                .Take(10)
                .Select(g => g.First())
                .ToListAsync();
            return _mapper.Map<IEnumerable<RentalDTO>>(rentals);
        }

        public async Task<IEnumerable<RentalDTO>> GetTopTenMostRentedFilmsByStoreIdAsync(int storeId)
        {
            var rentals = await _context.Rentals
                .Where(r => r.Inventory.StoreId == storeId)
                .GroupBy(r => r.Inventory.FilmId)
                .OrderByDescending(g => g.Count())
                .Take(10)
                .Select(g => g.First())
                .ToListAsync();
            return _mapper.Map<IEnumerable<RentalDTO>>(rentals);
        }

        public async Task<IEnumerable<CustomerDTO>> GetCustomersWithOverdueRentalsByStoreIdAsync(int storeId)
        {
            var customers = await _context.Rentals
                .Include(r => r.Customer)
                .Include(r => r.Inventory)
                .Where(r => r.Inventory.StoreId == storeId && r.ReturnDate == null)
                .Select(r => r.Customer)
                .Distinct()
                .ToListAsync();

            return _mapper.Map<IEnumerable<CustomerDTO>>(customers);

            //  return customers != null ? _mapper.Map<IEnumerable<CustomerDTO>>(customers) : null;
        }


        public async Task UpdateRentalReturnDateAsync(int rentalId, DateTime returnDate)
        {
            var rental = await _context.Rentals.FindAsync(rentalId);
            if (rental != null)
            {
                rental.ReturnDate = returnDate;
                await _context.SaveChangesAsync();
            }
        }
        //customers who are more than 20 days

        public async Task<IEnumerable<CustomerDTO>> GetCustomersKeptRentalMoreThan20Days()
        {

            var customers = await _context.Rentals

                    .Where(r => r.ReturnDate != null && r.ReturnDate > r.RentalDate.AddDays(20))
                    .Select(r => r.Customer)
                    .ToListAsync();

            return _mapper.Map<IEnumerable<CustomerDTO>>(customers);

        }


        //Task<IEnumerable<CustomerDTO>> IRentalRepository.GetCustomersWithOverdueRentalsByStoreIdAsync(int storeId)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
