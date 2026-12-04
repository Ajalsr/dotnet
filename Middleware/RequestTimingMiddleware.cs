using System;
using System.Diagnostics;
using PipelineLab.Services;

namespace PipelineLab.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    //private readonly IScopedOp _scopedOp;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
       // _scopedOp = scopedOp;
        
    }


    public async Task InvokeAsync(HttpContext context, IScopedOp scopedOp)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("Request {Method} middleware  {Path} responded {StatusCode} in {ElapsedMs} ms in this {Scoped}", context.Request.Method, context.Request.Path, context.Response.StatusCode, sw.ElapsedMilliseconds, scopedOp.Id); 
        }
    }

    
}
