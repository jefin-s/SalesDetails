using Microsoft.AspNetCore.Mvc;
using SalesDetails.DTOs.SalesHeaderDTO;
using SalesDetails.Services.Interfaces;

namespace SalesDetails.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesHeaderController : ControllerBase
    {
        private readonly IItemServices _service;

        public SalesHeaderController(IItemServices service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _service.GetById(id);
            if (data == null) return NotFound();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SalesHeaderCreateDto dto)
        {
            var result = await _service.Create(dto);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.Delete(id);
            if (!success) return NotFound();

            return NoContent();
        }
    }
}