namespace API.API.DAL.Models
{
    public class Trash
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public int DaysTillDate { get; set; }
        public int? TotalThisYear { get; set; }
    }
}
