using AutoMapper;
using Microsoft.Extensions.Configuration;
using PP130189Desafio2.BLL.Mappings;
using PP130189Desafio2.BLL.Services;
using PP130189Desafio2.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IInstructorService, InstructorService>();
builder.Services.AddScoped<ICursoService, CursoService>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddScoped<IInscripcionService, InscripcionService>();

builder.Services.AddScoped<IInstructorRepository>(provider => new InstructorRepository(connectionString));
builder.Services.AddScoped<ICursoRepository>(provider => new CursoRepository(connectionString));
builder.Services.AddScoped<IEstudianteRepository>(provider => new EstudianteRepository(connectionString));
builder.Services.AddScoped<IInscripcionRepository>(provider => new InscripcionRepository(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();