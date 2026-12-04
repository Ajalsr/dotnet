using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PipelineLab.Filters;

public class ActionTimingFilter : IAsyncActionFilter
{

    private readonly ILogger<ActionTimingFilter> _logger; 

    public ActionTimingFilter(ILogger<ActionTimingFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var sw = Stopwatch.StartNew();
        var executed = await next();
        sw.Stop();
        _logger.LogInformation("{Action} executed in {ElapsedMs} ms", context.ActionDescriptor.DisplayName, sw.ElapsedMilliseconds);
    }
}
