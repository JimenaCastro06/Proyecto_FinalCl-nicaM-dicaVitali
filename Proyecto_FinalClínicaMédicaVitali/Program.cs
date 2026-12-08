using Microsoft.EntityFrameworkCore;
using Proyecto_FinalClínicaMédicaVitali.Datos;
using Proyecto_FinalClínicaMédicaVitali.Servicios;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ClinicaContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("ClinicaVitali")!));
builder.Services.AddSingleton<ServicioPacientes>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add services to the container.

builder.Services.AddControllers();
var app = builder.Build();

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

