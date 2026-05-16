using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniOrderApi.Application.DTO;
using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Application.Services;
using MiniOrderApi.Domain.Entities;
using MiniOrderApi.Infrastructure.Data;

namespace MiniOrderApiTest.Controllers
{



    //[Authorize]
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrderCreateDTO dto)
        {
            await _service.CreateOrder(dto);

            return Ok(new
            {
                message = "Order Created Successfully"
            });
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var orders = await _service.GetOrders();

            return Ok(orders);
        }
    }
}

