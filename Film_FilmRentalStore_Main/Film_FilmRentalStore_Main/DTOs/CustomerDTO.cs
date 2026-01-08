namespace Film_FilmRentalStore_Main.DTOs
{
    public class CustomerDTO
    {
        public int CustomerId { get; set; }
        public int StoreId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Email { get; set; }
        public int AddressId { get; set; }

        public string Active { get; set; } = null!;
        public DateTime CreateDate { get; set; }
        public DateTime LastUpdate { get; set; }

        //public string Username { get; set; } = null!;
        //public string? Password { get; set; }

        //public int? RoleId { get; set; }
        //public string Phone { get; set; }
        //public string? City { get; set; }
        //public string? Country { get; set; }

        /*
         
        
namespace Film_FilmRentalStore_Main.DTOs
{
    public class CreateCustomerDto
    {
        public int StoreId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Email { get; set; }
        public int? AddressId { get; set; } // optional at creation
        public bool Active { get; set; } = true;
    }
}

         */









        //public string Username { get; set; } = null!;
        //public string? Password { get; set; }

        //public int? RoleId { get; set; }
        //public string Phone { get; set; }
        //public string? City { get; set; }
        //public string? Country { get; set; }

    }
}
