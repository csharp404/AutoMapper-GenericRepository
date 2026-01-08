using Microsoft.EntityFrameworkCore;
using WebApplication15.Data;
using WebApplication15.Interfaces;

namespace WebApplication15.Repository
{
    public class Repository<T>(ApplicationDbContext context) : IRepository<T> where T : class
    {
        public async Task AddAsync(T entity)
        {
            await context.Set<T>().AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await context.Set<T>().FindAsync(id);
        }

        public Task UpdateAsync(T entity)
        {
            context.Set<T>().Update(entity);
            context.SaveChangesAsync();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var result = context.Set<T>().Find(id);
            if (result != null)
            {
                context.Set<T>().Remove(result);
                context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }
    }
}