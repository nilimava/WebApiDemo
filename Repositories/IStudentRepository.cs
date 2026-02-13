using WebApiDemo.Models;

namespace WebApiDemo.Repositories
{
    public interface IStudentRepository
    {

        // Get all students
        Task<IEnumerable<Student>> GetAllAsync();

        // Get a single student by Id
        Task<Student> GetByIdAsync(int id);

        // Add a new student
        Task<Student> AddAsync(Student student);

        // Update existing student
        Task UpdateAsync(Student student);

        // Delete student by Id
        Task DeleteAsync(int id);

        // Check if student exists
        Task<bool> ExistsAsync(int id);


    }
}
