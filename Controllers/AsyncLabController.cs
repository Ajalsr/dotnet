using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PipelineLab.Data;
using Microsoft.EntityFrameworkCore;

namespace PipelineLab.Controllers
{
    [Route("api/async-lab")]
    [AllowAnonymous]
    [ApiController]
    public class AsyncLabController : ControllerBase
    {

        [HttpGet("sequential")]
        public async Task<IActionResult> Sequential()
        {
            var sw = Stopwatch.StartNew();
            await Task.Delay(1000);   // "service A"
            await Task.Delay(1000);   // "service B"
            await Task.Delay(1000);   // "service C"
            return Ok(new { ms = sw.ElapsedMilliseconds });
        }

        // Milestone 1b: start all three, then wait for all of them
        [HttpGet("parallel")]
        public async Task<IActionResult> Parallel()
        {
            var sw = Stopwatch.StartNew();
            await Task.WhenAll(Task.Delay(1000), Task.Delay(1000), Task.Delay(1000));
            return Ok(new { ms = sw.ElapsedMilliseconds });
        }

        // Milestone 2: which thread resumes after await?
        [HttpGet("threads")]
        public async Task<IActionResult> Threads()
        {
            var before = Environment.CurrentManagedThreadId;
            await Task.Delay(500);
            var after = Environment.CurrentManagedThreadId;
            return Ok(new { before, after, same = before == after });
        }

        // ❌ 100 tasks that BLOCK a thread for 1 second each
        [HttpGet("blocking")]
        public async Task<IActionResult> Blocking()
        {
            var sw = Stopwatch.StartNew();
            var tasks = Enumerable.Range(0, 100).Select(_ => Task.Run(() => Thread.Sleep(1000)));
            await Task.WhenAll(tasks);
            return Ok(new { ms = sw.ElapsedMilliseconds, threads = ThreadPool.ThreadCount });
        }

        // ✅ 100 tasks that AWAIT for 1 second each
        [HttpGet("non-blocking")]
        public async Task<IActionResult> NonBlocking()
        {
            var sw = Stopwatch.StartNew();
            var tasks = Enumerable.Range(0, 100).Select(_ => Task.Delay(1000));
            await Task.WhenAll(tasks);
            return Ok(new { ms = sw.ElapsedMilliseconds, threads = ThreadPool.ThreadCount });
        }

        [HttpGet("dbcontext-whenall")]
public async Task<IActionResult> DbWhenAll([FromServices] AppDbContext db)
{
    var usersTask  = db.Users.CountAsync();     // query 1 starts
    var ordersTask = db.Orders.CountAsync();    // query 2 starts, on the SAME DbContext
    await Task.WhenAll(usersTask, ordersTask);
    return Ok(new { users = usersTask.Result, orders = ordersTask.Result });
}

    


    [HttpGet("dbcontext-whenall-slow")]
public async Task<IActionResult> DbWhenAllSlow([FromServices] AppDbContext db)
{
    var slowTask  = db.Database.ExecuteSqlAsync($"WAITFOR DELAY '00:00:02'");   // takes 2 s in SQL Server
    var countTask = db.Orders.CountAsync();                                      // starts while the first is still running
    await Task.WhenAll(slowTask, countTask);
    return Ok(new { orders = countTask.Result });
}


    }
}
