using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Rooms;
using HotelBooking.Application.Interfaces.Infrastructure;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _rooms;
    private readonly IRoomTypeRepository _roomTypes;
    private readonly IAmenityRepository _amenities;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public RoomService(
        IRoomRepository rooms,
        IRoomTypeRepository roomTypes,
        IAmenityRepository amenities,
        ICurrentUserService currentUser,
        IMapper mapper)
    {
        _rooms = rooms;
        _roomTypes = roomTypes;
        _amenities = amenities;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<PagedResult<RoomDto>> GetPagedAsync(RoomFilter filter)
    {
        var result = await _rooms.GetPagedAsync(filter, _currentUser.IsAdmin);
        return result.Map(r => _mapper.Map<RoomDto>(r));
    }

    public async Task<RoomDto> GetByIdAsync(Guid id)
    {
        var room = await _rooms.GetByIdWithDetailsAsync(id);
        if (room == null || (!room.IsActive && !_currentUser.IsAdmin))
        {
            throw new NotFoundException("Room not found");
        }

        return _mapper.Map<RoomDto>(room);
    }

    public async Task<RoomDto> CreateAsync(RoomRequest request)
    {
        var roomType = await GetRoomTypeOrThrowAsync(request.RoomTypeId);
        if (await _rooms.NumberExistsAsync(request.Number))
        {
            throw new ConflictException("Room with this number already exists");
        }

        var room = _mapper.Map<Room>(request);
        room.RoomType = roomType;
        room.Amenities = await LoadAmenitiesAsync(request.AmenityIds);

        await _rooms.AddAsync(room);
        return _mapper.Map<RoomDto>(room);
    }

    public async Task<RoomDto> UpdateAsync(Guid id, RoomRequest request)
    {
        var room = await _rooms.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException("Room not found");
        var roomType = await GetRoomTypeOrThrowAsync(request.RoomTypeId);
        if (await _rooms.NumberExistsAsync(request.Number, id))
        {
            throw new ConflictException("Room with this number already exists");
        }

        _mapper.Map(request, room);
        room.RoomType = roomType;
        room.Amenities.Clear();
        room.Amenities.AddRange(await LoadAmenitiesAsync(request.AmenityIds));

        await _rooms.UpdateAsync(room);
        return _mapper.Map<RoomDto>(room);
    }

    public async Task DeleteAsync(Guid id)
    {
        var room = await _rooms.GetByIdAsync(id)
            ?? throw new NotFoundException("Room not found");
        if (await _rooms.HasBookingsAsync(id))
        {
            throw new ConflictException("Room has bookings and cannot be deleted. Deactivate it instead");
        }

        await _rooms.DeleteAsync(room);
    }

    private async Task<RoomType> GetRoomTypeOrThrowAsync(Guid roomTypeId)
        => await _roomTypes.GetByIdAsync(roomTypeId)
           ?? throw new BadRequestException("Room type does not exist");

    private async Task<List<Amenity>> LoadAmenitiesAsync(List<Guid> amenityIds)
    {
        var ids = amenityIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return new List<Amenity>();
        }

        var amenities = await _amenities.GetByIdsAsync(ids);
        if (amenities.Count != ids.Count)
        {
            throw new BadRequestException("One or more amenities do not exist");
        }

        return amenities;
    }
}
