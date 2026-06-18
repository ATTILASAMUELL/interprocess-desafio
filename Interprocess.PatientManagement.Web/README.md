# Interprocess Patient Management — Frontend

Aplicação SPA Angular para gerenciamento de pacientes e atendimentos, consumindo a [API REST](../Interprocess.PatientManagement/README.md) do projeto backend.

---

## Sumário

- [Tecnologias](#tecnologias)
- [Arquitetura](#arquitetura)
- [Estrutura de Pastas](#estrutura-de-pastas)
- [Design System](#design-system)
- [Funcionalidades](#funcionalidades)
- [Como Rodar](#como-rodar)
- [Testes](#testes)
- [Variáveis de Ambiente](#variáveis-de-ambiente)
- [Integração com a API](#integração-com-a-api)

---

## Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| Angular | 21 | Framework principal |
| TypeScript | 5.x | Linguagem |
| Angular CLI | 21.1.4 | Tooling |
| Vitest | — | Testes unitários |
| RxJS | 7.x | Programação reativa |
| SCSS | — | Estilização (CSS Variables) |
| Node.js | 24.x | Runtime |

**Sem** bibliotecas externas de UI (Bootstrap, Material, etc.) — design system próprio via CSS Custom Properties.

---

## Arquitetura

```
Feature-based Architecture com separação em camadas:

src/app/
├── core/           ← Singleton: serviços, modelos, guards, interceptors
├── shared/         ← Componentes/pipes/diretivas reutilizáveis
├── layout/         ← Estrutura visual: Header, Sidebar, Footer, MainLayout
└── features/       ← Módulos de negócio: auth, patients, attendances
```

### Princípios aplicados

- **Standalone Components** — sem NgModules (Angular 17+)
- **Signals** — estado reativo (`signal()`, `computed()`, `input()`, `output()`)
- **Lazy Loading** — todas as rotas carregam sob demanda via `loadComponent()` / `loadChildren()`
- **Functional Guards** — `CanActivateFn` sem classes
- **Functional Interceptors** — `HttpInterceptorFn` registrado via `provideHttpClient(withInterceptors([...]))`
- **New Control Flow** — `@if`, `@for`, `@switch` (Angular 17+)

---

## Estrutura de Pastas

```
src/
├── app/
│   ├── core/
│   │   ├── guards/
│   │   │   └── auth.guard.ts               ← Protege rotas autenticadas
│   │   ├── interceptors/
│   │   │   ├── auth.interceptor.ts         ← Injeta Bearer token em todas as requisições
│   │   │   └── error.interceptor.ts        ← Tratamento global de erros HTTP
│   │   ├── models/
│   │   │   ├── api-response.model.ts       ← ApiResponse<T> genérico
│   │   │   ├── auth.model.ts               ← LoginRequest, LoginResponse
│   │   │   ├── patient.model.ts            ← Patient, Gender, StatusType
│   │   │   ├── attendance.model.ts         ← Attendance, filtros
│   │   │   └── address.model.ts            ← AddressResult (busca de CEP)
│   │   └── services/
│   │       ├── storage.service.ts          ← Wrapper localStorage (token + usuário)
│   │       ├── auth.service.ts             ← Login, logout, currentUser signal
│   │       ├── patient.service.ts          ← CRUD de pacientes
│   │       ├── attendance.service.ts       ← CRUD de atendimentos
│   │       ├── address.service.ts          ← Busca de endereço por CEP (via API)
│   │       └── notification.service.ts     ← Toast notifications (Signals)
│   │
│   ├── shared/
│   │   ├── components/
│   │   │   ├── data-table/                 ← Tabela com paginação client-side
│   │   │   ├── loading/                    ← Spinner de carregamento
│   │   │   ├── empty-state/                ← Estado vazio de listagem
│   │   │   ├── page-header/                ← Cabeçalho de página com botão de ação
│   │   │   ├── form-field/                 ← Wrapper de campo com label e erros
│   │   │   ├── confirm-dialog/             ← Dialog de confirmação (Signal-based)
│   │   │   └── notification/               ← Componente de toast
│   │   ├── directives/
│   │   │   └── cpf-mask.directive.ts       ← Máscara de CPF (000.000.000-00)
│   │   └── pipes/
│   │       ├── cpf.pipe.ts                 ← Formata CPF para exibição
│   │       ├── gender.pipe.ts              ← Enum → texto (Masculino/Feminino/Outro)
│   │       ├── status.pipe.ts              ← Enum → texto (Ativo/Inativo)
│   │       └── date-br.pipe.ts             ← Data ISO → formato pt-BR
│   │
│   ├── layout/
│   │   ├── header/                         ← Barra superior com avatar e logout
│   │   ├── sidebar/                        ← Menu lateral (responsivo)
│   │   ├── footer/                         ← Rodapé com ano atual
│   │   └── main-layout/                    ← Composição do layout autenticado
│   │
│   ├── features/
│   │   ├── auth/
│   │   │   ├── login/                      ← Tela de login com JWT
│   │   │   └── auth.routes.ts
│   │   ├── patients/
│   │   │   ├── patient-list/               ← Listagem com filtros e paginação
│   │   │   ├── patient-form/               ← Cadastro e edição com busca de CEP
│   │   │   └── patients.routes.ts
│   │   └── attendances/
│   │       ├── attendance-list/            ← Listagem com filtros e paginação
│   │       ├── attendance-form/            ← Cadastro e edição
│   │       └── attendances.routes.ts
│   │
│   ├── app.routes.ts                       ← Roteamento principal
│   ├── app.config.ts                       ← Bootstrap da aplicação
│   └── app.ts                              ← Componente raiz (<router-outlet>)
│
├── environments/
│   ├── environment.ts                      ← Dev: apiUrl = http://localhost:5000/api
│   └── environment.prod.ts                 ← Prod: apiUrl = /api
│
└── styles.scss                             ← Design system global (CSS Variables)
```

---

## Design System

Todas as cores, sombras e dimensões são definidas como **CSS Custom Properties** em `src/styles.scss` e nunca repetidas nos componentes.

```scss
/* src/styles.scss — :root */

/* Paleta principal */
--color-primary:       #40C4FF;   /* azul Interprocess */
--color-primary-hover: #00B0F0;
--color-primary-fg:    #0a1929;   /* texto sobre fundo primário */
--color-primary-light: #E1F5FE;
--color-primary-focus: rgba(64, 196, 255, 0.2);

/* Superfícies */
--color-bg:            #f1f5f9;
--color-surface:       #ffffff;
--color-border:        #e2e8f0;

/* Texto */
--color-text:          #1e293b;
--color-text-muted:    #64748b;

/* Feedback */
--color-success:       #16a34a;
--color-error:         #dc2626;
--color-warning:       #d97706;
--color-info:          #2563eb;

/* Sidebar */
--color-sidebar-bg:         #0a1929;
--color-sidebar-text:       #b0c8d8;
--color-sidebar-item-hover: rgba(255, 255, 255, 0.08);
--color-sidebar-divider:    rgba(255, 255, 255, 0.08);
--color-sidebar-overlay:    rgba(0, 0, 0, 0.4);

/* Login */
--color-login-bg-from: #0a1929;
--color-login-bg-mid:  #013a55;
--color-login-bg-to:   #016082;

/* Tabela */
--color-table-head-bg:  #f8fafc;
--color-table-row-hover: #fafbfc;
```

Para **alterar a identidade visual**, basta editar as variáveis em `styles.scss` — todos os componentes refletem automaticamente.

---

## Funcionalidades

### Autenticação
- Login com e-mail e senha
- JWT armazenado no `localStorage` via `StorageService`
- `AuthGuard` protege todas as rotas internas
- `AuthInterceptor` injeta o token em toda requisição HTTP
- `ErrorInterceptor` captura 401 e faz logout automático
- Logout com dialog de confirmação

### Pacientes (`/patients`)
| Rota | Descrição |
|---|---|
| `/patients` | Listagem com filtros por nome, CPF e status |
| `/patients/new` | Cadastro com validação de CPF brasileiro |
| `/patients/:id/edit` | Edição com carregamento do registro |

Validações do formulário:
- CPF: algoritmo completo de verificação dos dígitos verificadores
- Data de nascimento: não permite data futura
- Busca de CEP: ao sair do campo CEP, consulta `GET /api/address/{cep}` e preenche logradouro, bairro e cidade automaticamente
- Inativação com confirmação via dialog

### Atendimentos (`/attendances`)
| Rota | Descrição |
|---|---|
| `/attendances` | Listagem com filtros por paciente, período e status |
| `/attendances/new` | Registro com seleção de paciente |
| `/attendances/:id/edit` | Edição do atendimento |

Validações:
- Data/hora do atendimento: não permite data futura
- Apenas pacientes ativos podem ser selecionados

### Componentes compartilhados
| Componente | Descrição |
|---|---|
| `DataTableComponent` | Tabela com paginação client-side, colunas configuráveis e ações |
| `FormFieldComponent` | Wrapper com label, indicador de obrigatório e mensagens de erro em português |
| `ConfirmDialogComponent` | Dialog modal com Promise-based API |
| `NotificationComponent` | Toast de feedback (success, error, warning, info) |
| `LoadingComponent` | Spinner inline ou de tela cheia |
| `EmptyStateComponent` | Estado vazio de listagem |
| `PageHeaderComponent` | Cabeçalho de página com botão de ação |

---

## Como Rodar

### Pré-requisitos

- Node.js 20+
- Angular CLI 21: `npm install -g @angular/cli`
- API backend rodando em `http://localhost:5000`

### Instalação

```powershell
cd C:\interprocess\Interprocess.PatientManagement.Web
npm install
```

### Desenvolvimento

```powershell
ng serve
# Acesse: http://localhost:4200
```

### Build de produção

```powershell
ng build
# Artefatos gerados em: dist/Interprocess.PatientManagement.Web/
```

### Credenciais padrão (backend seeded)

```
E-mail: admin@interprocess.com
Senha:  Admin@123
```

---

## Testes

Testes unitários com **Vitest** (framework padrão do Angular 21).

```powershell
# Executar todos os testes
ng test

# Executar com cobertura
ng test --coverage
```

### Cobertura atual

| Arquivo | Testes |
|---|---|
| `app.spec.ts` | 2 testes — criação e router-outlet |
| `auth.service.spec.ts` | 4 testes — login, logout, isAuthenticated |
| `auth.guard.spec.ts` | 3 testes — permitir, redirecionar, token expirado |
| `auth.interceptor.spec.ts` | 2 testes — com token, sem token |
| `patient.service.spec.ts` | 4 testes — getAll, filtros, create, inactivate |
| `login.component.spec.ts` | 4 testes — render, validação, submit, erro |
| `patient-list.component.spec.ts` | 5 testes — load, exibição, filtro, clearFilters |

**Total: 24 testes passando**

---

## Variáveis de Ambiente

| Arquivo | `apiUrl` | Uso |
|---|---|---|
| `environment.ts` | `http://localhost:5000/api` | Desenvolvimento local |
| `environment.prod.ts` | `/api` | Produção (proxy reverso) |

Para apontar para outro backend, edite `src/environments/environment.ts`.

---

## Integração com a API

Todos os serviços Angular consomem a API REST do backend. O `AuthInterceptor` injeta automaticamente o header `Authorization: Bearer {token}` em todas as requisições autenticadas.

### Endpoints consumidos

| Serviço Angular | Método | Endpoint |
|---|---|---|
| `AuthService.login()` | POST | `/api/auth/login` |
| `PatientService.getAll()` | GET | `/api/patients` |
| `PatientService.getById()` | GET | `/api/patients/{id}` |
| `PatientService.create()` | POST | `/api/patients` |
| `PatientService.update()` | PUT | `/api/patients/{id}` |
| `PatientService.inactivate()` | PATCH | `/api/patients/{id}/inactivate` |
| `AttendanceService.getAll()` | GET | `/api/attendances` |
| `AttendanceService.getById()` | GET | `/api/attendances/{id}` |
| `AttendanceService.create()` | POST | `/api/attendances` |
| `AttendanceService.update()` | PUT | `/api/attendances/{id}` |
| `AttendanceService.inactivate()` | PATCH | `/api/attendances/{id}/inactivate` |
| `AddressService.getByCep()` | GET | `/api/address/{cep}` |

### Fluxo de autenticação

```
Login → POST /api/auth/login
      → Recebe { token, expiresAt, name, email }
      → StorageService.setToken() + setUser()
      → AuthService.currentUser signal atualizado
      → Redireciona para /patients

Logout → DialogService.open() → confirmação
       → StorageService.clear()
       → Router.navigate(['/auth/login'])

Requisição → AuthInterceptor adiciona Authorization: Bearer {token}
           → Se 401 → ErrorInterceptor → logout automático
```

### Integração de CEP

```
Input CEP (blur) → AddressService.getByCep(cep)
                 → GET /api/address/{cep}          ← nossa API
                 → API consulta ViaCEP internamente
                 → Retorna { zipCode, street, district, city, state }
                 → FormControl.patchValue() auto-preenche campos
```

O provider de CEP é **intercambiável no backend** sem nenhuma alteração no frontend.


![alt text](image.png)

![alt text](image-1.png)

![alt text](image-2.png)
