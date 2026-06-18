# Interprocess — Sistema de Gerenciamento de Pacientes

Solução completa para gerenciamento de pacientes e atendimentos, composta por uma **API REST .NET 10** e uma **SPA Angular 21**, desenvolvida como desafio técnico seletivo.

---

## Sumário

- [Visão Geral](#visão-geral)
- [Projetos](#projetos)
- [Como Rodar](#como-rodar)
- [Backend](#backend)
- [Frontend](#frontend)
- [Integração de CEP](#integração-de-cep)
- [Credenciais Padrão](#credenciais-padrão)

---

## Visão Geral

```
C:\interprocess\
├── Interprocess.PatientManagement\        ← API REST (.NET 10)
└── Interprocess.PatientManagement.Web\   ← SPA (Angular 21)
```

O frontend consome exclusivamente a API do backend. Toda comunicação é autenticada via **JWT Bearer Token**.

```
[Angular SPA :4200] ──► [.NET API :5000] ──► [SQL Server]
                                   └──► [ViaCEP]
```

---

## Projetos

| Projeto | Tecnologia | Porta padrão |
|---|---|---|
| `Interprocess.PatientManagement` | .NET 10, EF Core, SQL Server, JWT | `http://localhost:5000` |
| `Interprocess.PatientManagement.Web` | Angular 21, TypeScript, SCSS | `http://localhost:4200` |

---

## Como Rodar

### Pré-requisitos

| Ferramenta | Versão |
|---|---|
| .NET SDK | 10 |
| Node.js | 20+ |
| SQL Server | 2019+ |
| Angular CLI | `npm install -g @angular/cli` |
| dotnet-ef | `dotnet tool install --global dotnet-ef` |

### 1. Backend

```powershell
cd C:\interprocess\Interprocess.PatientManagement

# Definir JWT Secret (obrigatório)
$env:Jwt__Secret = "c60373OqKwDeyOzL4rAVKD+wlR5uL7LafHK/2h3skpDVipkcjawagfs8dUbNZBjYFBZ7rL7BM82W7nTvBbdTFQ=="

# Aplicar migrations e criar banco
dotnet ef database update `
  --project src/Interprocess.PatientManagement.Infrastructure `
  --startup-project src/Interprocess.PatientManagement.Api

# Subir a API
dotnet run --project src/Interprocess.PatientManagement.Api --launch-profile http
```

A API sobe em `http://localhost:5000`. Na primeira execução cria o banco e o usuário admin automaticamente.

### 2. Frontend

```powershell
cd C:\interprocess\Interprocess.PatientManagement.Web

npm install
ng serve
```

Acesse `http://localhost:4200`.

---

## Backend

### Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 10 / ASP.NET Core | Framework HTTP |
| Entity Framework Core 10 | ORM e migrations |
| SQL Server | Banco de dados |
| JWT Bearer | Autenticação |
| FluentValidation 12 | Validação de entrada |
| BCrypt.Net | Hash de senhas |
| Swashbuckle (Swagger) 6.9 | Documentação |
| xUnit + Moq + FluentAssertions | Testes |

### Arquitetura — Clean Architecture

```
┌─────────────────────────────────────┐
│               API                   │  Controllers, Middleware, Swagger
├─────────────────────────────────────┤
│           Application               │  Services, DTOs, Validators, Interfaces
├─────────────────────────────────────┤
│             Domain                  │  Entities, Enums, Interfaces de Repositório
├─────────────────────────────────────┤
│          Infrastructure             │  EF Core, Repositórios, JWT, BCrypt, ViaCEP
└─────────────────────────────────────┘
```

A regra de dependência é sempre de fora para dentro — camadas internas nunca conhecem as externas.

### Estrutura

```
Interprocess.PatientManagement/
├── src/
│   ├── Domain/            Entities, Enums, Interfaces de repositório
│   ├── Application/       Services, DTOs, Validators, IAddressService
│   ├── Infrastructure/    EF Core, Repos, JWT, BCrypt, ViaCepAddressService
│   └── Api/               Controllers, Middleware, Program.cs
└── tests/
    ├── UnitTests/          12 testes — Services com Moq
    └── IntegrationTests/   12 testes — Controllers com WebApplicationFactory
```

### Endpoints

**Auth**
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/api/auth/login` | Não | Autentica e retorna JWT |

**Pacientes**
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/patients` | Sim | Lista com filtros (nome, CPF, status) |
| GET | `/api/patients/{id}` | Sim | Busca por ID |
| POST | `/api/patients` | Sim | Cadastra paciente |
| PUT | `/api/patients/{id}` | Sim | Atualiza paciente |
| PATCH | `/api/patients/{id}/inactivate` | Sim | Inativa (deleção lógica) |

**Atendimentos**
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/attendances` | Sim | Lista com filtros (paciente, período, status) |
| GET | `/api/attendances/{id}` | Sim | Busca por ID |
| POST | `/api/attendances` | Sim | Registra atendimento |
| PUT | `/api/attendances/{id}` | Sim | Atualiza atendimento |
| PATCH | `/api/attendances/{id}/inactivate` | Sim | Inativa |

**Endereço**
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| GET | `/api/address/{cep}` | Sim | Retorna endereço pelo CEP via ViaCEP |

### Swagger

```
http://localhost:5000/swagger
```

Todas as descrições estão em português. Para autenticar: faça login, copie o `token` e clique em **Authorize → Bearer {token}**.

### Testes

```powershell
dotnet test Interprocess.PatientManagement.slnx
```

```
Total: 24  |  Passando: 24  |  Falhas: 0
```

### Variáveis de Ambiente

| Variável | Obrigatória | Padrão |
|---|---|---|
| `Jwt__Secret` | **Sim** | — |
| `ConnectionStrings__DefaultConnection` | **Sim** | — |
| `Jwt__ExpirationMinutes` | Não | `60` |
| `ExternalServices__AddressProvider__BaseUrl` | Não | `https://viacep.com.br/` |

---

## Frontend

### Tecnologias

| Tecnologia | Uso |
|---|---|
| Angular 21 | Framework principal |
| TypeScript 5.x | Linguagem |
| RxJS 7.x | Programação reativa |
| SCSS + CSS Variables | Design system próprio |
| Vitest | Testes unitários |

Sem bibliotecas externas de UI (Bootstrap, Material, etc.).

### Arquitetura — Feature-based

```
src/app/
├── core/        Guards, interceptors, serviços e modelos singleton
├── shared/      Componentes, pipes e diretivas reutilizáveis
├── layout/      Header, Sidebar, Footer, MainLayout
└── features/    auth · patients · attendances · dashboard
```

**Padrões aplicados:** Standalone Components, Signals (`signal()`, `computed()`), Lazy Loading, Functional Guards, Functional Interceptors, New Control Flow (`@if`, `@for`, `@switch`).

### Funcionalidades

| Tela | Rota | Descrição |
|---|---|---|
| Login | `/auth/login` | Layout split-screen com branding Interprocess |
| Dashboard | `/dashboard` | 4 KPIs + tabelas de pacientes e atendimentos recentes |
| Pacientes | `/patients` | Listagem com filtros, paginação e inativação |
| Novo/Editar Paciente | `/patients/new` · `/patients/:id/edit` | Formulário com validação de CPF e busca de CEP automática |
| Atendimentos | `/attendances` | Listagem com filtros por paciente, período e status |
| Novo/Editar Atendimento | `/attendances/new` · `/attendances/:id/edit` | Formulário com seletor de paciente e data/hora |

### Design System

Todas as cores são definidas como CSS Custom Properties em `src/styles.scss`. Nenhum componente usa cores hardcoded.

```scss
--color-primary:       #40C4FF;   /* azul Interprocess */
--color-primary-fg:    #0a1929;   /* texto sobre primário */
--color-sidebar-bg:    #0a1929;
--color-bg:            #f1f5f9;
--color-surface:       #ffffff;
```

Para alterar a identidade visual, edite apenas `styles.scss`.

### Testes

```powershell
cd C:\interprocess\Interprocess.PatientManagement.Web
ng test
```

```
Total: 24  |  Passando: 24  |  Falhas: 0
```

---

## Integração de CEP

O frontend não fala diretamente com o ViaCEP. A consulta passa pela API:

```
[Patient Form] → GET /api/address/{cep} → [AddressController]
                                               ↓
                                       IAddressService
                                               ↓
                                    ViaCepAddressService → ViaCEP
```

**Para trocar o provedor** (ex.: BrasilAPI), crie uma classe implementando `IAddressService` e altere **uma linha** em `Infrastructure/Extensions/ServiceCollectionExtensions.cs`:

```csharp
services.AddHttpClient<IAddressService, BrasilApiAddressService>(client => { ... });
```

Zero mudança no frontend ou nos controllers.

---

## Credenciais Padrão

Criadas automaticamente pelo `DbSeeder` na primeira execução da API:

| Campo | Valor |
|---|---|
| E-mail | `admin@interprocess.com` |
| Senha | `Admin@123` |

---

## Documentação detalhada

- [README do Backend](Interprocess.PatientManagement/README.md)
- [README do Frontend](Interprocess.PatientManagement.Web/README.md)


## IMAGENS

![alt text](image-3.png)

![alt text](image-2.png)

![alt text](image.png)

![alt text](image-1.png)