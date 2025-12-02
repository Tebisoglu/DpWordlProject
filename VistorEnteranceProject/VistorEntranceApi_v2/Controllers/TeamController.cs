using Business;
using Dto;
using Entity;
using IBusiness;
using Microsoft.AspNetCore.Mvc;

namespace VistorEntranceApi_v2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamBus _teamBus;

        public TeamController(ITeamBus teamBus)
        {
            _teamBus = teamBus;
        }

        // GET: api/all
        [HttpGet("all")]
        [ProducesResponseType(typeof(TeamViewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllTeams()
        {
            try
            {
                var teams = await _teamBus.GetAllTeams();
               
                return Ok(teams);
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
    }
}

