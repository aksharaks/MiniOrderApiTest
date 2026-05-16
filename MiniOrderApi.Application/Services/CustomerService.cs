using MiniOrderApi.Application.DTO;
using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.Services
{
    public class CustomerService : ICustomerService
    {

        private readonly IUnitOfWork _unit;

        public CustomerService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public async Task<IEnumerable<CustomerCreateDto>> GetAll()
        {
            var customers = await _unit.Customers.GetAll();

            return customers.Select(c => new CustomerCreateDto
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                Email = c.Email
            });
        }

        public async Task<CustomerCreateDto> GetById(int id)
        {
            var customer = await _unit.Customers.GetById(id);

            if (customer == null)
                throw new Exception("Customer not found");

            return new CustomerCreateDto
            {
                CustomerId = customer.CustomerId,
                Name = customer.Name,
                Email = customer.Email
            };
        }

        public async Task<CustomerCreateDto> Create(CustomerCreateDto dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email
            };

            await _unit.Customers.Add(customer);

            await _unit.SaveAsync();

            return new CustomerCreateDto
            {
                CustomerId = customer.CustomerId,
                Name = customer.Name,
                Email = customer.Email
            };
        }

        public async Task<IEnumerable<OrderResponseDto>> GetCustomerOrders(int customerId)
        {
            var customer = await _unit.Customers.GetById(customerId);

            if (customer == null)
                throw new Exception("Customer not found");

            var orders = await _unit.Orders.GetCustomerOrders(customerId);

            return orders.Select(o => new OrderResponseDto
            {
                OrderId = o.OrderId,
                OrderDate = o.OrderDate,

                Items = o.Items.Select(i => new OrderItemResponseDto
                {
                    OrderItemId = i.OrderItemId,
                    Quantity = i.Quantity,

                    Product = new ProductDto
                    {
                        ProductId = i.Product.ProductId,
                        ProductName = i.Product.ProductName,
                        Price = i.Product.Price
                    }

                }).ToList()
            });
        }
    }
}