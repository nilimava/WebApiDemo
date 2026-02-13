namespace WebApiDemo.Commons
{
    //Void result: for operations that don’t return data
    public class Result
    {
        public bool Success { get; private set; }
        public string? ErrorMessage { get; private set; }

        private Result(bool success, string? errorMessage = null)
        {
            Success = success;
            ErrorMessage = errorMessage;
        }

        public static Result Ok() => new Result(true);
        public static Result Fail(string message) => new Result(false, message);
    }

}
