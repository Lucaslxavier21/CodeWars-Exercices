# Arquitetura do Sistema Financeiro

## Visão Geral

Este documento descreve a arquitetura do Sistema Financeiro, incluindo os padrões de design aplicados, estrutura de microsserviços e decisões técnicas.

## Arquitetura de Microsserviços

O sistema é dividido em microsserviços independentes, cada um com sua própria responsabilidade:

```
┌─────────────────────────────────────────────────────────────┐
│                      API Gateway (Futuro)                    │
│                  Roteamento e Autenticação                   │
└───────────────────────┬─────────────────────────────────────┘
                        │
        ┌───────────────┼───────────────┬──────────────────┐
        │               │               │                  │
┌───────▼──────┐ ┌──────▼──────┐ ┌─────▼──────┐ ┌────────▼────────┐
│ Transações   │ │ Categorias  │ │ Relatórios │ │  Autenticação   │
│  Service     │ │  Service    │ │  Service   │ │     Service     │
└──────┬───────┘ └──────┬──────┘ └─────┬──────┘ └────────┬────────┘
       │                │               │                  │
┌──────▼───────┐ ┌──────▼──────┐ ┌─────▼──────┐ ┌────────▼────────┐
│  MongoDB     │ │  MongoDB    │ │  MongoDB   │ │    MongoDB      │
│ (Transações) │ │(Categorias) │ │(Relatórios)│ │   (Usuários)    │
└──────────────┘ └─────────────┘ └────────────┘ └─────────────────┘
```

### Microsserviço de Transações (Implementado)

Responsável por gerenciar todas as operações relacionadas a transações financeiras.

**Responsabilidades:**
- Criar transações (entradas/saídas)
- Listar transações
- Atualizar transações
- Deletar transações
- Validar dados de transações

**Tecnologias:**
- .NET 8.0 Web API
- MongoDB.Driver
- Swagger/OpenAPI

## Princípios SOLID Aplicados

### 1. Single Responsibility Principle (SRP)

Cada classe tem uma única responsabilidade bem definida:

#### Transacao.cs
```csharp
// Responsabilidade: Representar os dados de uma transação
public class Transacao
{
    public string? Id { get; set; }
    public string Descricao { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public string Tipo { get; set; }
}
```

#### DatabaseSettings.cs
```csharp
// Responsabilidade: Armazenar configurações do banco de dados
public class DatabaseSettings
{
    public string ConnectionString { get; set; }
    public string DatabaseName { get; set; }
    public string CollectionName { get; set; }
}
```

#### TransacaoService.cs
```csharp
// Responsabilidade: Gerenciar acesso aos dados de transações
public class TransacaoService
{
    public Task<List<Transacao>> GetAsync() { }
    public Task CreateAsync(Transacao novaTransacao) { }
    // ... outros métodos de acesso a dados
}
```

#### TransacoesController.cs
```csharp
// Responsabilidade: Lidar com requisições HTTP e respostas
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    public async Task<ActionResult<List<Transacao>>> Get() { }
    public async Task<ActionResult<Transacao>> Post([FromBody] Transacao novaTransacao) { }
    // ... outros endpoints
}
```

### 2. Open/Closed Principle (OCP)

Classes abertas para extensão, mas fechadas para modificação.

**Exemplo:**
- `TransacaoService` pode ser estendido através de herança para adicionar funcionalidades específicas
- Configurações externalizadas em `appsettings.json` permitem mudanças sem modificar código
- Uso de interfaces do .NET (`IOptions`, `IMongoCollection`) permite substituir implementações

### 3. Liskov Substitution Principle (LSP)

Subtipos devem ser substituíveis por seus tipos base.

**Exemplo:**
- Todos os controllers herdam de `ControllerBase`
- Qualquer implementação de `IMongoCollection<T>` pode ser usada
- Serviços podem ser substituídos por mocks em testes

### 4. Interface Segregation Principle (ISP)

Clientes não devem depender de interfaces que não usam.

**Exemplo:**
- `TransacaoService` usa apenas as interfaces necessárias do MongoDB
- `IOptions<DatabaseSettings>` fornece apenas configurações, não toda a configuração da aplicação
- Controllers dependem apenas dos serviços específicos que precisam

### 5. Dependency Inversion Principle (DIP)

Módulos de alto nível não devem depender de módulos de baixo nível. Ambos devem depender de abstrações.

**Implementação:**

```csharp
// Program.cs - Configuração de DI
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings"));
builder.Services.AddSingleton<TransacaoService>();

// TransacaoService - Depende de IOptions (abstração)
public TransacaoService(IOptions<DatabaseSettings> databaseSettings)
{
    var settings = databaseSettings.Value;
    // ...
}

// TransacoesController - Depende de TransacaoService (abstração)
public TransacoesController(TransacaoService transacaoService)
{
    _transacaoService = transacaoService;
}
```

## Padrões de Design Adicionais

### Repository Pattern

`TransacaoService` atua como um Repository, encapsulando toda a lógica de acesso a dados.

**Benefícios:**
- Separação de preocupações
- Facilita testes (pode ser mockado)
- Centraliza lógica de acesso a dados
- Abstrai detalhes do MongoDB

### Options Pattern

Utilizado para configurações fortemente tipadas.

```csharp
// appsettings.json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "SistemaFinanceiro",
    "CollectionName": "Transacoes"
  }
}

// Program.cs
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings"));

// TransacaoService
public TransacaoService(IOptions<DatabaseSettings> databaseSettings) { }
```

### Dependency Injection Pattern

Todo o sistema usa DI nativo do ASP.NET Core.

**Benefícios:**
- Baixo acoplamento
- Facilita testes
- Gerenciamento automático de ciclo de vida
- Inversão de controle

## Estrutura de Camadas

```
┌─────────────────────────────────────────┐
│     Camada de Apresentação (API)        │
│         Controllers/                    │
│   - TransacoesController.cs            │
│   (Recebe requisições HTTP)            │
└──────────────┬──────────────────────────┘
               │ Depende de ↓
┌──────────────▼──────────────────────────┐
│      Camada de Negócio/Serviços        │
│            Services/                    │
│   - TransacaoService.cs                │
│   (Lógica de negócio e acesso a dados) │
└──────────────┬──────────────────────────┘
               │ Depende de ↓
┌──────────────▼──────────────────────────┐
│        Camada de Dados                  │
│         MongoDB.Driver                  │
│   (Acesso ao banco de dados)           │
└──────────────┬──────────────────────────┘
               │ Persiste em ↓
┌──────────────▼──────────────────────────┐
│          Banco de Dados                 │
│            MongoDB                      │
│   (Armazenamento persistente)          │
└─────────────────────────────────────────┘
```

## Fluxo de uma Requisição

### POST /api/transacoes

1. **Cliente** envia requisição HTTP POST com JSON da transação
   ```json
   {
     "descricao": "Venda de Produto",
     "valor": 1500.00,
     "tipo": "Entrada"
   }
   ```

2. **ASP.NET Core Pipeline** recebe a requisição
   - CORS middleware
   - Routing middleware
   - Authorization middleware

3. **TransacoesController** recebe a requisição
   - Model binding converte JSON para objeto `Transacao`
   - Validações são executadas
   - Controller chama `_transacaoService.CreateAsync()`

4. **TransacaoService** processa a lógica
   - Recebe o objeto `Transacao`
   - Usa `IMongoCollection<Transacao>` para inserir no banco
   - Executa `InsertOneAsync()`

5. **MongoDB Driver** persiste os dados
   - Conecta ao MongoDB
   - Insere documento na coleção
   - Retorna sucesso/erro

6. **Resposta** retorna pelo mesmo caminho
   - Service retorna Task completa
   - Controller retorna `CreatedAtAction` (201)
   - ASP.NET serializa objeto para JSON
   - Cliente recebe resposta

```
Cliente → HTTP → Controller → Service → MongoDB Driver → MongoDB
                    ↓            ↓           ↓
                Validação   Lógica    Persistência
```

## CQRS (Command Query Responsibility Segregation)

Preparado para implementação futura:

### Commands (Escritas)
- CreateTransacaoCommand
- UpdateTransacaoCommand
- DeleteTransacaoCommand

### Queries (Leituras)
- GetAllTransacoesQuery
- GetTransacaoByIdQuery
- GetTransacoesByPeriodoQuery

### Benefícios
- Separação clara entre leituras e escritas
- Otimização independente
- Escalabilidade diferenciada
- Facilita Event Sourcing no futuro

## Segurança

### Implementações Atuais
- HTTPS redirection
- CORS configurado
- Validações de entrada

### Futuras Implementações
- JWT Authentication
- Role-based Authorization
- Rate Limiting
- Input Sanitization
- Audit Logging

## Escalabilidade

### Horizontal Scaling
- Cada microsserviço pode escalar independentemente
- MongoDB suporta sharding
- Load balancer pode distribuir requisições

### Vertical Scaling
- Otimizações de queries
- Índices no MongoDB
- Caching (Redis no futuro)

## Monitoramento e Observabilidade

### Futuras Implementações
- Application Insights
- Serilog para logging estruturado
- Health Checks
- Metrics (Prometheus)
- Distributed Tracing (Jaeger/OpenTelemetry)

## Testes

### Estrutura Recomendada
```
TransacoesService.Tests/
├── UnitTests/
│   ├── Services/
│   │   └── TransacaoServiceTests.cs
│   └── Controllers/
│       └── TransacoesControllerTests.cs
├── IntegrationTests/
│   └── TransacoesApiTests.cs
└── TestFixtures/
    └── MongoDbFixture.cs
```

### Ferramentas
- xUnit
- Moq (mocking)
- FluentAssertions
- Testcontainers (MongoDB para testes)

## Deployment

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TransacoesService/TransacoesService.csproj", "TransacoesService/"]
RUN dotnet restore "TransacoesService/TransacoesService.csproj"
COPY . .
WORKDIR "/src/TransacoesService"
RUN dotnet build "TransacoesService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TransacoesService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TransacoesService.dll"]
```

### Kubernetes
- Deployments para cada microsserviço
- Services para comunicação interna
- Ingress para roteamento externo
- ConfigMaps para configurações
- Secrets para dados sensíveis

## Conclusão

Esta arquitetura fornece uma base sólida para um sistema financeiro escalável, mantível e testável. Os princípios SOLID garantem código limpo e extensível, enquanto a arquitetura de microsserviços permite crescimento independente de cada componente do sistema.
