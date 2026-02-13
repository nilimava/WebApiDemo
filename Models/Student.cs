using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiDemo.Models
{
    public class Student
    {

        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public Address Address { get; set; }    
    }
}
