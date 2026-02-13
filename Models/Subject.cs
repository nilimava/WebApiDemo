namespace WebApiDemo.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string SubjectDescription { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
