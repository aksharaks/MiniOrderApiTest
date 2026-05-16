using Microsoft.EntityFrameworkCore;
using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Domain.Entities;
using MiniOrderApi.Infrastructure.Data;
using System.Linq.Expressions;

namespace MiniOrderApi.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<T>> GetAll()
            => await _context.Set<T>().ToListAsync();

        public async Task<T?> GetById(int id)
            => await _context.Set<T>().FindAsync(id);

        public async Task Add(T entity)
            => await _context.Set<T>().AddAsync(entity);

      
        public async Task<IEnumerable<T>> Find(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>()
                                 .Where(predicate)
                                 .ToListAsync();
        }


        public async Task<IEnumerable<Order>> GetCustomerOrders(int customerId)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .ToListAsync();
        }


    }
}