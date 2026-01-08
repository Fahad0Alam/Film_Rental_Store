using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using System.Threading.Tasks;
//using FilmRentalStoreProject.DTOs;
//using FilmRentalStoreProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace Film_FilmRentalStore_Main.Repositories.CustomerR
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<CustomerDTO>> GetAllCustomers();
        Task AddCustomerAsync(Customer customer);
        
        Task<IEnumerable<CustomerDTO>> GetCustomersByLastName(string lastName);
        Task<IEnumerable<CustomerDTO>> GetCustomersByFirstName(string firstName);
        Task<CustomerDTO> GetCustomerByEmail(string email);

        Task<IEnumerable<CustomerDTO>> GetCustomersByCountry(string country);

        Task<IEnumerable<CustomerDTO>> GetCustomersByCity(string city);


        Task<IEnumerable<CustomerDTO>> GetActiveCustomers();


        Task<IEnumerable<CustomerDTO>> GetInactiveCustomers();


        Task<List<CustomerDTO>> GetCustomersByPhone(string phone);

        //assign address to the customer
        Task<bool> AssignAddressToCustomer(int customerId, int addressId);

        //update the first name of the customer
        Task<CustomerDTO> UpdateCustomerFirstName(int customerId, string firstName);



        Task<CustomerDTO> UpdateCustomerLastName(int customerId, string lastName);
        Task<CustomerDTO> UpdateCustomerEmail(int customerId, string email);
        
        Task<CustomerDTO> UpdateCustomerPhone(int customerId, string phone);
        Task<CustomerDTO> AssignStoreToCustomer(int customerId, int storeId);

    }
}
