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
    public class AssignmentController : Controller
    {
        private readonly AssignmentService _service;
        private readonly ChoreScheduleService _schedule;

        public AssignmentController(AssignmentService service, ChoreScheduleService schedule)
        {
            _service = service;
            _schedule = schedule;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        // The assignments of the caller's house (an owner passes ?houseId=)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? houseId) {
            int? house = User.IsInRole("Owner")
                ? houseId
                : await _schedule.HouseOf(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            if (house == null)
            {
                return Ok(new List<GetAssigmentDto>());
            }
            return Ok(await _service.GetByHouseId(house.Value));
        }

        // I did my chore: it waits for a housemate to check it
        [Authorize(Roles = "Student")]
        [HttpPut("{id}/done")]
        public async Task<IActionResult> MarkDone(int id)
        {
            string? error = await _service.MarkDone(id, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            return error == null ? Ok() : BadRequest(error);
        }

        // A housemate approves it: done, and the points go to the one who did it
        [Authorize(Roles = "Student")]
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            string? error = await _service.Approve(id, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            return error == null ? Ok() : BadRequest(error);
        }

        // A housemate rejects it: back on the to-do list
        [Authorize(Roles = "Student")]
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            string? error = await _service.Reject(id, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            return error == null ? Ok() : BadRequest(error);
        }

        // Creating, deleting and freely editing assignments is for owners only:
        // students go through the schedule and done / approve / reject, so nobody can tick their own chore off.
        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateAssignmentDto assignment) {
            await _service.Create(assignment);
            return Ok();
        }
        [Authorize(Roles = "Owner")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
          await _service.Delete(id);
          return Ok();
        }

        [Authorize(Roles = "Owner")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(GetAssigmentDto getAssigmentDto) {
            await _service.Update(getAssigmentDto);
            return Ok();
        }
    }
}
