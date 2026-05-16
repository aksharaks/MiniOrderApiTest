using MiniOrderApi.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerCreateDto>> GetAll();

        Task<CustomerCreateDto> GetById(int id);

        Task<CustomerCreateDto> Create(CustomerCreateDto dto);

        Task<IEnumerable<OrderResponseDto>> GetCustomerOrders(int customerId);
    }
}
