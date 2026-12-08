namespace API.API.BLL.DTOs
{
    public class GetChoreDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int TimesPerWeek { get; set; }
        public int EveryWeeks { get; set; }
        public int Point { get; set; }
    }
}
