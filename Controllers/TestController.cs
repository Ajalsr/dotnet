using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PipelineLab.Filters;
using PipelineLab.Services;

namespace PipelineLab.Controllers;


[ApiController]
[Route("/api/test/")]
public class TestController : ControllerBase
{

    private readonly IScopedOp _scopedOp;
    private readonly ISingletonOp _singletonOp;
    private readonly ITransientOp _transientOp;

    private readonly OperationReporter _reporter;

   




    public TestController(IScopedOp scopedOp, ISingletonOp singletonOp, ITransientOp transientOp, OperationReporter reporter)
    {
        _singletonOp = singletonOp;
        _transientOp = transientOp;
        _scopedOp = scopedOp;
        _reporter = reporter;
       
    }

    
    [HttpGet("ok")]
    public IActionResult GetOk()
    {
        return Ok(new {status = "200"});
    }

    [HttpGet("slow")]
    public async Task<IActionResult> GetSlow()
    {
        await Task.Delay(1500);
        return Ok(new {status = "200"});
    }

    [HttpGet("boom")]
    public IActionResult GetBoom()
    {
        throw new InvalidOperationException("Boom!");
    }

    [HttpGet("public")]
    public IActionResult GetPublic()
    {
        return Ok(new {status = "200"});
    }

    [ServiceFilter(typeof(AuditFilter))]
    [HttpGet("lifetime")]
    public IActionResult GetLifeTime()
    {
        return Ok( new
        {
            controller  =  new OperationIds(_singletonOp.Id, _scopedOp.Id, _transientOp.Id),
            reporter = _reporter.GetIds()
        });
    }

    [HttpGet("missing")]
    public IActionResult GetMissing()
    {
        throw new KeyNotFoundException("Item 42");
    } 


//     [AllowAnonymous]
//     [HttpPost("login")]
//     public async Task<IActionResult> Login(LoginRequest request)
//     {
//         var user = (request.Username, request.Password) switch
//         {
//             ("admin", "admin123") =>  new { Id = "1", Role = "Admin", canApprove = true},
//             ("user", "user123") =>  new { Id = "2", Role = "User", canApprove = false},
//             _ => null
//         };

//        if (user is null)
//             return Unauthorized();

//         var token = _tokenService.CreateToken(user.Id, request.Username, user.Role, user.canApprove);
//         return Ok(new { token = token});  

        
//     }


}
