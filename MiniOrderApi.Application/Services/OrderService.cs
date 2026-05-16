using MiniOrderApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniOrderApi.Application.DTO;
using MiniOrderApi.Domain.Entities;


namespace MiniOrderApi.Application.Services
{
    public class OrderService : IOrderService
    {

        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task CreateOrder(OrderCreateDTO dto)
        {

            var customer = await _unitOfWork.Customers.GetById(dto.CustomerId);
            if (customer == null)
                throw new Exception("Invalid Customer");

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = DateTime.UtcNow,

            };

            await _unitOfWork.Orders.Add(order);
            await _unitOfWork.SaveAsync();

            foreach (var item in dto.Items)
            {
                var product = await _unitOfWork.Products.GetById(item.ProductId);
                if (product == null)
                    throw new Exception("Invalid Product");

                await _unitOfWork.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                });
            }

            await _unitOfWork.SaveAsync();
        }


        public async Task<IEnumerable<object>> GetOrders()
        {
            var orders = await _unitOfWork.Orders.GetAll();

            return orders.Select(o => new
            {
                o.OrderId,
                o.CustomerId,
                o.OrderDate
            });
        }
    }

}