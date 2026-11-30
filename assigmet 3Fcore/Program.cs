using assigmet_3Fcore.Context;
using assigmet_3Fcore.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace assigmet_3Fcore
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using dbcontext dbcontext1 = new dbcontext();

            var insertinstructors = new Instructors()
            {
                FullName = "Nader",
                boi = "monter",
                EmailAddress = "nader.com",
                Datajoin =
                new DateTime(2017, 03, 2)
            };
            if(!await dbcontext1.instructors.AnyAsync(x=>x.FullName == insertinstructors.FullName))
            {
                dbcontext1.instructors.Add(insertinstructors);
                await dbcontext1.SaveChangesAsync();
            }
          
            else {
                var dubli = await dbcontext1.instructors.FirstOrDefaultAsync(x => x.FullName == insertinstructors.FullName);
                if(dubli!=null)
                {
                    Console.WriteLine($" Id : {dubli.idInstructors}");
                }
            
            }
            var insercouseexist = new Courses()
            {
                Title = "backend",
                description = "basics c#",
                level = "two",
                Price = 3000,
                PublidhedDate = new DateTime(2015, 02, 4),
            };
            if (await dbcontext1.courses.AnyAsync(x => x.iInstructorsId == insercouseexist.iInstructorsId || x.CaategoriesId ==
            insercouseexist.CaategoriesId))
            {
                dbcontext1.courses.Add(insercouseexist);
                await dbcontext1.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Not can Add this object .");
            }

            List<Student> studentsset = new()
            {
                new Student{Name="shahd",BirthDate=new DateTime(2024,06,3),Email="shahd.com"},
                new Student{Name="said",BirthDate=new DateTime(2025,06,3),Email="said.com"},
                new Student{Name="AlAA",BirthDate=new DateTime(2026,07,3),Email="AlAA.com"}
     
            };
           
            var selectName = studentsset.Select(r => r.Name).ToList();
            if (!await dbcontext1.students.AnyAsync(s=>selectName.Contains(s.Name)))
            {
                await dbcontext1.students.AddRangeAsync(studentsset);
                await dbcontext1.SaveChangesAsync();
            }
            else {
                var idess =await dbcontext1.students.Where(s => selectName.Contains(s.Name)).Select(x => x.idStudent).ToListAsync();
                foreach (var item in idess)
                {
                    Console.WriteLine(item);
                }

            }

            var searchcours = await dbcontext1.courses.FirstAsync(x => x.idCourses == 2);
            if(searchcours!=null)
            {
                Console.WriteLine($"{searchcours.idCourses}_{searchcours.Title}_{searchcours.Price}_{searchcours.level}");
            }
            var searchcoursusetitle = await dbcontext1.courses.FirstOrDefaultAsync(x => x.Title == "basics");
            if (searchcours != null)
            {
                Console.WriteLine($"{searchcoursusetitle.idCourses}_{searchcoursusetitle.Title}_{searchcoursusetitle.Price}_{searchcoursusetitle.level}");
            }

            var Filtercources = dbcontext1.courses.Where(x => x.Price >= 2000 || x.Price <= 3000).OrderByDescending(s=>s.Price);
            if(Filtercources!=null)
            {
                foreach (var item in Filtercources)
                {
                    Console.WriteLine($"title: {item.Title}-level: {item.level}_Price: {item.Price}");
                    Console.WriteLine("==================================================");
                }
            }
            //dbcontext1.students.Select(x => x.idStudent) == dbcontext1.enrollMentsBetweenstudentandCourses.Select(x => x.StudenttId)
            //List<>
            if (dbcontext1.enrollMentsBetweenstudentandCourses!=null)
            {
                var studdentId = dbcontext1.enrollMentsBetweenstudentandCourses.Select(x => x.StudenttId)
                     .Distinct()
                     .ToList();
                foreach (var item3 in studdentId)
                {
                    Console.WriteLine($"student Ides: {item3}");
                }
                var enrrollements = await dbcontext1.enrollMentsBetweenstudentandCourses.ToListAsync();
                foreach (var item in enrrollements)
                {
                    await dbcontext1.Entry(item).Reference(e => e.student).LoadAsync();
                    if(item.student!=null)
                    {
                        Console.WriteLine($"student : {item.student}");
                    }
                }
            }
            //update
            var Newcources = await dbcontext1.courses.FindAsync(1);
            Newcources.Price = 5500;
            await dbcontext1.SaveChangesAsync();
            //end




        }
    }
}
