using System;
using Microsoft.AspNetCore.Mvc.Filters;
using PipelineLab.Services;

namespace PipelineLab.Filters;

public class AuditFilter:IAsyncActionFilter
{

    private readonly ILogger<AuditFilter> _logger;

    private readonly IScopedOp _scopedOp;

    public AuditFilter(IScopedOp scopedOp, ILogger<AuditFilter> logger)
    {
        _scopedOp = scopedOp;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        //var args = string.Join(", ", context.ActionArguments.Select(a => $"{a.Key}={a.Value}"));
        _logger.LogInformation("Audit {Action} scoped = {scopedOp}",context.ActionDescriptor.DisplayName,_scopedOp.Id);
        await next();
    }

    
}
