using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmet_3Fcore.Models
{
    internal class Categories
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idCategories { get; set; }
        public string name { get; set; }
        public string discription { get; set; }
        //[ForeignKey(nameof(parentCategory))]
        public int? Id { get; set; }
        public Categories? parentCategory { get; set; }

        public ICollection<Categories> basicCategories { get; set; } = new HashSet<Categories>();
        public Courses coursess { get; set; }



    }
}
