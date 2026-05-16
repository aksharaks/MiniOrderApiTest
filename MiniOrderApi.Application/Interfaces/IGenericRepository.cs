using MiniOrderApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.Interfaces
{
    public interface IGenericRepository<T > where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task Add(T entity);


        // ✅ REQUIRED for filtering


        //find or filterdATA
        Task<IEnumerable<T>> Find(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<Order>> GetCustomerOrders(int customerId);
    }
}