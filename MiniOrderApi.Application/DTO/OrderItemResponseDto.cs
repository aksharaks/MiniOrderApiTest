using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.DTO
{
     public class OrderItemResponseDto
    {
        public int OrderItemId { get; set; }

        public int Quantity { get; set; }

        public ProductDto Product { get; set; }
    }
}
