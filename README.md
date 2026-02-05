# API de Clientes

API REST para cadastro e listagem de clientes, desenvolvida em .NET 10 com C#.

## Tecnologias Utilizadas

- .NET 10
- ASP.NET Core Web API (Controllers)
- Entity Framework Core com SQLite
- FluentValidation

## Como Rodar o Projeto

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Executando

```bash
cd src/ClientesApi
dotnet run
```

A API estará disponível em `http://localhost:5289`.

### Endpoints

**POST /clientes** - Cadastrar cliente

```bash
curl -X POST http://localhost:5289/clientes \
  -H "Content-Type: application/json" \
  -H "X-API-Key: chave-secreta-demo" \
  -d '{"nome": "João Silva", "email": "joao@email.com"}'
```

**GET /clientes** - Listar clientes

```bash
curl http://localhost:5289/clientes \
  -H "X-API-Key: chave-secreta-demo"
```

**GET /clientes/{id}** - Buscar cliente por ID

```bash
curl http://localhost:5289/clientes/{guid-do-cliente} \
  -H "X-API-Key: chave-secreta-demo"
```

**GET /clientes/email/{email}** - Buscar cliente por e-mail

```bash
curl http://localhost:5289/clientes/email/joao@email.com \
  -H "X-API-Key: chave-secreta-demo"
```

### Autenticação

Todas as requisições devem incluir o header `X-API-Key` com o valor `chave-secreta-demo`.

## Estrutura do Projeto

```
ClientesApi.sln
src/ClientesApi/
  Controllers/       -> Endpoints da API (ClientesController)
  Data/              -> DbContext e configuração do banco (AppDbContext)
  DTOs/              -> Objetos de entrada e saída (CriarClienteRequest, ErrorResponse)
  Middlewares/       -> Autenticação e tratamento global de exceções
  Models/            -> Entidade de domínio (Cliente)
  Services/          -> Interface e implementação da lógica de negócio (IClienteService, ClienteService)
  Validators/        -> Regras de validação com FluentValidation (CriarClienteRequestValidator)
  Program.cs         -> Composição e inicialização da aplicação
```

## Decisões Técnicas

### Arquitetura: Projeto único com separação por pastas

A solução foi organizada em um único projeto (`ClientesApi`) com responsabilidades separadas por pastas. Essa decisão foi intencional e adequada ao escopo do desafio.

Em um projeto de maior porte, essa mesma estrutura evoluiria naturalmente para múltiplas class libraries dentro da solution, cada uma com sua responsabilidade isolada. Por exemplo:

- **Clientes.Domain** - Entidades e regras de domínio (pasta `Models`)
- **Clientes.Application** - Interfaces, serviços e DTOs (pastas `Services`, `DTOs`, `Validators`)
- **Clientes.Infrastructure** - Acesso a dados e integração externa (pasta `Data`)
- **Clientes.Api** - Controllers, middlewares e configuração (pastas `Controllers`, `Middlewares`, `Program.cs`)

Essa separação em projetos distintos traria benefícios como controle de dependência entre camadas (impedindo, por exemplo, que o domínio referencie infraestrutura), possibilidade de testes unitários isolados por camada e reuso de bibliotecas em outros contextos.

Porém, para uma API com duas entidades e quatro endpoints, essa divisão adicionaria complexidade sem benefício real. A separação por pastas já garante organização e clareza, mantendo o princípio de responsabilidade única sem o custo de gerenciar múltiplos projetos. A estrutura atual está pronta para escalar caso o domínio cresça.

### SQLite com Entity Framework Core

SQLite foi escolhido por ser um banco de dados leve, embutido e que não requer instalação ou configuração de servidor externo. O arquivo do banco (`clientes.db`) é criado automaticamente ao iniciar a aplicação via `EnsureCreated()`, eliminando a necessidade de migrations ou scripts SQL. Para um desafio técnico, isso permite que o avaliador execute o projeto sem configurar infraestrutura de banco de dados.

### FluentValidation

Utilizado para centralizar as regras de validação fora do controller e do service, mantendo o código organizado e seguindo o princípio de responsabilidade única. As mensagens de erro são claras e padronizadas. A validação de nulidade do request também é tratada via `PreValidate`, garantindo que o pipeline não prossiga com objetos inválidos.

### Inversão de Dependência (SOLID)

O controller depende da interface `IClienteService` e não da implementação concreta. O registro no container de DI (`AddScoped<IClienteService, ClienteService>`) permite trocar a implementação sem alterar o controller. Isso facilita testes unitários e respeita o princípio da inversão de dependência.

### Middlewares

- **ExceptionHandlingMiddleware**: Captura exceções de forma global, eliminando a necessidade de try-catch nos controllers. Trata erros de validação (400), conflitos de e-mail duplicado (409) e erros inesperados (500), sempre retornando um `ErrorResponse` padronizado.
- **AuthenticationMiddleware**: Implementa autenticação simples via header `X-API-Key` com token fixo, apenas para fins de demonstração.

### Entidade Cliente

O `Id` é do tipo `string` e gerado internamente pela entidade como `Guid.NewGuid().ToString()`. Essa abordagem garante que a responsabilidade de criação do identificador fique no domínio, não no banco de dados. A configuração do EF Core reforça as constraints com `IsRequired()` em todos os campos e índice único no `Email` para facilitar consultas por email no banco de dados.