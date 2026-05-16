using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Domain.Entities;

namespace MiniOrderApi.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<User> Users { get; }
        IGenericRepository<Order> Orders { get; }
        IGenericRepository<OrderItem> OrderItems { get; }
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Customer> Customers { get; }

        //SAVING DATABASE CHANGE
        Task<int> SaveAsync();
        //Task SaveChangesAsync();
    }
}
