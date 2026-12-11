using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineLab.Data;

namespace PipelineLab.Controllers
{
    [Route("api/reports")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportController : ControllerBase
    {

        private readonly AppDbContext _db;

        public ReportController(AppDbContext db)
        {
            _db = db;
        }


        [HttpGet("n-plus-one")]
        public async Task<IActionResult> NPluseOne()
        {
            var users = await _db.Users.AsNoTracking().ToListAsync();

            var result = new List<object>();

            foreach (var u in users)
            {
                var orders = await _db.Orders.AsNoTracking().Where(o => o.UserId == u.Id).ToListAsync();
                result.Add(new { u.Username, Count = u.Orders.Count, Total = u.Orders.Sum(o => o.Amount) });
            }

            return Ok(result);
        }

        [HttpGet("include")]
        public async Task<IActionResult> WithInclude()
        {
            var users = await _db.Users.AsNoTracking()
                .Include(u => u.Orders)
                .ToListAsync();
            return Ok(users.Select(u => new { u.Username, Count = u.Orders.Count, Total = u.Orders.Sum(o => o.Amount) }));
        }

        [HttpGet("projection")]
        public async Task<IActionResult> Projection()
        {
            var result = await _db.Users
                .Select(u => new { u.Username, Count = u.Orders.Count(), Total = u.Orders.Sum(o => o.Amount) })
                .ToListAsync();
            return Ok(result);
        }

    }
}
