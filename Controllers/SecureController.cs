using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PipelineLab.Controllers;

[ApiController]
[Route("api/secure")]
public class SecureController: ControllerBase
{

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(User.Claims.Select(c => new { c.Type, c.Value}));

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin() => Ok(new { message = "Admin area" });

    [Authorize(Policy = "CanApprove")]
    [HttpGet("approve")]
    public IActionResult Approve() => Ok(new { message = "Approved" });

}
