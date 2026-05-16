using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniOrderApi.Application.DTO;

namespace MiniOrderApi.Application.Interfaces
{
    public interface IOrderService
    {
        Task CreateOrder(OrderCreateDTO dto);

        Task<IEnumerable<object>> GetOrders();
    }
}
