using System;
using System.IO.IsolatedStorage;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using PipelineLab.Options;

namespace PipelineLab.Middleware;

public class ApiKeyMiddleware
{

    private readonly RequestDelegate _next;

    private readonly ApiKeyOptions _options;

    public ApiKeyMiddleware(RequestDelegate next, IOptions<ApiKeyOptions> options)
    {
        _next = next;
        _options = options.Value;
    
        
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        if(IsExcluded(context.Request.Path))
        {
            await _next(context);
            return;
        }

       if((!context.Request.Headers.TryGetValue(_options.HeaderName, out var extractedApiKey)) ||  !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(_options.Key),Encoding.UTF8.GetBytes(extractedApiKey.ToString()) ))
       {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Invalid API Key." });
            return;
       }

        await _next(context);
      
          
    }

    private bool IsExcluded(PathString path) 
        => _options.ExcludedPaths.Any( p => 
            path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));
    

}
