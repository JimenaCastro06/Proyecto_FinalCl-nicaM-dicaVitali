using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Proyecto_FinalClínicaMédicaVitali.Datos;
using Proyecto_FinalClínicaMédicaVitali.Servicios;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ClinicaContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("ClinicaVitali")!));
builder.Services.AddSingleton<ServicioPacientes>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.AddSecurityDefinition("basic", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "basic"
    });

    opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "basic"
                }
            },
            Array.Empty<string>()
        }
    });
});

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

