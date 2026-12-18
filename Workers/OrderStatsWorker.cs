using System;
using PipelineLab.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PipelineLab.Options;

namespace PipelineLab.Workers;

public class OrderStatsWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderStatsWorker> _logger;

    private readonly OrderStatsOptions _options;
    

    public OrderStatsWorker(IServiceScopeFactory scopeFactory, ILogger<OrderStatsWorker> logger, IOptions<OrderStatsOptions> options)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_options.IntervalSeconds));
        var run  = 0;

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {

            run++;
            try
            {
                

            _logger.LogInformation("Run {Run} started", run);

            await Task.Delay(5000, stoppingToken);

            using var scope = _scopeFactory.CreateScope();                       // new scope per run
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();  // fresh DbContext

            var count = await db.Orders.CountAsync(stoppingToken);
            var total = await db.Orders.SumAsync(o => o.Amount, stoppingToken);

            

            _logger.LogInformation("Order stats: {Count} orders, total {Total}", count, total);
            _logger.LogInformation("Run {Run} finished: {Count} orders, total {Total}", run, count, total);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Run {Run} failed", run);
            }
            
        }                                                                        // scope disposed → DbContext disposed
    }
}
