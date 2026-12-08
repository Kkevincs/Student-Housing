using System.ComponentModel.DataAnnotations.Schema;

namespace API.Repository.Models
{
    public class Chore
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        // How often: TimesPerWeek times a week, every EveryWeeks weeks.
        // Weekly = 1/1, 2x a week = 2/1, daily = 7/1, every 2 weeks = 1/2, monthly = 1/4
        public int TimesPerWeek { get; set; }
        public int EveryWeeks { get; set; }
        public int Point { get; set; }
        public int? StudentId { get; set; }
        public Student StudentNav { get; set; }
        // The house the chore belongs to (the creator's house)
        public int? HouseId { get; set; }
        public House HouseNav { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Assignment> Assignments { get; set; }

    }
}
