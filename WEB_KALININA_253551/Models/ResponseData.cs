namespace WEB_KALININA_253551.Models
{
    public class ResponseData<T>
    {
        public T? Data { get; set; }
        public bool Successfull { get; set; } = true;
        public string? ErrorMessage { get; set; }
        public bool IsSuccess { get; set; } 

        public bool Success()
        {
            return IsSuccess;
        }

        public static ResponseData<T> Success(T data) =>
            new() { Data = data };

        public static ResponseData<T> Error(string message, T? data = default) =>
            new() { Successfull = false, ErrorMessage = message, Data = data };
    }
}
