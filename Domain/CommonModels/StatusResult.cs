using Domain.Models;

namespace Domain.CommonModels;

    public class StatusResult<T> : ServiceResult
    {
        public T? Result { get; set; }
    }


