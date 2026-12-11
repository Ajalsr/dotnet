using System.Data;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PipelineLab.Data;
using PipelineLab.Models;

namespace PipelineLab.Controllers
{
    [ApiController]
    [Route("api/sql-lab")]
    [Authorize(Roles = "Admin")]
    public class SqlLabController : ControllerBase
    {
        private readonly AppDbContext _db;

        private readonly IConfiguration _config;
        public SqlLabController(AppDbContext db, IConfiguration config) => (_db, _config) = (db, config);

        // SAFE: {name} becomes a SQL parameter
        [HttpGet("safe")]
        public async Task<IActionResult> Safe(string name)
        {
            var users = await _db.Users
                .FromSql($"SELECT * FROM Users WHERE Username = {name}")
                .Select(u => new { u.Id, u.Username, u.Role })
                .ToListAsync();

            return Ok(new { count = users.Count, users });
        }

        // UNSAFE: name is glued into the SQL text
        [HttpGet("unsafe")]
        public async Task<IActionResult> Unsafe(string name)
        {
            var users = await _db.Users
                .FromSqlRaw("SELECT * FROM Users WHERE Username = '" + name + "'")
                .Select(u => new { u.Id, u.Username, u.Role })
                .ToListAsync();

            return Ok(new { count = users.Count, users });
        }


        [HttpGet("proc")]
        public async Task<IActionResult> Proc(decimal minTotal)
        {

            var summary = await _db.Database
                .SqlQuery<UserSummary>($"EXEC dbo.GetUserOrderSummary @MinTotal = {minTotal}")
                .ToListAsync();

            return Ok(new { count = summary.Count, rows = summary });

        }

        [HttpGet("dapper")]
        public async Task<IActionResult> Dapper(decimal minTotal)
        {
            var cs = _config.GetConnectionString("Default");
            using var conn = new SqlConnection(cs);

            var rows = await conn.QueryAsync<UserSummary>(
                       "dbo.GetUserOrderSummary",
                        new { MinTotal = minTotal },
                        commandType: CommandType.StoredProcedure);


            return Ok(new { count = rows.Count(), rows });   
        }
    }

}
