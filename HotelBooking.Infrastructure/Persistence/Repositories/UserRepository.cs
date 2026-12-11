using HotelBooking.Application.DTOs;
using HotelBooking.Application.DTOs.Users;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public Task<User?> GetByEmailAsync(string email)
        => Db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExistsAsync(string email)
        => Db.Users.AnyAsync(u => u.Email == email);

    public async Task<PagedResult<User>> GetPagedAsync(UserFilter filter)
    {
        var query = Db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.search))
        {
            var s = filter.search.Trim();
            query = query.Where(u => u.Email.Contains(s) || u.FirstName.Contains(s) || u.LastName.Contains(s));
        }
        if (filter.role.HasValue)
            query = query.Where(u => u.Role == filter.role.Value);
        if (filter.isEmailConfirmed.HasValue)
            query = query.Where(u => u.IsEmailConfirmed == filter.isEmailConfirmed.Value);
        if (filter.createdFrom.HasValue)
            query = query.Where(u => u.CreatedAt >= filter.createdFrom.Value);
        if (filter.createdTo.HasValue)
            query = query.Where(u => u.CreatedAt <= filter.createdTo.Value);

        return await query
            .OrderByDescending(u => u.CreatedAt)
            .ToPagedResultAsync(filter.page, filter.pageSize);
    }
}
