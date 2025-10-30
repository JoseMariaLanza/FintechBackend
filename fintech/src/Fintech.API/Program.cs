using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Reflection;
using FluentValidation;

using Fintech.Infrastructure.Persistence;
using Fintech.Infrastructure.Repositories;
using Fintech.Application.Common.Interfaces;
using Fintech.Application.Common.Mappings;
using Fintech.Application.Common.Behaviors;
using Fintech.Application.Accounts.Commands;
using Fintech.API.Middlewares;
using MediatR;
using Fintech.API.Seed;
using Fintech.Shared.Messaging;
using Notifications.Application.Abstractions;
using Notifications.Application.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Logger
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/fintech-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// EF Core + Npgsql
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Messaging
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();

// Repo
builder.Services.AddScoped<IAccountRepository, AccountRepository>();

// Mapster (scan perfiles en Application)
var cfg = TypeAdapterConfig.GlobalSettings;
cfg.Scan(Assembly.GetAssembly(typeof(MappingRegister))!);
builder.Services.AddSingleton(cfg);
// builder.Services.AddScoped<IMapper, ServiceMapper>(); ServiceMapper no está en la versión 7.4.0
// Solución que no depende de ServiceMapper
builder.Services.AddScoped<IMapper>(sp =>
    new Mapper(sp.GetRequiredService<TypeAdapterConfig>()));

// FluentValidation (core) + MediatR
builder.Services.AddValidatorsFromAssemblyContaining<TransferFundsCommandValidator>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<TransferFundsCommand>());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// MVC + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Seeders
builder.Services.AddHostedService<DbSeedHostedService>();

// Solo Dev/Test
#if DEBUG
// builder.Services.AddDbContext<NotificationsDb>(opt => opt.UseInMemoryDatabase("notifis"));
#endif
builder.Services.AddDbContext<NotificationsDb>(
    opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("NotificationsDb")));

builder.Services.AddScoped<INotificationsDb>(sp => sp.GetRequiredService<NotificationsDb>());

var app = builder.Build();
app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();
app.Run();

public partial class Program { }

//app.UseHttpsRedirection();

//var summaries = new[]
//{
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//};

//app.MapGet("/weatherforecast", () =>
//{
//    var forecast =  Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//})
//.WithName("GetWeatherForecast")
//.WithOpenApi();

//app.Run();

//record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
//{
//    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
//}
