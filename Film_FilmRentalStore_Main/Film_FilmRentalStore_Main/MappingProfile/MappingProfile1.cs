using AutoMapper;
using Film_FilmRentalStore.DTOS;
using Film_FilmRentalStore_Main.DTO;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;

namespace Film_FilmRentalStore_Main.MappingProfile
{
    public class MappingProfile1 : Profile
    {
        // Payment mapping
        //CreateMap<Payment, PaymentDTO>().ReverseMap();

        // Rental mapping
        //CreateMap<Rental, RentalDTO>().ReverseMap();

        //  For Inventory
        public MappingProfile1()
        {
            CreateMap<Inventory, InventoryDTO>().ReverseMap();
            CreateMap<Inventory, InventoryOneDTO>().ReverseMap();
            CreateMap<InvDTO, Inventory>().ReverseMap();
            CreateMap<Store, StoreDTO>().ReverseMap();
            CreateMap<Staff, StaffDTO>().ReverseMap();
            CreateMap<Customer, CustomerDTO>().ReverseMap();
            CreateMap<Actor, ActorDTO>().ReverseMap();

            CreateMap<User, UserDTO>().ReverseMap();

           // CreateMap<Film, FilmDTO>().ReverseMap();

            CreateMap<Film, FilmDTO>().ReverseMap();

            //Actor controller - gettop10filmcount
            CreateMap<Actor, ActorFilmCountDTO>()
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
             .ForMember(dest => dest.FilmCount, opt => opt.MapFrom(src => src.FilmActors.Count));

            // Payment mapping
            CreateMap<Payment, PaymentDTO>().ReverseMap();

            // Rental mapping
            CreateMap<Rental, RentalDTO>().ReverseMap();

            CreateMap<Customer, CustomerDTO>().ReverseMap();
        }
        






    }
}

