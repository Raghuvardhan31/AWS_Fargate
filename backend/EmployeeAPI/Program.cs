using EmployeeAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
    
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("ReactPolicy");

app.MapControllers();

app.MapGet("/health", async (AppDbContext db) =>
{
    try
    {
        var connected = await db.Database.CanConnectAsync();

        if (!connected)
        {
            return Results.Problem(
                "Database connection failed",
                statusCode: 503
            );
        }

        return Results.Ok(new
        {
            status = "OK",
            database = "Connected"
        });
    }
    catch
    {
        return Results.Problem(
            "Database connection failed",
            statusCode: 503
        );
    }
});

app.Run();