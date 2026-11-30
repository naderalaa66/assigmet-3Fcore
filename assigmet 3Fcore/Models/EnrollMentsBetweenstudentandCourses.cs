using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmet_3Fcore.Models
{
    [PrimaryKey(nameof(StudenttId),nameof(CoursesId))]
    internal class EnrollMentsBetweenstudentandCourses
    {
        [ForeignKey(nameof(student))]
        public  int  StudenttId { get; set; }
        public Student student { get; set; }


        [ForeignKey(nameof(Coursess))]
        public int CoursesId { get; set; }
        public Courses Coursess { get; set; }
    }
}
