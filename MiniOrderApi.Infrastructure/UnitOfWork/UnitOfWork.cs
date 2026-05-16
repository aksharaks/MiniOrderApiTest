using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Application.Services;
using MiniOrderApi.Domain.Entities;
using MiniOrderApi.Infrastructure.Data;
using MiniOrderApi.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MiniOrderApi.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AppDbContext _context;

        public IGenericRepository<User> Users { get; }
        public IGenericRepository<Customer> Customers { get; }
        public IGenericRepository<Product> Products { get; }
        public IGenericRepository<Order> Orders { get; }
        public IGenericRepository<OrderItem> OrderItems { get; }


        //reposITORY NEED DATABASE ACCESS
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new GenericRepository<User>(context);
            Customers = new GenericRepository<Customer>(context);
            Products = new GenericRepository<Product>(context);
            Orders = new GenericRepository<Order>(context);
            OrderItems = new GenericRepository<OrderItem>(context);
        }





        //THIS SAVSES DATABASE CHANGE
        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
       
    }
}