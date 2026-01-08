using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.StaffR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NuGet.Protocol.Core.Types;

namespace Film_FilmRentalStore_Main.Repositories.StaffR
{
    public class StaffRepository : IStaffRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;

        public StaffRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StaffDTO>> GetAllStaffAsync()
        {
            return await _context.Staff
                .Include(s => s.Address)

                .ThenInclude(a => a.City)
                .ThenInclude(c => c.Country)

                .Include(s => s.Store)

                .Select(s => new StaffDTO
                {
                    StaffId = s.StaffId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email,

                    StoreId = s.StoreId,
                    AddressId = s.AddressId,

                   
                    LastUpdate = s.LastUpdate


                })
                .ToListAsync();


        }


        public async Task<string> AddStaffAsync(StaffDTO staffDto)
        {
            var staff = _mapper.Map<Staff>(staffDto);
            await _context.Staff.AddAsync(staff);
            await _context.SaveChangesAsync();
            return "Record Created Successfully";
        }

        public async Task<IEnumerable<StaffDTO>> GetByLastNameAsync(string lastName)
        {
            var staffList = await _context.Staff
                .Where(s => s.LastName == lastName)
                .ToListAsync();
            return _mapper.Map<List<StaffDTO>>(staffList);
        }

        public async Task<IEnumerable<StaffDTO>> GetByFirstNameAsync(string firstName)
        {
            var staffList = await _context.Staff
                .Where(s => s.FirstName == firstName)
                .ToListAsync();
            return _mapper.Map<IEnumerable<StaffDTO>>(staffList);
        }

        public async Task<StaffDTO?> GetByEmailAsync(string email)
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.Email == email);
            return staff == null ? null : _mapper.Map<StaffDTO>(staff);
        }

        public async Task<bool> AssignAddressAsync(int staffId, int addressId)
        {
            var staff = await _context.Staff.FindAsync(staffId);
            if (staff == null) return false;

            staff.AddressId = addressId;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<StaffDTO>> GetByCityAsync(string city)
        {
            //var staffList = await _context.Staff
            //    .Where(s => s.City.ToLower() == city.ToLower())
            //    .ToListAsync();

            if (city.IsNullOrEmpty())
                return null;

            var cityName = city.Trim().ToLower();

            var ci = await _context.Cities
                .FirstOrDefaultAsync(c => c.City1.ToLower() == cityName);

            if (ci == null)
            {
                // No matching city, return empty list
                return new List<StaffDTO>();
            }

            var staffList = await _context.Staff
                .Include(d => d.Address)
                    .ThenInclude(a => a.City) // include City only (no Country)
                .Where(d => d.Address.CityId == ci.CityId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StaffDTO>>(staffList);
        }

        public async Task<IEnumerable<StaffDTO>> GetByCountryAsync(string country)
        {
            //    var staffList = await _context.Staff
            //        .Where(s => s.Country.ToLower() == country.ToLower())
            //        .ToListAsync();
            //    return _mapper.Map<IEnumerable<StaffDTO>>(staffList);

            if (string.IsNullOrWhiteSpace(country))
                return Enumerable.Empty<StaffDTO>();

            var countryNorm = country.Trim().ToLower();

            var staffList = await _context.Staff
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


            return _mapper.Map<IEnumerable<StaffDTO>>(staffList);
        }



        public async Task<StaffDTO?> GetByPhoneAsync(string phone)
        {
            //var staff = await _context.Staff.FirstOrDefaultAsync(s => s.Phone == phone);
            //return staff == null ? null : _mapper.Map<StaffDTO>(staff);



            if (string.IsNullOrWhiteSpace(phone))
                return null;

            var normalizedPhone = phone.Trim();

            var staff = await _context.Staff
                    .Include(s => s.Address)
                        .ThenInclude(a => a.City)
                    .FirstOrDefaultAsync(s => s.Address != null && s.Address.Phone == normalizedPhone);

            if (staff == null) return null;
            return _mapper.Map<StaffDTO>(staff);
        }

        public async Task<StaffDTO?> UpdateFirstNameAsync(int id, string firstName)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null) return null;

            staff.FirstName = firstName;
            await _context.SaveChangesAsync();
            return _mapper.Map<StaffDTO>(staff);
        }

        public async Task<StaffDTO?> UpdateLastNameAsync(int id, string lastName)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null) return null;

            staff.LastName = lastName;
            await _context.SaveChangesAsync();
            return _mapper.Map<StaffDTO>(staff);
        }

        public async Task<StaffDTO?> UpdateEmailAsync(int id, string email)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null) return null;

            staff.Email = email;
            await _context.SaveChangesAsync();
            return _mapper.Map<StaffDTO>(staff);
        }

        public async Task<StaffDTO?> UpdateStoreAsync(int id, int storeId)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null) return null;

            staff.StoreId = storeId;
            await _context.SaveChangesAsync();
            return _mapper.Map<StaffDTO>(staff);
        }

        public async Task<StaffDTO?> UpdatePhoneAsync(int id, string phone)
        {
            //var staff = await _context.Staff.FindAsync(id);
            //if (staff == null) return null;

            //staff.Phone = phone;
            //await _context.SaveChangesAsync();
            //return _mapper.Map<StaffDTO>(staff);



            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone must be provided.", nameof(phone));

            var normalizedPhone = phone.Trim();

            // Load staff with address
            var staff = await _context.Staff
                .Include(s => s.Address)
                //.ThenInclude(a => a.City)           // include if your DTO needs city/country
                .FirstOrDefaultAsync(s => s.StaffId == id);

            if (staff is null)
                return null;                            // staff not found

            if (staff.Address is null)
                throw new InvalidOperationException("Staff has no associated address to update.");

            staff.Address.Phone = normalizedPhone;

            await _context.SaveChangesAsync();
            return _mapper.Map<StaffDTO>(staff);

        }

    }
}