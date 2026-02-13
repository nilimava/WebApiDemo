using Microsoft.EntityFrameworkCore;
using WebApiDemo.Models;

namespace WebApiDemo.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {

        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //student--->course (M:1)

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.CourseId);

            //Student --->Address(1-1 or 1-0)

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Address)
                .WithOne(a => a.Student)
                .HasForeignKey<Address>(a => a.StudentId);

            modelBuilder.Entity<Subject>().HasData(
              new Subject() { SubjectId = 1, SubjectName = "Cloud", SubjectDescription = "About cloud" },
              new Subject() { SubjectId = 2, SubjectName = "Asp.Net basics", SubjectDescription = "Asp.net basics demo" },
              new Subject() { SubjectId = 3, SubjectName = "Angular", SubjectDescription = "Frontend technology" }
                );

            modelBuilder.Entity<Course>().HasData(

                new Course() { CourseId = 10, CourseName = "Java Advanced Programming" },
                new Course() { CourseId = 20, CourseName = "DotNet Technology Basics" }

                );


            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 101, FirstName = "Raju", LastName = "Vadarevu", DateOfBirth = new DateTime(1995, 5, 10), CourseId = 10 },
                new Student { StudentId = 102, FirstName = "Nilima", LastName = "Mangsule", DateOfBirth = new DateTime(1997, 8, 10), CourseId = 20 },
                new Student { StudentId = 103, FirstName = "Gargi", LastName = "Shirke", DateOfBirth = new DateTime(2000, 5, 10), CourseId = 20 }
                );
            modelBuilder.Entity<Address>().HasData(
                new Address() { AddressId = 1, StudentId = 101, AddressLine1 = "A1", AddressLine2 = "A2", City = "Pune", State = "Maha", PostalCode = "xyz" },
                new Address() { AddressId = 2, StudentId = 102, AddressLine1 = "S1", AddressLine2 = "S2", City = "Mumbai", State = "Maha", PostalCode = "pqr" }
                );

            modelBuilder.Entity<Subject>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Subjects)
                .UsingEntity(j => j.HasData(
                    new { SubjectsSubjectId = 1, CoursesCourseId = 10 },
                    new { SubjectsSubjectId = 1, CoursesCourseId = 20 },
                    new { SubjectsSubjectId = 2, CoursesCourseId = 20 }
                ));
        }
    }
}
