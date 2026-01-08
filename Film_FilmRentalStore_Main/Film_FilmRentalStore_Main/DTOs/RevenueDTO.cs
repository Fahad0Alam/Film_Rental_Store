namespace Film_FilmRentalStore_Main.DTOs
{
    public class RevenueDTO
    {
        public DateTime PaymentDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public string FilmTitle { get; set; } = null!;
    }
}


