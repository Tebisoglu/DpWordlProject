using Dto;
using Entity;
using IBusiness;
using Microsoft.AspNetCore.Mvc;

namespace VistorEntranceApi_v2.ControllersS
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitorEntryController : ControllerBase
    {
        private readonly IVisitorEntryBus _visitorEntryBus;

        public VisitorEntryController(IVisitorEntryBus visitorEntryBus)
        {
            _visitorEntryBus = visitorEntryBus;
        }

        // POST: api/visitorentry/checkin
        [HttpPost("checkin")]
        [ProducesResponseType(typeof(VisitorEntryEntity), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CheckIn([FromBody] VisitorEntryAddDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var viewDto = await _visitorEntryBus.CheckInVisitorAsync(request);

                // Başarılıysa 201 Created döndür ve yeni oluşturulan kaynağın kendisini göster
                return Ok(viewDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Unexcpected error occurred!" });
            }
        }

        // GET: api/visitorentry/summary/{id}
        [HttpGet("summary/{id}")]
        [ProducesResponseType(typeof(VisitorEntryViewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCheckInSummary(Guid id)
        {
            // Bu metot, sadece CreatedAtAction'ın çalışması için placeholder'dır.
            return NotFound();
        }
    }
}

