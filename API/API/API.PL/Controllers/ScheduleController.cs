using API.API.BLL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ScheduleController : Controller
    {
        private readonly ChoreScheduleService _service;

        public ScheduleController(ChoreScheduleService service)
        {
            _service = service;
        }

        // The planned chores of the caller's house, today + 30 days (an owner passes ?houseId=)
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? houseId)
        {
            int? house = await HouseOfCaller(houseId);
            if (house == null)
            {
                return BadRequest("You don't live in a house yet.");
            }
            DateTime from = DateTime.Today;
            return Ok(await _service.Get(house.Value, from, from.AddDays(ChoreScheduleService.Days)));
        }

        // Plans the chores again ("Re-plan" button): keeps what is planned, fills in the rest of the 30 days
        [HttpPost]
        public async Task<IActionResult> Replan([FromQuery] int? houseId)
        {
            int? house = await HouseOfCaller(houseId);
            if (house == null)
            {
                return BadRequest("You don't live in a house yet.");
            }
            return Ok(new { scheduled = await _service.TrySchedule(house) });
        }

        private async Task<int?> HouseOfCaller(int? houseId)
        {
            if (User.IsInRole("Owner"))
            {
                return houseId;
            }
            return await _service.HouseOf(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
        }
    }
}
