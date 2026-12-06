using DesafioTCL.API.Data;
using Microsoft.EntityFrameworkCore;
using DesafioTCL.API.Repositories;
using DesafioTCL.API.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Database context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Swagger documentation configuration
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

// Add services to the container.

// Repositories
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();

// Services
builder.Services.AddScoped<ITarefaService, TarefaService>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "DesafioTCL.API",
        Version = "v1",
        Description = """
            API REST desenvolvida como parte dp desafio técnico.

            O projeto permite o gerenciamento de tarefas, oferecendo
            operações para cadastro, consulta, atualização e exclusão.

            **Funcionalidades:**
            - Cadastro de tarefas.
            - Consulta de tarefas cadastradas.
            - Atualização de informações.
            - Alteração individual do status.
            - Exclusão de tarefas.

            **Tecnologias:** C#, ASP.NET Core 10, Entity Framework Core 10 e SQLite.
            """
    });

    // Mantenha aqui sua configuração de documentação XML.
});

//Error Handler config

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
