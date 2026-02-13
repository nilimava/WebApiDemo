using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApiDemo.Commons;
using WebApiDemo.Models;
using WebApiDemo.Repositories;

namespace WebApiDemo.Services
{
    public class StudentService
    {
        //Use logging in service layer, not in controller
        //Services:logs exceptions, optionally returns Result objects
        //Service==>(structured error) Logging + should use Result Pattern(for consistent success/failure i.e structured Result responses)
        //Instead of throw;(for rethrowing same exception and let controller handle it /return true/false/null

        //why Result Pattern is recommended?
        //1.Do NOT throw exceptions for expected flow (like not found or validation errors).
        //why?
        //Controller must wrap/catch every call in try-catch.
        //Exceptions are expensive for control flow.

        //2.Do NOT return bare true/false/null — it’s ambiguous. 
        //why? Bcz
        //Controller has no idea why deletion failed — not found or DB error?
        //Harder to return proper HTTP error messages.

        //Solution:Use Result pattern(recommended) in service layer
        //1.Service returns a clear status + optional error message.
        //So the caller(controller) doesn’t need exceptions to check success.
        //now,Controller can map Success → 204, Fail → 404/500, etc.


        private readonly IStudentRepository _repo;
        private readonly ILogger<StudentService> _logger;
        public StudentService(IStudentRepository repo, ILogger<StudentService> logger)
        {
            _repo = repo;
            _logger = logger;
        }
        //You return a Result object that represents:
        //1.Status:Whether the operation succeeded or failed

        //2.Data:Optional data(e.g., the student)

        //3.Message:Optional error message(Provides user-friendly messages or logging info)

        //so,Caller can immediately check Success without try-catch
        //All service methods return the same type

        ////Benefits:
        //1.Consistency – all services return a predictable object with Success and ErrorMessages
        //2.No exceptions for expected failures – e.g., not-found, validation errors, duplicates.
        //3.Logging separated from HTTP responses – service logs errors, controller decides response code.
        //4.Better testing – you can assert Success and Data without handling exceptions.
        //5.Can be extended to Result<T, E> or include error codes
        //6.Simplifies unit testing (no exceptions to assert)
        //Works great with HTTP APIs, because you can map Success → 200, Fail → 4xx/5xx
        public async Task<Result<IEnumerable<Student>>> GetAllStudentsAsync()
        {
            try
            {
                var students = await _repo.GetAllAsync();
                return Result<IEnumerable<Student>>.Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all students");
                return Result<IEnumerable<Student>>.Fail("Failed to fetch students");
            }
        }

        public async Task<Result<Student>> GetStudentByIdAsync(int id)
        {
            try
            {
                var student = await _repo.GetByIdAsync(id);
                if (student == null)
                    return Result<Student>.Fail($"Student with Id={id} not found");

                return Result<Student>.Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching student with Id={StudentId}", id);
                return Result<Student>.Fail("Failed to fetch student");
            }
        }

        public async Task<Result<Student>> AddStudentAsync(Student student)
        {
            try
            {
                var added = await _repo.AddAsync(student);
                return Result<Student>.Ok(added);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding student {StudentName}", student.FirstName);
                return Result<Student>.Fail("Failed to add student");
            }
        }

        public async Task<Result> UpdateStudentAsync(Student student)
        {
            try
            {
                if (!await _repo.ExistsAsync(student.StudentId))
                    return Result.Fail($"Student with Id={student.StudentId} not found");

                await _repo.UpdateAsync(student);
                return Result.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student {StudentId}", student.StudentId);
                return Result.Fail("Failed to update student");
            }
        }

        public async Task<Result> DeleteStudentAsync(int id)
        {
            try
            {
                var student = await _repo.GetByIdAsync(id);
                if (student == null)
                    return Result.Fail($"Student with Id={id} not found");

                await _repo.DeleteAsync(id);
                return Result.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student {StudentId}", id);
                return Result.Fail("Failed to delete student");
            }
        }


        // Get a single student by Id


        //public async Task<bool> UpdateStudentAsync(Student student)
        //{
        //    try
        //    {
        //        await _repo.UpdateAsync(student);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"Error updating student with Id={student.StudentId}");
        //        return false;
        //        // Rethrow the same exception so the controller can handle it 
        //       // throw;
        //        //throw==>rethrows the exact same exception with its original stack trace
        //        //It does not create a new exception.
        //        //This lets higher layers (e.g., controller) know something went wrong.
        //        //Controller can catch it and return a proper HTTP response.
        //        //You don’t swallow the exception, which would hide bugs.
        //        //Use when You want higher layers (controller, middleware) to handle exceptions, logging is done in service.
        //        //logs the error but keeps the exception alive.
        //        //Without throw;, exceptions would be swallowed, hiding real errors.
        //    }
        //}

    }
}

