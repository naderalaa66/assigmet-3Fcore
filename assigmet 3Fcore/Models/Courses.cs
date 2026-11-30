using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmet_3Fcore.Models
{
    internal class Courses
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int idCourses { get; set; }

        public string Title { get; set; }
        public string? description { get; set; }
        public decimal Price { get; set; }
        public string level { get; set; }
        public DateTime? PublidhedDate { get; set; }
       

        [ForeignKey(nameof(Instructorsss))]
        public int iInstructorsId { get; set; }
        public Instructors Instructorsss { get; set; }

        [ForeignKey(nameof(Categoriesss))]
        public int CaategoriesId { get; set; }
        public Categories Categoriesss { get; set; }

        public ICollection<EnrollMentsBetweenstudentandCourses> EnrollMentsCource { get; set; } = new HashSet<EnrollMentsBetweenstudentandCourses>();

    }
}
