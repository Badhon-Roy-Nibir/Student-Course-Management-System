using EF55618Api.Data;
using EF55618Api.DTOS;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAuthentication("MyApi")
    .AddCookie("MyApi", option =>
    {
        option.ExpireTimeSpan = TimeSpan.FromMinutes(5);
    });
builder.Services.AddAutoMapper(typeof(MappingProfile));

var cs = builder.Configuration.GetConnectionString("FinalContext");
builder.Services.AddDbContext<FinalContext>(e => e.UseSqlServer(cs));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
