using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineLab.Data;
using PipelineLab.Models;

namespace PipelineLab.Controllers;


[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController: ControllerBase
{

    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

   
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _db.Users.AsNoTracking().Select(u => new { u.Id, u.Username, u.Role}).ToListAsync();
        return Ok(users);
    }



    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateRole(int id, UpdateRoleRequest request)
    {
        var user = await _db.Users.FindAsync(id);

        if(user == null)
            return NotFound();

        
        if(request.Role != "Admin" && request.Role != "User")
            return BadRequest(new { message = "Invalid role. Must be 'Admin' or 'User'." });

        user.Role = request.Role;

        await _db.SaveChangesAsync();

        return NoContent();
    }


    
}
