using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalesDetails.DTOs.SalesDetDTO;
using SalesDetails.Services.Interfaces;

namespace SalesDetails.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesDetailsController : ControllerBase
    {

        private readonly ISaleDetaisls _service;
        public SalesDetailsController(ISaleDetaisls service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data); 
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _service.GetById(id);

            if (data == null)
                return NotFound(); 

            return Ok(data);
        }


        [HttpPost("{headerId}")]
        public async Task<IActionResult> Create(int headerId, SalesDetailCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); 

            var result = await _service.Create(headerId, dto);

            if (result == null)
                return NotFound("SalesHeader not found"); 

            return CreatedAtAction(nameof(Get), new { id = result.Id }, result); 
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SalesDetailCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _service.Update(id, dto);

            if (!success)
                return NotFound(); 

            return NoContent(); 
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.Delete(id);

            if (!success)
                return NotFound(); 

            return NoContent(); 
        }
    }
}

