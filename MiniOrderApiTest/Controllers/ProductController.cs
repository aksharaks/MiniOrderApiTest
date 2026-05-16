using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniOrderApi.Application.DTO;
using MiniOrderApi.Application.Interfaces;
using MiniOrderApi.Application.Services;
using MiniOrderApi.Domain.Entities;
using MiniOrderApi.Infrastructure.Data;

namespace MiniOrderApiTest.Controllers
{


    //[Authorize]
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }

        [HttpPost]
        public async Task<IActionResult> Post(Product product)
        {
            return Ok(await _service.Create(product));
        }
    }
}


