using sprint4.Data;
using Alunos.Repositories;
using Alunos.Services;
using AlunosController.Controllers;
using Livros.Services;
using Livros.Repositories;
using LivrosController.Controllers;

WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);

// Habilita o uso de Controllers.
builder.Services.AddControllers();

// Registra a classe de conexão para que o ASP.NET Core
// possa fornecê-la ao ConexaoController.
builder.Services.AddSingleton<ConexaoBanco>();
builder.Services.AddScoped<LivroRepository>();
builder.Services.AddScoped<LivroService>();
builder.Services.AddScoped<AlunoRepository>();
builder.Services.AddScoped<AlunoService>();

WebApplication app = builder.Build();

// Disponibiliza as rotas declaradas nos Controllers.
app.MapControllers();

// Inicia a aplicação.
app.Run();