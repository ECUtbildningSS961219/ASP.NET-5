using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.CommonModels;

    public class ServiceResult<T>
    {
        public bool Succeeded { get; set; }
        public int StatusCode { get; set; }
        public string? Error { get; set; }
        public T? Result { get; set; }

        public static ServiceResult<T> Success(T result, int statusCode = 200)
        {
            return new ServiceResult<T>
            {
                Succeeded = true,
                StatusCode = statusCode,
                Result = result
            };
        }

        public static new ServiceResult<T> Failure(string error, int statusCode = 400)
        {
            return new ServiceResult<T>
            {
                Succeeded = false,
                StatusCode = statusCode,
                Error = error
            };
        }
    }

    public class ServiceResult : ServiceResult<object>
    {
        public static ServiceResult Success(int statusCode = 200)
        {
            return new ServiceResult
            {
                Succeeded = true,
                StatusCode = statusCode
            };
        }

        public static new ServiceResult Failure(string error, int statusCode = 400)
        {
            return new ServiceResult
            {
                Succeeded = false,
                StatusCode = statusCode,
                Error = error
            };
        }
    }


