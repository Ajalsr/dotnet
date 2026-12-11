using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PipelineLab.Data;

namespace PipelineLab.Controllers
{
    [Route("api/orders")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrdersController : ControllerBase
    {

        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetPage(int page = 1, int pageSize = 20)
        {
            var orders = await _db.Orders
                .OrderBy(o => o.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new { o.Id, o.Amount, o.CreatedAt })
                .ToListAsync();

            return Ok(orders);
        }


        [HttpGet("filter-memory")]
        public async Task<IActionResult> FilterInMemory()
        {
            var a = (await _db.Orders.ToListAsync()).Where(o => o.Amount > 900).ToList();
            return Ok(new { count = a.Count });
        }

        [HttpGet("filter-db")]
        public async Task<IActionResult> FilterInDb()
        {
            var b = await _db.Orders.Where(o => o.Amount > 900).ToListAsync();
            return Ok(new { count = b.Count });
        }


        [HttpPost("{id:int}/add")]
        public async Task<IActionResult> AddAmount(int id, decimal amount)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order is null) return NotFound();

           

            order.Amount += amount;
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "This order was changed by someone else. Reload and try again." });
            }
            return Ok(new { order.Id, order.Amount });
        }

        [HttpPost("{id:int}/add-atomic")]
        public async Task<IActionResult> AddAtomic(int id, decimal amount)
        {
           

            var rows = await _db.Orders
                .Where(o => o.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.Amount, o => o.Amount + amount));

            return rows == 0 ? NotFound() : NoContent();
        }

    }
}
