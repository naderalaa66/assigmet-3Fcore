using assigmet_3Fcore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmet_3Fcore.Context
{
    internal class dbcontext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Online Learning Platform;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categories>().HasOne(x => x.parentCategory)
                .WithMany(s => s.basicCategories)
                .HasForeignKey(f => f.Id)
                .OnDelete(DeleteBehavior.Restrict)
                 ;
            modelBuilder.Entity<Categories>().HasData(
                new Categories{  idCategories=1,name = "Programming",discription = "Top level"},
                new Categories { idCategories = 2,name ="Database" ,discription="secondlevel",Id=1},
                new Categories { idCategories = 3, name = "Asp.Net", discription = "threetlevel", Id = 2 },
                new Categories { idCategories = 4, name = "Asp.Net.core", discription = "threetleveldoubliction", Id = 2 },
                new Categories { idCategories = 5, name = "oop", discription = "threetleveldoubliction", Id = 3 }
                );
            modelBuilder.Entity<Instructors>().HasData(new Instructors {
                idInstructors = 1,
                FullName ="Ahmed",EmailAddress="ahmed.com",boi="backed instractor",
                Datajoin=new DateTime(2014,03,7)},
                new Instructors
                {
                    idInstructors=2,
                    FullName = "samir",
                    EmailAddress = "samir.com",
                    boi = "FrontEnd instractor",
                    Datajoin = new DateTime(2020 ,08 , 12)
                },
                new Instructors
                {
                    idInstructors = 3,
                    FullName = "Mahmoud",
                    EmailAddress = "Mahmoud.com",
                    boi = "Data analynais instractor",
                    Datajoin = new DateTime(2024, 04 , 7)
                }
                );
            modelBuilder.Entity<Courses>().HasData(new Courses
            {
                idCourses=1,
                Title = "basics",
                description = "learning Fundamintals of C#",
                level = "one",
                Price = 4000,
                PublidhedDate = new DateTime(2025,12 , 4)
                ,iInstructorsId=3
                ,
                CaategoriesId = 1
            },
                new Courses
                {
                    idCourses = 2,
                    Title = "oop",
                    description = "learning class of C#",
                    level = "two",
                    Price = 6000,
                    PublidhedDate = new DateTime(2026,03 ,4)
                    ,
                    iInstructorsId = 2
                    ,
                    CaategoriesId = 2
                },
                 new Courses
                 {
                     idCourses = 3,
                     Title = "sql",
                     description = "learning Databas of C#",
                     level = "one",
                     Price = 4000,
                     PublidhedDate = new DateTime(2026,04,4)
                     ,
                     iInstructorsId = 1
                     ,
                     CaategoriesId = 3
                 },
                  new Courses
                  {
                      idCourses = 4,
                      Title = "sQl2",
                      description = "learning Database of C#",
                      level = "two",
                      Price = 5000,
                      PublidhedDate = new DateTime(2026,05,4)
                      ,
                      iInstructorsId = 2
                      ,
                      CaategoriesId = 4
                  },
                   new Courses
                   {
                       idCourses = 5,
                       Title = "sql3",
                       description = "learning Database of C#",
                       level = "three",
                       Price = 5000,
                       PublidhedDate = new DateTime(2026,06,5)
                       ,
                       iInstructorsId = 3
                       ,
                       CaategoriesId = 5
                   }
                    );


        }



        public DbSet<Categories> categories { get; set; }
        public DbSet<Courses> courses { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<Instructors> instructors { get; set; }
        public DbSet<EnrollMentsBetweenstudentandCourses> enrollMentsBetweenstudentandCourses { get; set; }






    }
}
