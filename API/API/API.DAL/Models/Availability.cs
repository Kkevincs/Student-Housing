using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Repository.Models
{
    // A student's wish for one day, used when the chores are scheduled.
    // Days without a row are "available".
    [Index(nameof(StudentId), nameof(Date), IsUnique = true)]
    public class Availability
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student StudentNav { get; set; }
        public DateTime Date { get; set; }
        // "Unavailable" (never a chore that day), "Undesired" (rather not) or "Desired" (rather yes)
        public string Type { get; set; }
    }
}
