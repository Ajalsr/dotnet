using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineLab.Data;
using PipelineLab.Data.Entities;
using PipelineLab.Models;
using PipelineLab.Options;
using PipelineLab.Services;

namespace PipelineLab.Controllers;


[ApiController]
[Route("api/auth")]
public class AuthController: ControllerBase
{

    private readonly AppDbContext _app;

    private readonly IPasswordHasher<User> _hasher;

    private readonly TokenService _tokenService;

    public AuthController( AppDbContext app, IPasswordHasher<User> hasher, TokenService tokenService)
    {
        _app = app;

        _hasher = hasher;

        _tokenService = tokenService;

    }


    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        // 1. Find the user by username (FirstOrDefaultAsync)
        // 2. Not found → return Unauthorized();
        // 3. Verify: _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
        //    Result == PasswordVerificationResult.Failed → return Unauthorized();
        // 4. Create the token from the DATABASE values (user.Id.ToString(), user.Username, user.Role, user.CanApprove)
        // 5. return Ok(new { token });

        var user = await _app.Users.FirstOrDefaultAsync( u =>  u.Username == request.Username);

        if(user == null)
            return Unauthorized();

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if(result == PasswordVerificationResult.Failed)
            return Unauthorized();

        
        var token = _tokenService.CreateToken(
            user.Id.ToString(),
            user.Username,
            user.Role,
            user.CanApprove
        );

        return Ok(new {token});
    }
}
