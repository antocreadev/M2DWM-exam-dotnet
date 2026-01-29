using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Services.DataAccessLayer.EtlContext>(@option =>
{
    @option.UseSqlite(builder.Configuration.GetConnectionString("EtlConnectionString"));
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar", options =>
        {
            options.WithTitle("Project API documentation")
            .WithTheme(ScalarTheme.DeepSpace);
        }
    );
}

app.UseAuthorization();

app.MapControllers();

app.Run();
