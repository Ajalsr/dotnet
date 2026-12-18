using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PipelineLab.Data;
using PipelineLab.Data.Entities;
using PipelineLab.Extensions;
using PipelineLab.Filters;
using PipelineLab.Middleware;
using PipelineLab.Services;
using PipelineLab.Workers;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();
builder.Services.AddControllers(o =>
{
    o.Filters.Add<ActionTimingFilter>();
    o.Filters.Add<NotFoundExceptionFilter>();
} );
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddApiKeyAuth(builder.Configuration);
builder.Services.AddJwtAuth(builder.Configuration);

builder.Services.AddSingleton<ISingletonOp, Operation>();
builder.Services.AddScoped<IScopedOp, Operation>();
builder.Services.AddTransient<ITransientOp, Operation>();
builder.Services.AddScoped<OperationReporter>();
builder.Services.AddScoped<AuditFilter>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddHostedService<OrderStatsWorker>();
builder.Services.AddOrderStats(builder.Configuration);

//builder.Services.AddScoped<RequestTimingMiddleware>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


await app.SeedAsync(); 

app.UseMiddleware<GlobalExceptionMiddleware>();   

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();




                     
app.UseMiddleware<RequestTimingMiddleware>();
//app.UseMiddleware<ApiKeyMiddleware>();

app.MapControllers();

app.Run();