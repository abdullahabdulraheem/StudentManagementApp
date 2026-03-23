using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementApp.Data.Context;
using StudentManagementApp.Model;
using StudentManagementApp.Services.StudentServices;

var builder = WebApplication.CreateBuilder(args);

//Services configuration
builder.Services.AddControllers();
builder.Services.AddScoped<StudentCRUDServices>();
// Database configuration
var connectionString = builder.Configuration.GetConnectionString("StudentManagementAppDbContext");
builder.Services.AddDbContext<StudentManagementAppDbContext>(options => options.UseNpgsql(connectionString));


// 👇 REQUIRED for Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 👇 Swagger middleware
app.UseSwagger();
app.UseSwaggerUI();

// POST: /FirstEndpoint
app.MapPost("/FirstEndpoint", ([FromBody] RandomRequest request) =>
{
    return Results.Ok(new
    {
        Message = "POST received successfully",
        ReceivedValue = request.RandomValue
    });
});

app.MapControllers();
app.Run();

public record RandomRequest(string RandomValue);