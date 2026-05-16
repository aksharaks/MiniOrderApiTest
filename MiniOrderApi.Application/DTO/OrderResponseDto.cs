using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.DTO
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public List<OrderItemResponseDto> Items { get; set; }
    }
}
