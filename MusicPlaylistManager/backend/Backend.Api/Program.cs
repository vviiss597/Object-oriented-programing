using Backend.Api.Data;
using Backend.Api.Endpoints;
using Backend.Api.Services;
using Microsoft.EntityFrameworkCore;

//connect AddDbContext(SQL) & ISongService & Endpoint
var builder = WebApplication.CreateBuilder(args);

// 1. Register Swagger 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Read Azure SQL from Secret Manager 
var connectionString = builder.Configuration.GetConnectionString("AzureSql");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Azure SQL connection string was not found.");
}

// 3. register EF Core and set connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 4. if asking ISongService return SongService
builder.Services.AddScoped<ISongService, SongService>();

var app = builder.Build();

// 5. open Swagger 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Backend API v1");
    });
}

// 6. set API Endpoint for Song
app.MapSongEndpoints();

app.Run();
