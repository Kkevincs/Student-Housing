namespace API.API.BLL.DTOs
{
    // One planned chore in the house calendar
    public class ScheduleItemDto
    {
        public int AssignmentId { get; set; }
        public DateTime Date { get; set; }
        public int ChoreId { get; set; }
        public string ChoreName { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public bool WaitingForCheck { get; set; }
        public bool Done { get; set; }
    }
}
