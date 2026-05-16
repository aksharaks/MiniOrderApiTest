using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unit;

        public ProductService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public async Task<IEnumerable<Product>> GetAll()
        {
            return await _unit.Products.GetAll();
        }

        public async Task<Product> Create(Product product)
        {
            await _unit.Products.Add(product);

            await _unit.SaveAsync();

            return product;
        }
    }
}