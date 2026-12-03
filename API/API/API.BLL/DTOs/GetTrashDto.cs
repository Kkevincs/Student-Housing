namespace API.API.BLL.DTOs
{
    public class GetTrashDto
    {
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public int DaysTillDate { get; set; }
        public int? TotalThisYear { get; set; }
    }
}
