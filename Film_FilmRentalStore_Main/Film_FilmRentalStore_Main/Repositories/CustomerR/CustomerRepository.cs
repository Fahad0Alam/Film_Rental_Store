using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;


namespace Film_FilmRentalStore_Main.Repositories.CustomerR
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public CustomerRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

       

        public async Task<IEnumerable<CustomerDTO>> GetAllCustomers()
        {
            var customers = await _context.Customers.ToListAsync();
            return _mapper.Map<List<CustomerDTO>>(customers);
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        //adding the customer
       

        public async Task<IEnumerable<CustomerDTO>> GetCustomersByLastName(string lastName)
        {

            var customers = await _context.Customers
            .Where(c => c.LastName == lastName)
            .ToListAsync();
            return _mapper.Map<List<CustomerDTO>>(customers);
        }

        public async Task<IEnumerable<CustomerDTO>> GetCustomersByFirstName(string firstName)
        {

            var customers = await _context.Customers
            .Where(c => c.FirstName == firstName)
            .ToListAsync();
            return _mapper.Map<List<CustomerDTO>>(customers);

        }

        public async Task<CustomerDTO> GetCustomerByEmail(string email)
        {

            var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == email);
            return _mapper.Map<CustomerDTO>(customer);

        }

        

        //get customers by city

        public async Task<IEnumerable<CustomerDTO>> GetCustomersByCity(string city)
        {


            
            var cityName = city.Trim().ToLower();

            var ci = await _context.Cities
                .FirstOrDefaultAsync(c => c.City1.ToLower() == cityName);

            if (ci == null)
            {
                // No matching city, return empty list
                return new List<CustomerDTO>();
            }

            var customers = await _context.Customers
                .Include(d => d.Address)
                    .ThenInclude(a => a.City) // include City only (no Country)
                .Where(d => d.Address != null && d.Address.CityId == ci.CityId)
                .ToListAsync();

            return _mapper.Map<List<CustomerDTO>>(customers);

        }
        //get customers by country

        public async Task<IEnumerable<CustomerDTO>> GetCustomersByCountry(string country)
        {
            if (string.IsNullOrWhiteSpace(country))
                return Enumerable.Empty<CustomerDTO>();

            var countryNorm = country.Trim().ToLower();

            var customers = await _context.Customers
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

            return _mapper.Map<List<CustomerDTO>>(customers);
        }
        //get the list of customers who are active 

        public async Task<IEnumerable<CustomerDTO>> GetActiveCustomers()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .Where(c => c.Active == "1")              // If Active is bool
                                                   // .Where(c => c.Active == 1)      // If Active is tinyint/byte in your model
                .ToListAsync();

            return _mapper.Map<List<CustomerDTO>>(customers);
        }

        //get the list of customers who are inactive
        public async Task<IEnumerable<CustomerDTO>> GetInactiveCustomers()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .Where(c => c.Active == "0")              // If Active is bool
                                                          // .Where(c => c.Active == 1)      // If Active is tinyint/byte in your model
                .ToListAsync();

            return _mapper.Map<List<CustomerDTO>>(customers);
        }

        //get phone numbers
        public async Task<List<CustomerDTO>> GetCustomersByPhone(string phone)
        {

            if (string.IsNullOrWhiteSpace(phone))
                return null;

            var normalizedPhone = phone.Trim();

            var staff = await _context.Customers
                    .Include(s => s.Address)
                        .ThenInclude(a => a.City)
                    .Where(s => s.Address != null && s.Address.Phone == normalizedPhone).ToListAsync();

            if (staff == null) return null;
            return _mapper.Map<List<CustomerDTO>>(staff);


        }

        //assign addresss to the customers
        public async Task<bool> AssignAddressToCustomer(int customerId, int addressId)
        {

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return false;

            customer.AddressId = addressId;
            await _context.SaveChangesAsync();
            return true;

        }
        // update first name of a customer
        public async Task<CustomerDTO> UpdateCustomerFirstName(int customerId, string firstName)
        {

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return null;

            customer.FirstName = firstName;
            await _context.SaveChangesAsync();
            return _mapper.Map<CustomerDTO>(customer);

        }
        //update last name
        public async Task<CustomerDTO> UpdateCustomerLastName(int customerId, string lastName)
        {

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return null;

            customer.LastName = lastName;
            await _context.SaveChangesAsync();
            return _mapper.Map<CustomerDTO>(customer);

        }
        //update email of the customer
        public async Task<CustomerDTO> UpdateCustomerEmail(int customerId, string email)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return null;

            customer.Email = email;
            await _context.SaveChangesAsync();
            return _mapper.Map<CustomerDTO>(customer);

        }
        
        public async Task<CustomerDTO> UpdateCustomerPhone(int CustomerId, string phone)
        {
            //var customer = await _context.Customers.FindAsync(customerId);
            //if (customer == null)
            //{
            //    return false;
            //}

            ///customer.Phone = phone;
            //_context.Customers.Update(customer);
            //await _context.SaveChangesAsync();
            //return true;

            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone must be provided.", nameof(phone));

            var normalizedPhone = phone.Trim();

            // Load staff with address
            var customer = await _context.Customers
                .Include(s => s.Address)
                           // include if your DTO needs city/country
                .FirstOrDefaultAsync(s => s.CustomerId == CustomerId);

            if (customer is null)
                return null;                            // staff not found

            if (customer.Address is null)
                throw new InvalidOperationException("Staff has no associated address to update.");

            customer.Address.Phone = normalizedPhone;

            await _context.SaveChangesAsync();
            return _mapper.Map<CustomerDTO>(customer);




        }

        //assign store to customer
        public async Task<CustomerDTO> AssignStoreToCustomer(int customerId, int storeId)
        {

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null) return null;

            customer.StoreId = storeId;
            await _context.SaveChangesAsync();
            return _mapper.Map<CustomerDTO>(customer);

        }

    }



}

