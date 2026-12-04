using System;

namespace PipelineLab.Middleware;

public class GlobalExceptionMiddleware
{

  private readonly RequestDelegate _next;
  private readonly ILogger<GlobalExceptionMiddleware> _logger;

  public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
  {
    _next = next;
    _logger = logger;
  }

  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await _next(context);
    }
    catch (Exception ex)
    {
        if (context.Response.HasStarted)
      {
        _logger.LogWarning("The response has already started, the global exception middleware will not be executed.");
        throw;
      }

      var (status, message)  = ex switch
      {
          KeyNotFoundException => (404, "Resource not found."),
          UnauthorizedAccessException => (403, "Access denied."),
          _ => (500, "An unexpected error occurred.")
      };

        _logger.LogError(ex, "Unhandled exception for {Method} {Path}. TraceId: {TraceId}", context.Request.Method, context.Request.Path, context.TraceIdentifier);
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { error = message, traceId = context.TraceIdentifier });
    }
  }
}
