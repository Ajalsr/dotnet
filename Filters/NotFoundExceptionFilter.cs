using System;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace PipelineLab.Filters;

public class NotFoundExceptionFilter: IExceptionFilter
{
    
    public void OnException(ExceptionContext context)
    {
      if (context.Exception is not KeyNotFoundException)
        {
            return;
        }

        context.Result = new NotFoundObjectResult(new { message = "Filter: not found" });

        context.ExceptionHandled = true;
    }
}
