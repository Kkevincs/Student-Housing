namespace API.API.BLL.DTOs
{
    public class GetAssigmentDto
    {
        public int Id { get; set; }
        public int ChoreId { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public bool WaitingForCheck { get; set; }
        public bool Done { get; set; }
        public int? CheckedById { get; set; }
    }
}
