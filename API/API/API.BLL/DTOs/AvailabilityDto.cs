namespace API.API.BLL.DTOs
{
    // One day in a student's availability: Type is "Unavailable", "Undesired" or "Desired"
    public class AvailabilityDto
    {
        public DateTime Date { get; set; }
        public string Type { get; set; }
    }
}
