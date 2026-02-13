using Azure;

namespace WebApiDemo.Commons
{
    //Result<T> (for operations that return data)
    //Success → indicates if operation succeeded

    //Data → returned object (optional for Result<T>)

    //ErrorMessage → useful for logging and API responses
    public class Result<T>
    {
        public bool Success { get; private set; }  // true if operation succeeded
        public T? Data { get; private set; } // returned data (optional)
        public string? ErrorMessage { get; private set; } // error message if failed

        private Result(bool success, T? data = default, string? errorMessage = null)
        {
            Success = success;
            Data = data;
            ErrorMessage = errorMessage;
        }

        public static Result<T> Ok(T data) => new Result<T>(true, data);
        public static Result<T> Fail(string message) => new Result<T>(false, default, message);
    }

}
