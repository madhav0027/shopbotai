using  Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using ShopBotApi.Data;

var builder = WebApplication.CreateBuilder(args);

//DB register
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddCors(options => {
  options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "ShopBotApi" }));

app.Run();
