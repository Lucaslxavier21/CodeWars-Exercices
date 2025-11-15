using TransacoesService.Models;
using TransacoesService.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== CONFIGURAÇÃO DE SERVIÇOS (Dependency Injection Container) =====

// 1. Configuração do MongoDB usando Options Pattern
// Lê a seção "DatabaseSettings" do appsettings.json e mapeia para a classe DatabaseSettings
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings"));

// 2. Registra o TransacaoService como Singleton
// Singleton significa que uma única instância será criada e compartilhada por toda a aplicação
// Isso é apropriado para serviços que mantêm conexões com banco de dados
builder.Services.AddSingleton<TransacaoService>();

// 3. Adiciona suporte a Controllers (necessário para APIs REST)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Configuração para serialização JSON
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Mantém os nomes das propriedades como estão
    });

// 4. Adiciona suporte ao Swagger/OpenAPI para documentação da API
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Transações API",
        Version = "v1",
        Description = "API REST para gerenciamento de transações financeiras (Microsserviço de Transações)",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Sistema Financeiro",
            Email = "contato@sistemafinanceiro.com"
        }
    });
});

// 5. Configuração de CORS (Cross-Origin Resource Sharing)
// Permite que aplicações frontend (como Blazor) em domínios diferentes acessem a API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ===== CONSTRUÇÃO DA APLICAÇÃO =====
var app = builder.Build();

// ===== CONFIGURAÇÃO DO PIPELINE DE REQUISIÇÕES HTTP =====

// 1. Em ambiente de desenvolvimento, habilita Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Transações API v1");
        options.RoutePrefix = string.Empty; // Define Swagger UI como página inicial (http://localhost:5000/)
    });
}

// 2. Redireciona requisições HTTP para HTTPS (segurança)
app.UseHttpsRedirection();

// 3. Habilita CORS
app.UseCors("AllowAll");

// 4. Habilita autorização (preparado para futuras implementações de autenticação/autorização)
app.UseAuthorization();

// 5. Mapeia os controllers para as rotas
app.MapControllers();

// ===== INICIA A APLICAÇÃO =====
app.Run();
