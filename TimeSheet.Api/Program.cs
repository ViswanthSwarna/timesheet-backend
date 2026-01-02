using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TimeSheet.Api.configurations;
using TimeSheet.Api.middleware;
using TimeSheet.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("https://localhost:7012");

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services
    .AddSwaggerConfig()
    .AddCorsConfig()
    .AddAuthenticationConfig(builder.Configuration)
    .AddAuthorization();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TimesheetDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TimesheetDb")
    )
);


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;
    });

builder.Services.AddAuthorization();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
