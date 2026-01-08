namespace Film_FilmRentalStore_Main.DTOs
{
    public class StaffDTO
    {
        public int StaffId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public int AddressId { get; set; }
        public int StoreId { get; set; }
        public bool Active { get; set; }
      
        public DateTime LastUpdate { get; set; }
      

    }
}
