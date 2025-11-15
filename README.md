# Sistema Financeiro - Microsserviço de Transações

Sistema financeiro completo desenvolvido em .NET C# com arquitetura de microsserviços, seguindo os princípios SOLID e boas práticas de desenvolvimento.

## Arquitetura

- **Backend**: .NET 8.0 Web API (REST)
- **Frontend**: Blazor (a ser implementado)
- **Banco de Dados**: MongoDB (NoSQL)
- **Padrões**: SOLID, OOP, Microsserviços, CQRS

## Microsserviço de Transações

Este é o primeiro microsserviço do sistema, responsável por gerenciar todas as transações financeiras (entradas e saídas).

### Estrutura do Projeto

```
TransacoesService/
├── Controllers/
│   └── TransacoesController.cs      # Endpoints da API REST
├── Models/
│   ├── Transacao.cs                 # Modelo de dados da transação
│   └── DatabaseSettings.cs          # Configurações do MongoDB
├── Services/
│   └── TransacaoService.cs          # Lógica de acesso aos dados
├── Properties/
│   └── launchSettings.json          # Configurações de execução
├── appsettings.json                 # Configurações da aplicação
├── appsettings.Development.json     # Configurações de desenvolvimento
├── Program.cs                       # Ponto de entrada da aplicação
└── TransacoesService.csproj         # Arquivo de projeto .NET
```

### Princípios SOLID Aplicados

1. **Single Responsibility Principle (SRP)**
   - `Transacao.cs`: Apenas representa os dados
   - `TransacaoService.cs`: Apenas gerencia o acesso aos dados
   - `TransacoesController.cs`: Apenas lida com requisições HTTP

2. **Dependency Inversion Principle (DIP)**
   - Uso de Injeção de Dependência em todos os serviços
   - Dependências abstraídas através de interfaces do .NET (IOptions, IMongoCollection)

3. **Open/Closed Principle (OCP)**
   - Serviços extensíveis através de herança e interfaces
   - Configurações externalizadas em appsettings.json

## Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MongoDB](https://www.mongodb.com/try/download/community) instalado e rodando localmente
- Visual Studio 2022, VS Code ou Rider (opcional)

## Instalação do MongoDB

### Windows
```bash
# Via Chocolatey
choco install mongodb

# Ou baixe o instalador: https://www.mongodb.com/try/download/community
```

### macOS
```bash
# Via Homebrew
brew tap mongodb/brew
brew install mongodb-community
brew services start mongodb-community
```

### Linux (Ubuntu/Debian)
```bash
sudo apt-get install -y mongodb
sudo systemctl start mongodb
sudo systemctl enable mongodb
```

## Como Executar

1. **Clone o repositório**
```bash
git clone <url-do-repositorio>
cd CodeWars-Exercices/TransacoesService
```

2. **Restaure as dependências**
```bash
dotnet restore
```

3. **Execute o projeto**
```bash
dotnet run
```

4. **Acesse a documentação Swagger**
```
http://localhost:5000
```

A interface Swagger UI será aberta automaticamente, permitindo testar todos os endpoints da API.

## Endpoints da API

### GET /api/transacoes
Retorna todas as transações cadastradas.

**Resposta de Sucesso (200 OK)**
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "descricao": "Pagamento de Salário",
    "valor": 5000.00,
    "data": "2025-11-15T10:30:00Z",
    "tipo": "Entrada"
  }
]
```

### GET /api/transacoes/{id}
Retorna uma transação específica pelo ID.

**Resposta de Sucesso (200 OK)**
```json
{
  "id": "507f1f77bcf86cd799439011",
  "descricao": "Pagamento de Salário",
  "valor": 5000.00,
  "data": "2025-11-15T10:30:00Z",
  "tipo": "Entrada"
}
```

**Resposta de Erro (404 Not Found)**
```json
{
  "mensagem": "Transação com ID 507f1f77bcf86cd799439011 não encontrada."
}
```

### POST /api/transacoes
Cria uma nova transação.

**Corpo da Requisição**
```json
{
  "descricao": "Compra de Material",
  "valor": 250.50,
  "data": "2025-11-15T14:00:00Z",
  "tipo": "Saida"
}
```

**Resposta de Sucesso (201 Created)**
```json
{
  "id": "507f1f77bcf86cd799439012",
  "descricao": "Compra de Material",
  "valor": 250.50,
  "data": "2025-11-15T14:00:00Z",
  "tipo": "Saida"
}
```

**Validações**
- `descricao`: Obrigatória
- `valor`: Deve ser maior que zero
- `tipo`: Deve ser "Entrada" ou "Saida"
- `data`: Opcional (usa data atual se não fornecida)

### PUT /api/transacoes/{id}
Atualiza uma transação existente.

**Corpo da Requisição**
```json
{
  "descricao": "Compra de Material (Atualizado)",
  "valor": 300.00,
  "data": "2025-11-15T14:00:00Z",
  "tipo": "Saida"
}
```

**Resposta de Sucesso (204 No Content)**

### DELETE /api/transacoes/{id}
Remove uma transação.

**Resposta de Sucesso (204 No Content)**

## Configuração do Banco de Dados

As configurações do MongoDB estão em `appsettings.json`:

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "SistemaFinanceiro",
    "CollectionName": "Transacoes"
  }
}
```

### Alterar para MongoDB na Nuvem (MongoDB Atlas)

1. Crie uma conta gratuita em [MongoDB Atlas](https://www.mongodb.com/cloud/atlas)
2. Crie um cluster
3. Obtenha a connection string
4. Atualize o `appsettings.json`:

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb+srv://usuario:senha@cluster.mongodb.net/",
    "DatabaseName": "SistemaFinanceiro",
    "CollectionName": "Transacoes"
  }
}
```

## Testando com cURL

### Listar todas as transações
```bash
curl -X GET http://localhost:5000/api/transacoes
```

### Criar uma transação
```bash
curl -X POST http://localhost:5000/api/transacoes \
  -H "Content-Type: application/json" \
  -d '{
    "descricao": "Venda de Produto",
    "valor": 1500.00,
    "tipo": "Entrada"
  }'
```

### Buscar transação por ID
```bash
curl -X GET http://localhost:5000/api/transacoes/{id}
```

### Atualizar transação
```bash
curl -X PUT http://localhost:5000/api/transacoes/{id} \
  -H "Content-Type: application/json" \
  -d '{
    "descricao": "Venda de Produto (Atualizado)",
    "valor": 1800.00,
    "tipo": "Entrada"
  }'
```

### Deletar transação
```bash
curl -X DELETE http://localhost:5000/api/transacoes/{id}
```

## Próximos Passos

- [ ] Implementar autenticação e autorização (JWT)
- [ ] Adicionar validações com FluentValidation
- [ ] Implementar CQRS com MediatR
- [ ] Criar microsserviço de Categorias
- [ ] Criar microsserviço de Relatórios
- [ ] Implementar frontend em Blazor
- [ ] Adicionar testes unitários e de integração
- [ ] Configurar Docker e Docker Compose
- [ ] Implementar API Gateway

## Dependências

- **MongoDB.Driver** (2.23.1): Driver oficial do MongoDB para .NET
- **Swashbuckle.AspNetCore** (6.5.0): Geração de documentação Swagger/OpenAPI
- **Microsoft.AspNetCore.OpenApi** (8.0.0): Suporte a OpenAPI

## Contribuindo

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/MinhaFeature`)
3. Commit suas mudanças (`git commit -m 'Adiciona MinhaFeature'`)
4. Push para a branch (`git push origin feature/MinhaFeature`)
5. Abra um Pull Request

## Licença

Este projeto está sob a licença MIT.

## Contato

Para dúvidas ou sugestões, entre em contato através do repositório.
