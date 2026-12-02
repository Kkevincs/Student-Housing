using API.API.BLL.DTOs;
using API.API.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class TrashController : Controller
    {
        private readonly TrashService _service;

        public TrashController(TrashService service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTrashDto trash)
        {
            await _service.Create(trash);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(GetTrashDto trash)
        {
            await _service.Update(trash);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return Ok();
        }
    }
}