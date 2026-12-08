using API.API.BLL.DTOs;

namespace API.API.BLL
{
    // Talks to the Timefold employee-scheduling service (our fork, runs next to the API in docker-compose).
    // TIMEFOLD_URL = its address, e.g. http://timefold:8080/
    public class TimefoldClient
    {
        private HttpClient _HttpClient;

        public TimefoldClient(HttpClient httpClient)
        {
            _HttpClient = httpClient;
            _HttpClient.BaseAddress = new Uri(Environment.GetEnvironmentVariable("TIMEFOLD_URL") ?? "http://timefold:8080/");
        }

        // Starts solving, waits until Timefold is done (a few seconds) and returns the solved schedule.
        // Returns null when Timefold can't be reached or answers with an error.
        public async Task<TimefoldSchedule?> SolveAsync(TimefoldSchedule problem)
        {
            var start = await _HttpClient.PostAsJsonAsync("schedules", problem);
            if (!start.IsSuccessStatusCode)
            {
                return null;
            }
            string jobId = await start.Content.ReadAsStringAsync();

            // Poll the status every half second, at most 30 seconds
            for (int i = 0; i < 60; i++)
            {
                await Task.Delay(500);
                var status = await _HttpClient.GetFromJsonAsync<TimefoldSchedule>($"schedules/{jobId}/status");
                if (status?.SolverStatus == "NOT_SOLVING")
                {
                    break;
                }
            }

            var result = await _HttpClient.GetAsync($"schedules/{jobId}");
            if (!result.IsSuccessStatusCode)
            {
                return null;
            }
            return await result.Content.ReadFromJsonAsync<TimefoldSchedule>();
        }
    }
}
