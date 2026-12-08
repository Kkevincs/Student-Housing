using System.ComponentModel.DataAnnotations.Schema;

namespace API.Repository.Models
{
    public class Assignment
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int ChoreId { get; set; }
        public int StudentId { get; set; }
        public Chore ChoreNav { get; set; }
        public Student StudentNav { get; set; }
        // The day the chore has to be done (filled in by the chore schedule)
        public DateTime Date { get; set; }
        // To do -> WaitingForCheck (the student pressed Done) -> Done (a housemate approved it, points given)
        public bool WaitingForCheck { get; set; }
        public bool Done { get; set; }
        // The housemate who approved it
        public int? CheckedById { get; set; }
    }
}
