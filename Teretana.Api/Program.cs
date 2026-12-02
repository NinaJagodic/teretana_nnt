using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Teretana.Application.Uplate.Queries;
using Teretana.Data;
using Teretana.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<TeretanaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TeretanaDb"))
           .EnableSensitiveDataLogging());

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetUplateQuery).Assembly));

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

if (args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TeretanaDbContext>();
    await DbSeeder.SeedAsync(db);
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();