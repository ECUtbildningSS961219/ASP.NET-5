using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.CommonModels;

public class ProjectResult : ServiceResult
{
}

public class ProjectResult<T> : ServiceResult
{
    public new T? Result { get; set; }
}