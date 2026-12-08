using API.API.BLL.DTOs;
using API.API.BLL.Services;
using API.Repository.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChoreController : Controller
    {
        private readonly ChoreService _service;
        private readonly ChoreScheduleService _schedule;

        public ChoreController(ChoreService service, ChoreScheduleService schedule)
        {
            _service = service;
            _schedule = schedule;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        // The chores of the caller's house (an owner passes ?houseId=)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? houseId)
        {
            int? house = User.IsInRole("Owner")
                ? houseId
                : await _schedule.HouseOf(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            if (house == null)
            {
                return Ok(new List<Chore>());
            }
            return Ok(await _service.GetByHouseId(house.Value));
        }

        // A student adds a chore to their own house; it is planned in right away.
        // scheduled = false when the planning failed (the chore is still saved).
        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateChoreDto chore)
        {
            chore.StudentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            chore.HouseId = await _schedule.HouseOf(chore.StudentId.Value);
            if (chore.HouseId == null)
            {
                return BadRequest("You don't live in a house yet.");
            }
            return Ok(new { scheduled = await _service.Create(chore) });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(GetChoreDto chore)
        {
            return Ok(new { scheduled = await _service.Update(chore) });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(new { scheduled = await _service.Delete(id) });
        }
    }
}
