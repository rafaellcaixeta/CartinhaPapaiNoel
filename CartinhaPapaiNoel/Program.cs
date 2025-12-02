using Microsoft.AspNetCore.Cors.Infrastructure;
using Projeto.Application.Service;
using Projeto.Data.Repositorios;
using Projeto.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICartinhaRepository, CartinhaRepository>();
builder.Services.AddScoped<ICartinhaService, CartinhaService>();

var app = builder.Build();

var conn = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"DefaultConnection = '{conn}'");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
