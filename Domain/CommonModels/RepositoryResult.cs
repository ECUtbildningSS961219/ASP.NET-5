namespace Domain.CommonModels
{
    public class RepositoryResult<T>
    {
        public bool Succeeded { get; set; }
        public int StatusCode { get; set; }
        public string? Error { get; set; }
        public T? Result { get; set; }

        public static RepositoryResult<T> Success(T? result, int statusCode = 200)
        {
            return new RepositoryResult<T>
            {
                Succeeded = true,
                StatusCode = statusCode,
                Result = result
            };
        }

        public static RepositoryResult<T> Fail(int statusCode, string error)
        {
            return new RepositoryResult<T>
            {
                Succeeded = false,
                StatusCode = statusCode,
                Error = error
            };
        }
    }
}
