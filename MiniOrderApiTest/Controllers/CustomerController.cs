using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniOrderApi.Application.DTO;
using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Domain.Entities;
using MiniOrderApi.Infrastructure.Data;


namespace MiniOrderApiTest.Controllers
{

    //[Authorize]
    [Route("api/customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }

        [HttpPost]
        public async Task<IActionResult> Post(CustomerCreateDto dto)
        {
            return Ok(await _service.Create(dto));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        [HttpGet("{id}/orders")]
        public async Task<IActionResult> GetCustomerOrders(int id)
        {
            return Ok(await _service.GetCustomerOrders(id));
        }
    }




}

