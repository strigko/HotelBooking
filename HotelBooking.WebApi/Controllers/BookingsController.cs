using HotelBooking.Application.DTOs.Bookings;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.WebApi.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        var created = await _bookingService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy([FromQuery] BookingFilter filter)
        => Ok(await _bookingService.GetMyAsync(filter));

    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> GetAll([FromQuery] BookingFilter filter)
        => Ok(await _bookingService.GetAllAsync(filter));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _bookingService.GetByIdAsync(id));

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
        => Ok(await _bookingService.CancelAsync(id));

    [HttpPost("{id:guid}/confirm")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Confirm(Guid id)
        => Ok(await _bookingService.ConfirmAsync(id));

    [HttpPost("{id:guid}/complete")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Complete(Guid id)
        => Ok(await _bookingService.CompleteAsync(id));
}
