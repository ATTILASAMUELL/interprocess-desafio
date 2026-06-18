# Interprocess Patient Management API

REST API completa para gerenciamento de pacientes e registros de atendimento, desenvolvida como desafio técnico para a Interprocess.

---

## Sumário

- [Tecnologias](#tecnologias)
- [Arquitetura](#arquitetura)
- [Estrutura de Projetos](#estrutura-de-projetos)
- [Banco de Dados](#banco-de-dados)
- [Segurança](#segurança)
- [Integração de CEP (ViaCEP)](#integração-de-cep-viacep)
- [Como Rodar Localmente](#como-rodar-localmente)
- [Endpoints](#endpoints)
- [Testes](#testes)
- [Swagger](#swagger)
- [Credenciais Padrão](#credenciais-padrão)

---

## Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 10 | Runtime e SDK |
| ASP.NET Core Web API | 10 | Framework HTTP |
| Entity Framework Core | 10 | ORM e migrations |
| SQL Server | 2019+ | Banco de dados |
| JWT Bearer | 10 | Autenticação |
| FluentValidation | 12 | Validação de entrada |
| Swashbuckle (Swagger) | 6.9 | Documentação da API |
| BCrypt.Net | 4 | Hash de senhas |
| xUnit | 3 | Framework de testes |
| Moq | 4 | Mocks nos testes unitários |
| FluentAssertions | 8 | Asserções nos testes |

---

## Arquitetura

O projeto segue **Clean Architecture** com separação clara de responsabilidades em camadas. O fluxo de dependência respeita a regra de dependência: as camadas internas nunca dependem das externas.

```
┌─────────────────────────────────────────────┐
│                    API                      │  ← Controllers, Middleware, Swagger
├─────────────────────────────────────────────┤
│               Application                  │  ← Services, DTOs, Validators, Interfaces
├─────────────────────────────────────────────┤
│                  Domain                     │  ← Entities, Enums, Interfaces de Repositório
├─────────────────────────────────────────────┤
│              Infrastructure                 │  ← EF Core, Repositórios, JWT, BCrypt
└─────────────────────────────────────────────┘
```

### Fluxo de uma requisição

```
Controller → Service (Application) → Repository (Infrastructure) → Database
```

### Princípios aplicados

- **SOLID** — cada classe tem responsabilidade única, dependências injetadas via interfaces
- **Repository Pattern** — acesso ao banco de dados abstraído atrás de interfaces no Domain
- **Service Layer** — regras de negócio exclusivamente na camada Application
- **Dependency Injection** — via `IServiceCollection` nativo do ASP.NET Core
- **Global Exception Handler** — middleware centralizado, sem `try/catch` nos controllers
- **DTOs** — entidades nunca expostas diretamente nos endpoints

---

## Estrutura de Projetos

```
Interprocess.PatientManagement/
│
├── src/
│   │
│   ├── Interprocess.PatientManagement.Domain
│   │   ├── Entities/
│   │   │   ├── Patient.cs
│   │   │   ├── Attendance.cs
│   │   │   └── User.cs
│   │   ├── Enums/
│   │   │   ├── Gender.cs
│   │   │   └── StatusType.cs
│   │   └── Interfaces/
│   │       └── Repositories/
│   │           ├── IPatientRepository.cs
│   │           ├── IAttendanceRepository.cs
│   │           └── IUserRepository.cs
│   │
│   ├── Interprocess.PatientManagement.Application
│   │   ├── DTOs/
│   │   │   ├── Patients/      (Create, Update, Response)
│   │   │   ├── Attendances/   (Create, Update, Response)
│   │   │   ├── Auth/          (LoginRequest, LoginResponse)
│   │   │   └── Address/
│   │   │       └── AddressDto.cs
│   │   ├── Interfaces/
│   │   │   └── Services/
│   │   │       ├── IPatientService.cs
│   │   │       ├── IAttendanceService.cs
│   │   │       ├── IAuthService.cs
│   │   │       ├── IJwtService.cs
│   │   │       ├── IPasswordHasher.cs
│   │   │       └── IAddressService.cs    ← interface do provedor de CEP
│   │   ├── Services/
│   │   │   ├── PatientService.cs
│   │   │   ├── AttendanceService.cs
│   │   │   └── AuthService.cs
│   │   ├── Validators/
│   │   │   ├── Patients/      (Create, Update + CpfValidator)
│   │   │   ├── Attendances/   (Create, Update)
│   │   │   └── Auth/          (LoginRequest)
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs
│   │
│   ├── Interprocess.PatientManagement.Infrastructure
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── DbSeeder.cs
│   │   │   ├── Configurations/  (Fluent API: Patient, Attendance, User)
│   │   │   └── Migrations/
│   │   ├── Repositories/
│   │   │   ├── PatientRepository.cs
│   │   │   ├── AttendanceRepository.cs
│   │   │   └── UserRepository.cs
│   │   ├── Services/
│   │   │   ├── JwtService.cs
│   │   │   ├── BcryptPasswordHasher.cs
│   │   │   └── ViaCepAddressService.cs   ← implementação concreta do IAddressService
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs
│   │
│   └── Interprocess.PatientManagement.Api
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── PatientsController.cs
│       │   ├── AttendancesController.cs
│       │   └── AddressController.cs      ← GET /api/address/{cep}
│       ├── Middleware/
│       │   └── GlobalExceptionHandler.cs
│       ├── Extensions/
│       │   ├── JwtExtensions.cs
│       │   └── SwaggerExtensions.cs
│       ├── Models/
│       │   └── ApiResponse.cs
│       └── Program.cs
│
└── tests/
    │
    ├── Interprocess.PatientManagement.UnitTests
    │   └── Services/
    │       ├── PatientServiceTests.cs
    │       ├── AttendanceServiceTests.cs
    │       └── AuthServiceTests.cs
    │
    └── Interprocess.PatientManagement.IntegrationTests
        ├── Controllers/
        │   ├── AuthControllerTests.cs
        │   ├── PatientsControllerTests.cs
        │   └── AttendancesControllerTests.cs
        └── Fixtures/
            ├── CustomWebApplicationFactory.cs
            └── IntegrationTestBase.cs
```

---

## Banco de Dados

### Tabelas

**Patients**
| Coluna | Tipo | Observação |
|---|---|---|
| Id | uniqueidentifier | PK, UUID gerado pela aplicação |
| FullName | nvarchar(200) | Obrigatório |
| BirthDate | date | Obrigatório |
| Cpf | nvarchar(14) | Obrigatório, único |
| Gender | int | Enum: Male=1, Female=2, Other=3 |
| ZipCode | nvarchar(10) | Opcional |
| City | nvarchar(100) | Opcional |
| District | nvarchar(100) | Opcional |
| Street | nvarchar(200) | Opcional |
| Complement | nvarchar(100) | Opcional |
| Status | int | Active=1, Inactive=2 |
| CreatedAt | datetime2 | Preenchido automaticamente |
| UpdatedAt | datetime2 | Atualizado a cada modificação |

**Attendances**
| Coluna | Tipo | Observação |
|---|---|---|
| Id | uniqueidentifier | PK |
| PatientId | uniqueidentifier | FK → Patients |
| AttendanceDate | datetime2 | Obrigatório, não pode ser futuro |
| Description | nvarchar(max) | Suporta texto longo e quebra de linha |
| Status | int | Active=1, Inactive=2 |
| CreatedAt | datetime2 | |
| UpdatedAt | datetime2 | |

**Users**
| Coluna | Tipo | Observação |
|---|---|---|
| Id | uniqueidentifier | PK |
| Name | nvarchar(200) | |
| Email | nvarchar(200) | Único |
| PasswordHash | nvarchar(max) | BCrypt |
| Status | int | Active=1, Inactive=2 |
| CreatedAt | datetime2 | |
| UpdatedAt | datetime2 | |

### Configuração do banco (Fluent API)

Todas as configurações de mapeamento estão em `Infrastructure/Data/Configurations/` usando `IEntityTypeConfiguration<T>`. Nenhuma configuração via Data Annotations nas entidades.

### Deleção lógica

Nenhum registro é deletado fisicamente. Pacientes e atendimentos são inativados via `PATCH /{id}/inactivate`, alterando o campo `Status` para `Inactive`.

---

## Segurança

- **JWT Bearer** — todos os endpoints (exceto `/api/auth/login`) exigem token válido no header `Authorization: Bearer {token}`
- **BCrypt** — senhas armazenadas com hash BCrypt, nunca em texto puro
- **JWT Secret via variável de ambiente** — nunca hardcoded no código ou em arquivos versionados
- **Global Exception Handler** — erros internos retornam mensagem genérica, sem expor stack trace
- **Entity Framework** — todas as queries passam pelo ORM, sem SQL inline (proteção contra SQL Injection)
- **CORS configurado** — política definida em `Program.cs`
- **HTTPS habilitado**

---

## Integração de CEP (ViaCEP)

### Como funciona

O frontend chama a rota `GET /api/address/{cep}` da **nossa própria API**, que por sua vez consulta o serviço externo configurado (atualmente o ViaCEP) e retorna os dados do endereço padronizados. O cliente Angular nunca fala diretamente com o ViaCEP.

```
Frontend → GET /api/address/{cep} → AddressController → IAddressService → ViaCEP
```

### Arquitetura modular (troca de provedor)

A integração foi implementada com **interface + implementação desacoplada**, seguindo o mesmo padrão Clean Architecture do restante do projeto:

```
Application/
├── DTOs/
│   └── Address/
│       └── AddressDto.cs          ← contrato de resposta (ZipCode, Street, District, City, State)
└── Interfaces/
    └── Services/
        └── IAddressService.cs     ← interface independente de provedor

Infrastructure/
└── Services/
    └── ViaCepAddressService.cs    ← implementação concreta usando ViaCEP
```

**Para trocar o provedor de CEP** (ex.: ApiCEP, OpenCEP, BrasilAPI), basta:

1. Criar uma nova classe em `Infrastructure/Services/` implementando `IAddressService`:

```csharp
public class BrasilApiAddressService : IAddressService
{
    public async Task<AddressDto?> GetByZipCodeAsync(string zipCode, CancellationToken ct = default)
    {
        // implementação com o novo provedor
    }
}
```

2. Alterar **uma única linha** em `Infrastructure/Extensions/ServiceCollectionExtensions.cs`:

```csharp
// antes
services.AddHttpClient<IAddressService, ViaCepAddressService>(client => { ... });

// depois
services.AddHttpClient<IAddressService, BrasilApiAddressService>(client => { ... });
```

Zero mudança nos controllers, serviços de domínio ou no frontend.

### Configuração da URL base

A URL do provedor é configurada via `appsettings.json` (sem hardcode no código):

```json
{
  "ExternalServices": {
    "AddressProvider": {
      "BaseUrl": "https://viacep.com.br/"
    }
  }
}
```

Para alterar o endpoint basta mudar o valor acima ou sobrescrever via variável de ambiente:

```powershell
$env:ExternalServices__AddressProvider__BaseUrl = "https://brasilapi.com.br/api/cep/v1/"
```

### Endpoint de consulta

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| GET | `/api/address/{cep}` | Sim (JWT) | Retorna endereço a partir do CEP |

**Exemplo de resposta:**

```json
{
  "success": true,
  "data": {
    "zipCode": "01310-100",
    "street": "Avenida Paulista",
    "district": "Bela Vista",
    "city": "São Paulo",
    "state": "SP"
  },
  "message": null,
  "errors": null
}
```

---

## Como Rodar Localmente

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local, Docker ou Azure)
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

### 1. Clonar e acessar o projeto

```bash
cd C:\interprocess\Interprocess.PatientManagement
```

### 2. Configurar a connection string

Edite `src/Interprocess.PatientManagement.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PatientManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Ou use autenticação por usuário/senha:

```
Server=localhost;Database=PatientManagement;User Id=sa;Password=SuaSenha;TrustServerCertificate=True;
```

### 3. Definir o JWT Secret (obrigatório)

O secret **nunca** deve ficar hardcoded. Para desenvolvimento, a forma mais simples é via variável de ambiente na sessão atual:

**PowerShell:**
```powershell
$env:Jwt__Secret = "c60373OqKwDeyOzL4rAVKD+wlR5uL7LafHK/2h3skpDVipkcjawagfs8dUbNZBjYFBZ7rL7BM82W7nTvBbdTFQ=="
```

**Bash/Linux:**
```bash
export Jwt__Secret="c60373OqKwDeyOzL4rAVKD+wlR5uL7LafHK/2h3skpDVipkcjawagfs8dUbNZBjYFBZ7rL7BM82W7nTvBbdTFQ=="
```

> O `launchSettings.json` já inclui essa chave para fins de desenvolvimento local. Em produção, use variável de ambiente do sistema operacional ou um secret manager.

### 4. Aplicar as migrations

```bash
dotnet ef database update \
  --project src/Interprocess.PatientManagement.Infrastructure \
  --startup-project src/Interprocess.PatientManagement.Api
```

O banco é criado automaticamente. Na primeira execução da API, o `DbSeeder` cria o usuário administrador.

### 5. Subir a API

```bash
# Porta padrão (http://localhost:5000)
dotnet run --project src/Interprocess.PatientManagement.Api --launch-profile http

# Porta customizada
dotnet run --project src/Interprocess.PatientManagement.Api --urls "http://localhost:8080"

# HTTPS + HTTP
dotnet run --project src/Interprocess.PatientManagement.Api --urls "https://localhost:5001;http://localhost:5000"
```

A API sobe, aplica migrations pendentes automaticamente e cria o usuário admin se não existir.

### 6. Acessar o Swagger

```
http://localhost:5000/swagger
```

---

## Endpoints

### Auth

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| POST | `/api/auth/login` | Não | Autentica e retorna JWT |

### Patients

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| GET | `/api/patients` | Sim | Lista pacientes com filtros |
| GET | `/api/patients/{id}` | Sim | Busca paciente por ID |
| POST | `/api/patients` | Sim | Cadastra novo paciente |
| PUT | `/api/patients/{id}` | Sim | Atualiza paciente |
| PATCH | `/api/patients/{id}/inactivate` | Sim | Inativa paciente (deleção lógica) |

**Filtros disponíveis (GET /api/patients):**
- `fullName` — busca parcial por nome
- `cpf` — busca exata por CPF
- `status` — `1` (Ativo) ou `2` (Inativo)

### Attendances

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| GET | `/api/attendances` | Sim | Lista atendimentos com filtros |
| GET | `/api/attendances/{id}` | Sim | Busca atendimento por ID |
| POST | `/api/attendances` | Sim | Registra novo atendimento |
| PUT | `/api/attendances/{id}` | Sim | Atualiza atendimento |
| PATCH | `/api/attendances/{id}/inactivate` | Sim | Inativa atendimento |

**Filtros disponíveis (GET /api/attendances):**
- `patientId` — filtra por paciente (UUID)
- `status` — `1` (Ativo) ou `2` (Inativo)
- `startDate` — data inicial do período (ISO 8601)
- `endDate` — data final do período (ISO 8601)

### Formato de resposta padrão

Todos os endpoints retornam o mesmo envelope:

```json
{
  "success": true,
  "data": { ... },
  "message": null,
  "errors": null
}
```

Em caso de erro:

```json
{
  "success": false,
  "data": null,
  "message": "A patient with this CPF already exists.",
  "errors": ["CPF is required.", "Full name is required."]
}
```

### Regras de negócio

- CPF deve ser único e matematicamente válido (algoritmo de dígitos verificadores)
- Registros nunca são deletados fisicamente
- Apenas pacientes com `Status = Active` podem receber atendimentos
- `AttendanceDate` não pode ser uma data futura
- `Description` aceita texto longo com quebras de linha (`nvarchar(max)`)

---

## Testes

### Rodar todos os testes

```bash
dotnet test Interprocess.PatientManagement.slnx
```

### Rodar por projeto

```bash
# Unitários
dotnet test tests/Interprocess.PatientManagement.UnitTests

# Integração
dotnet test tests/Interprocess.PatientManagement.IntegrationTests
```

### Resultado atual

```
Total de testes: 24
     Aprovados: 24
     Com falha:  0
```

### Testes Unitários (12)

Utilizam **xUnit + Moq + FluentAssertions**. Repositórios são mockados — nenhuma dependência de banco de dados.

| Classe | Casos cobertos |
|---|---|
| `PatientServiceTests` | Criar paciente válido, impedir CPF duplicado, atualizar, inativar |
| `AttendanceServiceTests` | Criar atendimento válido, impedir data futura, impedir paciente inativo, atualizar, inativar |
| `AuthServiceTests` | Login com credenciais válidas, rejeitar usuário inexistente, rejeitar senha errada |

### Testes de Integração (12)

Utilizam **WebApplicationFactory + banco InMemory**. Executam o pipeline real da API: middleware, autenticação JWT, validações FluentValidation, serviços e repositórios.

| Classe | Casos cobertos |
|---|---|
| `AuthControllerTests` | Login com sucesso, login inválido |
| `PatientsControllerTests` | Criar, buscar por ID, filtrar por CPF, filtrar por nome, inativar |
| `AttendancesControllerTests` | Criar, buscar por ID, filtrar por paciente, filtrar por período, inativar |

### Estratégia dos testes de integração

- Banco de dados InMemory isolado por classe de teste (`IClassFixture`)
- JWT Secret injetado via variável de ambiente no construtor estático da factory
- `WebApplicationFactory` substitui o `DbContextOptions` do SQL Server pelo InMemory sem conflito de providers
- Seed automático do usuário de teste antes de cada conjunto de testes
- Autenticação JWT realizada automaticamente na inicialização via `IAsyncLifetime`

---

## Swagger

Acesse `http://localhost:5000/swagger` após subir a API.

### Autenticando no Swagger

1. Faça login em `POST /api/auth/login` com as credenciais abaixo
2. Copie o campo `token` da resposta
3. Clique em **Authorize** (cadeado no topo da página)
4. Digite `Bearer {seu_token}` e clique em **Authorize**
5. Todos os endpoints protegidos passam a funcionar

---

## Credenciais Padrão

Criadas automaticamente pelo `DbSeeder` na primeira execução:

| Campo | Valor |
|---|---|
| Email | `admin@interprocess.com` |
| Senha | `Admin@123` |

---

## Variáveis de Ambiente

| Variável | Obrigatória | Descrição |
|---|---|---|
| `Jwt__Secret` | **Sim** | Chave de assinatura do JWT (mínimo 32 caracteres) |
| `Jwt__Issuer` | Não | Issuer do token (padrão: `Interprocess.PatientManagement`) |
| `Jwt__Audience` | Não | Audience do token (padrão: `Interprocess.PatientManagement`) |
| `Jwt__ExpirationMinutes` | Não | Expiração do token em minutos (padrão: `60`) |
| `ConnectionStrings__DefaultConnection` | **Sim** | Connection string do SQL Server |
| `ExternalServices__AddressProvider__BaseUrl` | Não | URL base do provedor de CEP (padrão: `https://viacep.com.br/`) |

> Em produção, **nunca** use o `launchSettings.json` para definir secrets. Use variáveis de ambiente do sistema, Azure Key Vault, AWS Secrets Manager ou equivalente.

---

## Gerar nova chave JWT

```powershell
$bytes = New-Object byte[] 64
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```
## Documentação:
