using API.API.BLL.DTOs;
using API.API.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthenticationController : Controller
    {
        private readonly AuthenticationService _service;

        public AuthenticationController(AuthenticationService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            var result = await _service.Login(login);
            if (result == null)
                return Unauthorized();

            return Ok(new { token = result.Value.Token, role = result.Value.Role, mustChangePassword = result.Value.MustChangePassword });
        }

        // which demo buttons the login page should show
        [AllowAnonymous]
        [HttpGet("demo")]
        public async Task<IActionResult> GetDemo()
        {
            return Ok(await _service.GetDemoAccounts());
        }

        // who is owner, student1 or student2
        [AllowAnonymous]
        [HttpPost("demo/{who}")]
        public async Task<IActionResult> DemoLogin(string who)
        {
            var result = await _service.DemoLogin(who);
            if (result == null)
                return NotFound();

            return Ok(new { token = result.Value.Token, role = result.Value.Role, mustChangePassword = result.Value.MustChangePassword });
        }
    }
}
