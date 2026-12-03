using API.API.BLL;
using API.API.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Student")]
    public class TemperatureController : Controller
    {
        private readonly TemperatureService _service;
        private readonly HueConnectionService _hueConnectionService;

        public TemperatureController(TemperatureService service, HueConnectionService hueConnectionService)
        {
            _service = service;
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

            return Ok(await _service.GetTemperaturesAsync(connection));
        }

    }
}
