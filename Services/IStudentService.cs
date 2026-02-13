using WebApiDemo.Commons;
using WebApiDemo.Models;

namespace WebApiDemo.Services
{
    public interface IStudentService
    {

        Task<Result<IEnumerable<Student>>> GetAllStudentsAsync();
        Task<Result<Student?>>  GetStudentByIdAsync(int id);
        Task<Result<Student?>> AddStudentAsync(Student student);
        Task<Result> DeleteStudentAsync(int id);
        Task<Result> UpdateStudentAsync(Student student);  
        Task<Result> IsStudentExitsAsync(int id);   

    }
}
