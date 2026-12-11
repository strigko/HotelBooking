using HotelBooking.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Db;
    protected readonly DbSet<T> Set;

    public Repository(AppDbContext db)
    {
        Db = db;
        Set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id) => await Set.FindAsync(id);

    public async Task AddAsync(T entity)
    {
        await Set.AddAsync(entity);
        await Db.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity) => await Db.SaveChangesAsync();

    public async Task DeleteAsync(T entity)
    {
        Set.Remove(entity);
        await Db.SaveChangesAsync();
    }
}
