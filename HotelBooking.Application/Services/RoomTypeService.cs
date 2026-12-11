using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.RoomTypes;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class RoomTypeService : IRoomTypeService
{
    private readonly IRoomTypeRepository _roomTypes;
    private readonly IMapper _mapper;

    public RoomTypeService(IRoomTypeRepository roomTypes, IMapper mapper)
    {
        _roomTypes = roomTypes;
        _mapper = mapper;
    }

    public async Task<PagedResult<RoomTypeDto>> GetPagedAsync(RoomTypeFilter filter)
    {
        var result = await _roomTypes.GetPagedAsync(filter);
        return result.Map(r => _mapper.Map<RoomTypeDto>(r));
    }

    public async Task<RoomTypeDto> GetByIdAsync(Guid id)
    {
        var roomType = await GetOrThrowAsync(id);
        return _mapper.Map<RoomTypeDto>(roomType);
    }

    public async Task<RoomTypeDto> CreateAsync(RoomTypeRequest request)
    {
        if (await _roomTypes.NameExistsAsync(request.Name))
        {
            throw new ConflictException("Room type with this name already exists");
        }

        var roomType = _mapper.Map<RoomType>(request);
        await _roomTypes.AddAsync(roomType);
        return _mapper.Map<RoomTypeDto>(roomType);
    }

    public async Task<RoomTypeDto> UpdateAsync(Guid id, RoomTypeRequest request)
    {
        var roomType = await GetOrThrowAsync(id);
        if (await _roomTypes.NameExistsAsync(request.Name, id))
        {
            throw new ConflictException("Room type with this name already exists");
        }

        _mapper.Map(request, roomType);
        await _roomTypes.UpdateAsync(roomType);
        return _mapper.Map<RoomTypeDto>(roomType);
    }

    public async Task DeleteAsync(Guid id)
    {
        var roomType = await GetOrThrowAsync(id);
        if (await _roomTypes.HasRoomsAsync(id))
        {
            throw new ConflictException("Room type is used by rooms and cannot be deleted");
        }

        await _roomTypes.DeleteAsync(roomType);
    }

    private async Task<RoomType> GetOrThrowAsync(Guid id)
        => await _roomTypes.GetByIdAsync(id) ?? throw new NotFoundException("Room type not found");
}
