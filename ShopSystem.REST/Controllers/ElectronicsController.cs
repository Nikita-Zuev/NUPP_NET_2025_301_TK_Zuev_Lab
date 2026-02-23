using Microsoft.AspNetCore.Mvc;
using ShopSystem.Common;
using ShopSystem.Infrastructure.Models;
using ShopSystem.REST.Models;

namespace ShopSystem.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElectronicsController : ControllerBase
    {
        private readonly ICrudServiceAsync<ElectronicModel> _service;

        public ElectronicsController(ICrudServiceAsync<ElectronicModel> service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.ReadAllAsync();
            return Ok(items);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.ReadAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ElectronicApiModel model)
        {
            var entity = new ElectronicModel
            {
                Id = Guid.NewGuid(),
                Title = model.Title,
                Price = model.Price,
                Brand = model.Brand,
                WarrantyMonths = model.WarrantyMonths,
                CategoryId = model.CategoryId
            };

            await _service.CreateAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _service.ReadAsync(id);
            if (item == null) return NotFound();

            await _service.RemoveAsync(item);
            return NoContent();
        }
    }
}