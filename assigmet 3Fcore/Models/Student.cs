using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmet_3Fcore.Models
{
    internal class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int idStudent { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public ICollection<EnrollMentsBetweenstudentandCourses> EnrollMentsStudent { get; set; } = new HashSet<EnrollMentsBetweenstudentandCourses>();

        public override string ToString()
        {
            return $" id:{idStudent}-Name:{Name}-Email:{Email}:BirthDate{BirthDate}";
            
        }
    }
}
