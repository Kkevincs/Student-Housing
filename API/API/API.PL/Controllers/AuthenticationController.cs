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
        public IActionResult GetDemo()
        {
            return Ok(new { student = _service.GetDemoLogin("student") != null, owner = _service.GetDemoLogin("owner") != null });
        }

        [AllowAnonymous]
        [HttpPost("demo/{role}")]
        public async Task<IActionResult> DemoLogin(string role)
        {
            var login = _service.GetDemoLogin(role);
            if (login == null)
                return NotFound();

            return await Login(login);
        }
    }
}
