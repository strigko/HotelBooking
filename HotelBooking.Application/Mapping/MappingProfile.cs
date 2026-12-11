using AutoMapper;
using HotelBooking.Application.DTOs.Amenities;
using HotelBooking.Application.DTOs.Auth;
using HotelBooking.Application.DTOs.Bookings;
using HotelBooking.Application.DTOs.RoomTypes;
using HotelBooking.Application.DTOs.Rooms;
using HotelBooking.Application.DTOs.Users;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<RegisterRequest, User>();
        CreateMap<UpdateProfileRequest, User>();

        CreateMap<RoomType, RoomTypeDto>();
        CreateMap<RoomTypeRequest, RoomType>();

        CreateMap<Amenity, AmenityDto>();
        CreateMap<AmenityRequest, Amenity>();

        CreateMap<Room, RoomDto>()
            .ForMember(d => d.RoomTypeName, o => o.MapFrom(s => s.RoomType.Name))
            .ForMember(d => d.PricePerNight, o => o.MapFrom(s => s.RoomType.PricePerNight))
            .ForMember(d => d.Capacity, o => o.MapFrom(s => s.RoomType.Capacity));

        CreateMap<RoomRequest, Room>()
            .ForMember(d => d.Amenities, o => o.Ignore());

        CreateMap<Booking, BookingDto>()
            .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.User.Email))
            .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User.FirstName + " " + s.User.LastName))
            .ForMember(d => d.RoomNumber, o => o.MapFrom(s => s.Room.Number))
            .ForMember(d => d.RoomTypeName, o => o.MapFrom(s => s.Room.RoomType.Name))
            .ForMember(d => d.Nights, o => o.MapFrom(s => s.CheckOutDate.DayNumber - s.CheckInDate.DayNumber));

        CreateMap<CreateBookingRequest, Booking>();
    }
}
