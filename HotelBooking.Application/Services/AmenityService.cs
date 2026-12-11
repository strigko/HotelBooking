using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Amenities;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Services;

public class AmenityService : IAmenityService
{
    private readonly IAmenityRepository _amenities;
    private readonly IMapper _mapper;

    public AmenityService(IAmenityRepository amenities, IMapper mapper)
    {
        _amenities = amenities;
        _mapper = mapper;
    }

    public async Task<PagedResult<AmenityDto>> GetPagedAsync(AmenityFilter filter)
    {
        var result = await _amenities.GetPagedAsync(filter);
        return result.Map(a => _mapper.Map<AmenityDto>(a));
    }

    public async Task<AmenityDto> GetByIdAsync(Guid id)
    {
        var amenity = await GetOrThrowAsync(id);
        return _mapper.Map<AmenityDto>(amenity);
    }

    public async Task<AmenityDto> CreateAsync(AmenityRequest request)
    {
        if (await _amenities.NameExistsAsync(request.Name))
        {
            throw new ConflictException("Amenity with this name already exists");
        }

        var amenity = _mapper.Map<Amenity>(request);
        await _amenities.AddAsync(amenity);
        return _mapper.Map<AmenityDto>(amenity);
    }

    public async Task<AmenityDto> UpdateAsync(Guid id, AmenityRequest request)
    {
        var amenity = await GetOrThrowAsync(id);
        if (await _amenities.NameExistsAsync(request.Name, id))
        {
            throw new ConflictException("Amenity with this name already exists");
        }

        _mapper.Map(request, amenity);
        await _amenities.UpdateAsync(amenity);
        return _mapper.Map<AmenityDto>(amenity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var amenity = await GetOrThrowAsync(id);
        await _amenities.DeleteAsync(amenity);
    }

    private async Task<Amenity> GetOrThrowAsync(Guid id)
        => await _amenities.GetByIdAsync(id) ?? throw new NotFoundException("Amenity not found");
}
