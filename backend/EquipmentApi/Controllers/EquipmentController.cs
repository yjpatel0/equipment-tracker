using EquipmentApi.Models;
using EquipmentApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        private readonly IEquipmentService _service;
        private readonly ILogger<EquipmentController> _logger;

        public EquipmentController(IEquipmentService service, ILogger<EquipmentController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/equipment
        [HttpGet]
        public async Task<ActionResult<List<Equipment>>> GetAll([FromQuery] string? status)
        {
            if (!string.IsNullOrEmpty(status))
            {
                return Ok(await _service.GetByStatusAsync(status));
            }
            return Ok(await _service.GetAllAsync());
        }

        // GET: api/equipment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Equipment>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
            {
                _logger.LogWarning("Equipment with id {Id} not found", id);
                return NotFound();
            }
            return Ok(item);
        }

        // POST: api/equipment
        [HttpPost]
        public async Task<ActionResult<Equipment>> Create([FromBody] EquipmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Equipment name is required.");
            }

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/equipment/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EquipmentDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        // DELETE: api/equipment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
