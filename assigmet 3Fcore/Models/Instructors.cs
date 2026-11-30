using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmet_3Fcore.Models
{
    internal class Instructors
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int idInstructors { get; set; }

        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string? boi { get; set; }
        public DateTime Datajoin { get; set; }

        public ICollection<Courses> Courses { get; set; } = new HashSet<Courses>();



    }
}
