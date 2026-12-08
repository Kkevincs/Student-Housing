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
    public class AvailabilityController : Controller
    {
        private readonly AvailabilityService _service;

        public AvailabilityController(AvailabilityService service)
        {
            _service = service;
        }

        // My days for the next 30 days (days without a row are "available")
        [HttpGet("me")]
        public async Task<IActionResult> GetMine()
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(await _service.GetForStudent(studentId));
        }

        // Replaces my days for the next 30 days and re-plans the house's chores
        [HttpPut("me")]
        public async Task<IActionResult> SaveMine([FromBody] List<AvailabilityDto> days)
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(new { scheduled = await _service.SaveForStudent(studentId, days) });
        }
    }
}
