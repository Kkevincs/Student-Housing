namespace API.API.BLL.DTOs
{
    // The JSON of the Timefold employee-scheduling service (our fork).
    // Students are the "employees" and every chore on a day is a "shift".
    // Dates are sent as text: "2026-12-14" and "2026-12-14T18:00:00".
    public class TimefoldEmployee
    {
        public string Name { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public List<string> UnavailableDates { get; set; } = new List<string>();
        public List<string> UndesiredDates { get; set; } = new List<string>();
        public List<string> DesiredDates { get; set; } = new List<string>();
    }

    public class TimefoldShift
    {
        public string Id { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public string Location { get; set; }
        public string RequiredSkill { get; set; }
        public TimefoldEmployee? Employee { get; set; }
        public bool Pinned { get; set; }
    }

    public class TimefoldSchedule
    {
        public List<TimefoldEmployee> Employees { get; set; } = new List<TimefoldEmployee>();
        public List<TimefoldShift> Shifts { get; set; } = new List<TimefoldShift>();
        public string? Score { get; set; }
        public string? SolverStatus { get; set; }
    }
}
