using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;
using Film_FilmRentalStore_Main.Validation;



namespace Film_FilmRentalStore_Main.Repositories.StoreR
{

    public class StoreRepository : IStoreRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public StoreRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StoreDTO>> GetAllStoresAsync()
        {
            var stores = await _context.Stores
                .Include(s => s.Address)
                    .ThenInclude(a => a.City)
                        .ThenInclude(c => c.Country)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StoreDTO>>(stores);
        }
        public async Task<string> AddStoreAsync(StoreDTO storeDto)
        {
            if (storeDto == null)
            {
                throw new ArgumentNullException(nameof(storeDto));
            }

            var store = _mapper.Map<Store>(storeDto);
            _context.Stores.Add(store);
            await _context.SaveChangesAsync();
            return "Store added successfully";
        }

        public async Task AssignAddressToStoreAsync(int storeId, int addressId)
        {
            var store = await _context.Stores.FindAsync(storeId);
            if (store != null)
            {
                store.AddressId = addressId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<StoreDTO>> GetStoresByCityAsync(string city)
        {
            var cityName = city.Trim().ToLower();

            var ci = await _context.Cities
                 .FirstOrDefaultAsync(c => c.City1.ToLower() == cityName);

            if (ci == null)
            {
                // No matching city, return empty list
                return new List<StoreDTO>();
            }

            var customers = await _context.Stores
                 .Include(d => d.Address)
                     .ThenInclude(a => a.City) // include City only (no Country)
                 .Where(d => d.Address != null && d.Address.CityId == ci.CityId)
                 .ToListAsync();

            return _mapper.Map<List<StoreDTO>>(customers);
        }

        public async Task<IEnumerable<StoreDTO>> GetStoresByCountryAsync(string country)
        {
            if (string.IsNullOrWhiteSpace(country))
                return Enumerable.Empty<StoreDTO>();

            var countryNorm = country.Trim().ToLower();

            var store = await _context.Stores
                .Include(c => c.Address)
                    .ThenInclude(a => a.City)
                        .ThenInclude(ci => ci.Country)
                .AsNoTracking()
                .Where(c =>
                    c.Address != null &&
                    c.Address.City != null &&
                    c.Address.City.Country != null &&
                    c.Address.City.Country.Country1 != null &&
                    c.Address.City.Country.Country1.ToLower() == countryNorm)
                .ToListAsync();

            return _mapper.Map<List<StoreDTO>>(store);
        }


        public async Task<List<StoreDTO>> GetStoreByPhoneAsync(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            var normalizedPhone = phone.Trim();

            var staff = await _context.Stores
                    .Include(s => s.Address)
                        .ThenInclude(a => a.City)
                    .Where(s => s.Address != null && s.Address.Phone == normalizedPhone).ToListAsync();

            if (staff == null) return null;
            return _mapper.Map<List<StoreDTO>>(staff);
        }

        public async Task UpdateStorePhoneAsync(int storeId, string phone)
        {
            var store = await _context.Stores.FindAsync(storeId);
            if (store != null)
            {
                var address = await _context.Addresses.FirstOrDefaultAsync(s => s.AddressId == store.AddressId);
                if (address != null)
                    address.Phone = phone;
                await _context.SaveChangesAsync();
            }
        }



        public async Task AssignManagerToStoreAsync(int storeId, int managerId)
        {
            try
            {
                var store = await _context.Stores.FindAsync(storeId);
                if (store != null)
                {
                    var manager = await _context.Staff.FindAsync(managerId);
                    if (manager == null)
                    {
                        throw new Exception($"Manager with ID {managerId} not found.");
                    }

                    store.ManagerStaffId = managerId;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    throw new Exception($"Store with ID {storeId} not found.");
                }
            }
            catch (DbUpdateException dbEx)
            {
                // Log the detailed database update exception
                Console.WriteLine($"Database update error: {dbEx.InnerException?.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Log the general exception
                Console.WriteLine($"Error updating manager for store ID {storeId}: {ex.Message}");
                throw;
            }
        }



        public async Task<IEnumerable<StaffDTO>> GetStaffByStoreAsync(int storeId)
        {
            var staff = await _context.Staff
                .Where(s => s.StoreId == storeId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<StaffDTO>>(staff);
        }

        public async Task<IEnumerable<CustomerDTO>> GetCustomersByStoreAsync(int storeId)
        {
            var customers = await _context.Customers
                .Where(c => c.StoreId == storeId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<CustomerDTO>>(customers);
        }


        public async Task<StaffDTO> GetManagerByStoreAsync(int storeId)
        {
            var store = await _context.Stores
            .Include(s => s.ManagerStaff)
            .FirstOrDefaultAsync(s => s.StoreId == storeId);

            if (store != null && store.ManagerStaff != null)
            {
                return _mapper.Map<StaffDTO>(store.ManagerStaff);
            }

            return null;
        }


        public async Task<IEnumerable<StoreManagerDetailDTO>> GetAllStoreManagersAsync()
        {
            // Includes to reach manager and address → city.
            var data = await _context.Stores
                .AsNoTracking()
                .Include(s => s.ManagerStaff)
                .Include(s => s.Address)
                    .ThenInclude(a => a.City)
                .Select(s => new StoreManagerDetailDTO
                {
                    //StoreId = s.StoreId,
                    //ManagerStaffId = s.ManagerStaffId,
                    //AddressId = s.AddressId,

                    ManagerFirstName = s.ManagerStaff != null ? s.ManagerStaff.FirstName : null,
                    ManagerLastName = s.ManagerStaff != null ? s.ManagerStaff.LastName : null,
                    Email = s.ManagerStaff != null ? s.ManagerStaff.Email : null,
                    // If your Staff entity does not have Phone, use s.ManagerStaff.Address.Phone (with Include) instead.
                    Phone = s.ManagerStaff != null ? s.ManagerStaff.Address.Phone : null,

                    // Store details from address
                    Address = s.Address != null ? s.Address.Address1 : null,
                    City = s.Address != null && s.Address.City != null ? s.Address.City.City1 : null,
                   // Phone = s.Address != null ? s.Address.Phone : null
                })
                .ToListAsync();

            return data;
        }
    


}
}


//        public async Task<IEnumerable<StoreDTO>> GetAllStoresAsync()
//        {
//            var stores = await _context.Stores
//               .Include(s => s.Address)
//                   .ThenInclude(a => a.City)
//                       .ThenInclude(c => c.Country)
//               .ToListAsync();

//            return _mapper.Map<IEnumerable<StoreDTO>>(stores);
//        }
//        public async Task<string> AddStoreAsync(StoreDTO storeDto)
//        {
//            if (storeDto == null)
//            {
//                throw new ArgumentNullException(nameof(storeDto));
//            }

//            var store = _mapper.Map<Store>(storeDto);
//            _context.Stores.Add(store);
//            await _context.SaveChangesAsync();
//            return "Store added successfully";
//        }

//        public async Task AssignAddressToStoreAsync(int storeId, int addressId)
//        {
//            var store = await _context.Stores.FindAsync(storeId);
//            if (store != null)
//            {
//                store.AddressId = addressId;
//                await _context.SaveChangesAsync();
//            }
//        }

//        public async Task<IEnumerable<StoreDTO>> GetStoresByCityAsync(string city)
//        {
//            var result = await _context.Cities.FirstOrDefaultAsync(c => c.City1.ToLower() == city.ToLower());

//            //var storeList = await _context.Stores
//            //    .Where(s => s.City.ToLower() == city.ToLower())
//            //    .ToListAsync();

//            Console.WriteLine(result.CityId);
//            var storeList = await _context.Stores.Include(d => d.Address).ThenInclude(a => a.City).Where(s => s.Address.CityId == result.CityId).ToListAsync();

//            return _mapper.Map<IEnumerable<StoreDTO>>(storeList);
//        }

//        public async Task<IEnumerable<StoreDTO>> GetCustomersByCountryAsync(string country)
//        {
//            if (string.IsNullOrWhiteSpace(country))
//                return Enumerable.Empty<StoreDTO>();

//            var countryNorm = country.Trim().ToLower();

//            var customers = await _context.Customers
//                .Include(c => c.Address)
//                    .ThenInclude(a => a.City)
//                        .ThenInclude(ci => ci.Country)
//                .AsNoTracking()
//                .Where(c =>
//                    c.Address != null &&
//                    c.Address.City != null &&
//                    c.Address.City.Country != null &&
//                    c.Address.City.Country.Country1 != null &&
//                    c.Address.City.Country.Country1.ToLower() == countryNorm)
//                .ToListAsync();

//            return _mapper.Map<List<StoreDTO>>(customers);
//        }


//        public async Task<StoreDTO> GetStoreByPhoneAsync(string phone)
//        {
//            //var store = await _context.Stores
//            //    .FirstOrDefaultAsync(s => s.Phone == phone);
//            //return _mapper.Map<StoreDTO>(store);
//            return null;
//        }

//        public async Task UpdateStorePhoneAsync(int storeId, string phone)
//        {
//            //var store = await _context.Stores.FindAsync(storeId);
//            //if (store != null)
//            //{
//            //    store.Phone = phone;
//            //    await _context.SaveChangesAsync();
//            //}
//        }



//        public async Task AssignManagerToStoreAsync(int storeId, int managerId)
//        {
//            try
//            {
//                var store = await _context.Stores.FindAsync(storeId);
//                if (store != null)
//                {
//                    var manager = await _context.Staff.FindAsync(managerId);
//                    if (manager == null)
//                    {
//                        throw new Exception($"Manager with ID {managerId} not found.");
//                    }

//                    store.ManagerStaffId = managerId;
//                    await _context.SaveChangesAsync();
//                }
//                else
//                {
//                    throw new Exception($"Store with ID {storeId} not found.");
//                }
//            }
//            catch (DbUpdateException dbEx)
//            {
//                // Log the detailed database update exception
//                Console.WriteLine($"Database update error: {dbEx.InnerException?.Message}");
//                throw;
//            }
//            catch (Exception ex)
//            {
//                // Log the general exception
//                Console.WriteLine($"Error updating manager for store ID {storeId}: {ex.Message}");
//                throw;
//            }
//        }



//        public async Task<IEnumerable<StaffDTO>> GetStaffByStoreAsync(int storeId)
//        {
//            var staff = await _context.Staff
//                .Where(s => s.StoreId == storeId)
//                .ToListAsync();
//            return _mapper.Map<IEnumerable<StaffDTO>>(staff);
//        }

//        public async Task<IEnumerable<CustomerDTO>> GetCustomersByStoreAsync(int storeId)
//        {
//            var customers = await _context.Customers
//                .Where(c => c.StoreId == storeId)
//                .ToListAsync();
//            return _mapper.Map<IEnumerable<CustomerDTO>>(customers);
//        }


//        public async Task<StaffDTO> GetManagerByStoreAsync(int storeId)
//        {
//            var store = await _context.Stores
//            .Include(s => s.ManagerStaff)
//            .FirstOrDefaultAsync(s => s.StoreId == storeId);

//            if (store != null && store.ManagerStaff != null)
//            {
//                return _mapper.Map<StaffDTO>(store.ManagerStaff);
//            }

//            return null;
//        }

//        public Task<IEnumerable<StoreDTO>> GetStoresByCountryAsync(string country)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
