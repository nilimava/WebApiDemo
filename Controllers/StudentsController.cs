using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using System;
using WebApiDemo.Models;
using WebApiDemo.Services;

namespace WebApiDemo.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //Controllers:maps service responses to HTTP responses
        //StudentsController=>Map Result object to HTTP Response
        //HTTP response mapping based on Result
        //Controller can map Success → 204, Fail → 404/500, etc.
        //Consistent API responses for all CRUD operations

        //case 1:
        //If your service layer uses the Result pattern (returns Result or Result<T>):
        //You don’t need try-catch in the controller for normal flow.
        //Service handles logging and converts exceptions to Result objects.
        //Controller just reads Success and ErrorMessage to generate HTTP response.

        //case 2:
        //If your service layer throws exceptions(no Result pattern):
        //You should catch exceptions in the controller or rely on global exception middleware.
        //Controller can return proper HTTP status codes like 500.
        //This prevents unhandled exceptions from crashing the API.

        private readonly IStudentService _service;
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(IStudentService service, ILogger<StudentsController> logger)
        {
            _service = service;
            _logger = logger;
        }


        //Controller Example Without Try-Catch (Result Pattern)
        //Service already logged exceptions and returned a Result with error info.
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllStudentsAsync();
            if (!result.Success)
                return StatusCode(500, result.ErrorMessage);

            return Ok(result.Data);
        }
        //case 2:Controller Example With Try-Catch (Service Throws Exceptions using throw keyword)
        //[HttpGet("{id}")]
        //public async Task<IActionResult> Get(int id)
        //{
        //    try
        //    {
        //        var student = await _service.GetStudentByIdAsync(id);
        //        if (student == null) return NotFound();

        //        return Ok(student);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching student with Id={StudentId}", id);
        //        return StatusCode(500, "An unexpected error occurred");
        //    }
        //}


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetStudentByIdAsync(id);
            if (!result.Success) 
                return NotFound(result.ErrorMessage);

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Student student)
        {
            var result = await _service.AddStudentAsync(student);
            if (!result.Success) 
                return BadRequest(result.ErrorMessage);

            return CreatedAtAction(nameof(Get), new { id = result.Data!.StudentId }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Student student)
        {
            if (id != student.StudentId) return BadRequest("Student ID mismatch");

            var result = await _service.UpdateStudentAsync(student);
            if (!result.Success)
                return NotFound(result.ErrorMessage);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteStudentAsync(id);
            if (!result.Success)
                return NotFound(result.ErrorMessage);

            return NoContent();
        }

private void Delete()
        {
           
        }
    }
}

