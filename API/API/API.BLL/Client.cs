using API.API.BLL.DTOs;
using API.API.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Net.Http.Headers;
using Superpower;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Principal;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

namespace API.API.BLL
{
    public class Client
    {
        private HttpClient _HttpClient;

        public Client(HttpClient httpClient)
        {
            _HttpClient = httpClient;
            _HttpClient.BaseAddress = new Uri("https://api.meethue.com/route/clip/v2/resource/");
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string address, HueConnection connection) 
        {
            var request = new HttpRequestMessage(method, address);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", connection.AccessToken);
            request.Headers.Add("hue-application-key", connection.AppKey);
            return request;
        }

        public async Task<string> GetLightsAsync(HueConnection connection)
        {
            var request = CreateRequest(HttpMethod.Get, "light", connection);
            var response = await _HttpClient.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<bool> SwitchLightAsync(HueConnection connection, string id, bool wantedState)
        {
            var request = CreateRequest(HttpMethod.Put, $"light/{id}", connection);
            request.Content = JsonContent.Create(new { on = new { on = wantedState } });
            var response = await _HttpClient.SendAsync(request);
            return response.IsSuccessStatusCode;

        }

        public async Task<List<HueTemperatureItem>> GetTemperaturesAsync(HueConnection connection)
        {
            var request = CreateRequest(HttpMethod.Get, "temperature", connection);
            var response = await _HttpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return new List<HueTemperatureItem>();
            }
            var answer = await response.Content.ReadFromJsonAsync<HueTemperatureAnswer>();
            return answer.Data; 
        }

        public async Task<List<HueDeviceItem>> GetDevicesAsync(HueConnection connection)
        {
            var request = CreateRequest(HttpMethod.Get, "device", connection);
            var response = await _HttpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return new List<HueDeviceItem>();
            }
            var answer = await response.Content.ReadFromJsonAsync<HueDeviceAnswer>();
            return answer.Data;
        }

        public async Task<bool> SetLightColorAsync(HueConnection connection, string id, SetLightColorDto color)
        {
            var brightness = color.Brightness / 254.0 * 100;
            var request = CreateRequest(HttpMethod.Put, $"light/{id}", connection);

            if (color.ColorTemperature != null)
            {
                request.Content = JsonContent.Create(new
                {
                    on = new { on = color.On },
                    dimming = new { brightness = brightness },
                    color_temperature = new { mirek = color.ColorTemperature }
                });
            }
            else
            {
                request.Content = JsonContent.Create(new
                {
                    on = new { on = color.On },
                    dimming = new { brightness = brightness },
                    color = new { xy = new { x = color.ColorX, y = color.ColorY } }
                });
            }

            var response = await _HttpClient.SendAsync(request);

            return response.IsSuccessStatusCode;

        }

    }
}
