using API.API.BLL;
using API.API.BLL.DTOs;
using API.API.BLL.Services;
using API.API.DAL.Models;
using API.API.DAL.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;   

namespace API.API.PL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HueAuthController : Controller
    {
        private readonly HueAuthClient _hueAuthClient;
        private readonly HueConnectionRepository _hueConnectionRepository;
        private readonly RoomRepository _roomRepository;
        private readonly IDataProtector _houseProtector;
        private readonly HueConnectionService _hueConnectionService;


        public HueAuthController (HueAuthClient hueAuthClient, HueConnectionRepository hueConnectionRepository, RoomRepository roomRepository, IDataProtectionProvider dataProtectionProvider, HueConnectionService hueConnectionService)
        {
            _hueAuthClient = hueAuthClient;
            _hueConnectionRepository = hueConnectionRepository;
            _roomRepository = roomRepository;
            _houseProtector = dataProtectionProvider.CreateProtector("HueHouse");
            _hueConnectionService = hueConnectionService;
        }

        [HttpGet("connect")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> ConnectHue()
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var houseId = await _roomRepository.GetHouseIdAsync(studentId);

            var hueClientId = Environment.GetEnvironmentVariable("HUE_CLIENT_ID");
            var hueRedirectUri = Environment.GetEnvironmentVariable("HUE_REDIRECT_URI");

            var hueRedirectUriEscape = Uri.EscapeDataString(hueRedirectUri);

            var randomState = Guid.NewGuid().ToString();

            var url = $"https://api.meethue.com/v2/oauth2/authorize?client_id={hueClientId}&response_type=code&state={randomState}&redirect_uri={hueRedirectUriEscape}";

            Response.Cookies.Append("hue_state", randomState, new CookieOptions
            {
                HttpOnly = true,                      
                Secure = true,                         
                SameSite = SameSiteMode.Lax,             
                Expires = DateTimeOffset.Now.AddMinutes(10)   
            });

            Response.Cookies.Append("hue_house", _houseProtector.Protect(houseId.ToString()), new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.Now.AddMinutes(10)
            });

            return Ok(new { url = url });
        }
        [HttpGet("callback")]
        [AllowAnonymous]
        public async Task<IActionResult> CallbackHue(string? code, string? state, string? error)
        {
            if (error != null)
            {
                return Redirect("/smart_devices.html?hue=denied");
            }
            var savedState = Request.Cookies["hue_state"];
            var savedHouseId = Request.Cookies["hue_house"];


            if (state != savedState || state == null || savedHouseId == null)
            {
                return Redirect("/smart_devices.html?hue=error");

            }

            if (code == null)
            {
                return Redirect("/smart_devices.html?hue=error");
            }


            Response.Cookies.Delete("hue_state");
            Response.Cookies.Delete("hue_house");

            int houseId = int.Parse(_houseProtector.Unprotect(savedHouseId));

            var hueToken = await _hueAuthClient.ExchangeCodeAsync(code);
            if (hueToken == null)
            {
                return Redirect("/smart_devices.html?hue=error");
            }
            var appKey = await _hueAuthClient.AppKeyAsync(hueToken.AccessToken);
            if (appKey == null)
            {
                return Redirect("/smart_devices.html?hue=error");
            }

            var connection = new HueConnection
            {
                HouseId = houseId,
                AccessToken = hueToken.AccessToken,
                RefreshToken = hueToken.RefreshToken,
                AppKey = appKey,
                ExpiresAt = DateTime.Now.AddSeconds(hueToken.ExpiresIn)
            };

            await _hueConnectionRepository.SaveConnectionAsync(connection);

            return Redirect("/smart_devices.html?hue=connected");

        }

        [HttpGet("status")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetHueStatus()
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var connection = await _hueConnectionService.GetForStudentAsync(studentId);
            return Ok(new { connected = connection != null });
        }
    }
}
