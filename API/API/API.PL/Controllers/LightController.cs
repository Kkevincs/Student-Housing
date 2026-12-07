using API.API.BLL;
using API.API.BLL.DTOs;
using API.API.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Student")]
    public class LightController : Controller
    {
        private readonly Client _client;
        private readonly HueConnectionService _hueConnectionService;

        public LightController(Client client, HueConnectionService hueConnectionService)
        {
            _client = client;
            _hueConnectionService = hueConnectionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            var connection = await _hueConnectionService.GetForStudentAsync(studentId);

            if (connection == null)
            {
                return NotFound("Hue is not connected for this house.");
            }

            return Ok(await _client.GetLightsAsync(connection));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> SwitchLight(string id, [FromBody] bool wantedState)
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var connection = await _hueConnectionService.GetForStudentAsync(studentId);

            if (connection == null)
            {
                return NotFound("Hue is not connected for this house.");
            }

            bool accepted = await _client.SwitchLightAsync(connection, id, wantedState);
            if(accepted)
                return Ok();
            else
                return StatusCode(502);
        }

        [HttpPut("{id}/color")]
        public async Task<IActionResult> SwitchLight(string id, [FromBody] SetLightColorDto color)
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var connection = await _hueConnectionService.GetForStudentAsync(studentId);

            if (connection == null)
            {
                return NotFound("Hue is not connected for this house.");
            }   

            bool accepted = await _client.SetLightColorAsync(connection, id, color);
            if (accepted)
                return Ok();
            else
                return StatusCode(502);
        }
    }
}
