# TaskFlow Pro

A full-stack Task & Project Management System built with **ASP.NET Core 8**, **Angular 17**, and **SQL Server**.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Angular 17 (Standalone components, Signals) |
| Backend | ASP.NET Core 8 Web API |
| Database | SQL Server + Entity Framework Core 8 |
| Auth | JWT Bearer tokens + Role-based access |
| Charts | Chart.js |
| Deployment | Docker + Docker Compose / Azure |

---

## Features

- JWT Authentication with role-based access (Admin / Manager / Member)
- Projects CRUD with status tracking and progress
- Tasks CRUD with status, priority, assignment, due dates
- Pagination, search, and multi-field filtering on all lists
- Dashboard analytics with 3 Chart.js charts
- Inline status updates on tasks table
- Overdue task highlighting
- EF Core migrations + seed data (3 users, 3 projects, 6 tasks)
- CORS configured for Angular dev server
- Swagger UI with JWT support

---

## Folder Structure

```
TaskFlowPro/
├── backend/
│   └── TaskFlowPro.API/
│       ├── Controllers/          # AuthController, ProjectsController, TasksController, DashboardController
│       ├── Data/                 # AppDbContext (EF Core)
│       ├── DTOs/                 # Request/Response models
│       ├── Helpers/              # JwtHelper
│       ├── Models/               # User, Project, TaskItem + enums
│       ├── Services/             # AuthService, ProjectService, TaskService, DashboardService
│       ├── appsettings.json
│       ├── Dockerfile
│       └── Program.cs
├── frontend/
│   └── taskflow-ui/
│       ├── src/app/
│       │   ├── core/
│       │   │   ├── guards/       # authGuard, roleGuard
│       │   │   ├── interceptors/ # jwtInterceptor
│       │   │   └── services/     # AuthService, ProjectService, TaskService, DashboardService
│       │   ├── features/
│       │   │   ├── auth/         # LoginComponent, RegisterComponent
│       │   │   ├── dashboard/    # DashboardComponent (charts)
│       │   │   ├── projects/     # ProjectListComponent
│       │   │   └── tasks/        # TaskListComponent
│       │   └── shared/
│       │       └── models/       # TypeScript interfaces
│       ├── Dockerfile
│       ├── nginx.conf
│       └── angular.json
└── docker-compose.yml
```

---

## Quick Start (Local Development)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org)
- [Angular CLI](https://angular.io/cli): `npm install -g @angular/cli`
- SQL Server (local or Docker)

---

### 1. Database — start SQL Server via Docker

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=TaskFlow@2024" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Or use your existing local SQL Server instance and update `appsettings.json`.

---

### 2. Backend — run the API

```bash
cd backend/TaskFlowPro.API

# Install EF Core tools (once)
dotnet tool install --global dotnet-ef

# Create & apply migration
dotnet ef migrations add InitialCreate
dotnet ef database update

# Run the API (auto-migrates + seeds on startup)
dotnet run
```

API runs at: `http://localhost:5000`
Swagger UI: `http://localhost:5000/swagger`

**Demo accounts (seeded automatically):**
| Email | Password | Role |
|---|---|---|
| alice@taskflow.com | Admin@123 | Admin |
| bob@taskflow.com | Manager@123 | Manager |
| carol@taskflow.com | Member@123 | Member |

---

### 3. Frontend — run Angular

```bash
cd frontend/taskflow-ui

npm install
ng serve
```

App runs at: `http://localhost:4200`

---

## Run Everything with Docker Compose

```bash
# From project root
docker-compose up --build
```

| Service | URL |
|---|---|
| Angular app | http://localhost:4200 |
| ASP.NET API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
| SQL Server | localhost:1433 |

---

## Deploy to Azure

### Backend — Azure App Service

```bash
cd backend/TaskFlowPro.API

# Login to Azure
az login

# Create resource group
az group create --name taskflow-rg --location eastus

# Create App Service plan
az appservice plan create --name taskflow-plan --resource-group taskflow-rg --sku B1 --is-linux

# Create web app
az webapp create --name taskflow-api --resource-group taskflow-rg \
  --plan taskflow-plan --runtime "DOTNETCORE:8.0"

# Set connection string + JWT config
az webapp config appsettings set --name taskflow-api --resource-group taskflow-rg --settings \
  "ConnectionStrings__DefaultConnection=<your_azure_sql_connection_string>" \
  "Jwt__Key=TaskFlowPro_SuperSecret_JWT_Key_2024_MinLength32Chars!" \
  "Jwt__Issuer=TaskFlowProAPI" \
  "Jwt__Audience=TaskFlowProClient"

# Publish
dotnet publish -c Release -o ./publish
cd publish && zip -r ../deploy.zip .
az webapp deployment source config-zip --name taskflow-api \
  --resource-group taskflow-rg --src ../deploy.zip
```

### Frontend — Azure Static Web Apps

```bash
cd frontend/taskflow-ui

# Update environment.prod.ts with your API URL first
# src/environments/environment.prod.ts → apiUrl: 'https://taskflow-api.azurewebsites.net/api'

ng build --configuration production

# Deploy to Azure Static Web Apps
az staticwebapp create --name taskflow-ui --resource-group taskflow-rg \
  --source . --location eastus2 --branch main \
  --app-location "/frontend/taskflow-ui" \
  --output-location "dist/taskflow-ui/browser"
```

---

## API Endpoints

### Auth
| Method | Endpoint | Access |
|---|---|---|
| POST | /api/auth/login | Public |
| POST | /api/auth/register | Public |

### Projects
| Method | Endpoint | Access |
|---|---|---|
| GET | /api/projects | All roles |
| GET | /api/projects/{id} | All roles |
| POST | /api/projects | Admin, Manager |
| PUT | /api/projects/{id} | Admin, Manager |
| DELETE | /api/projects/{id} | Admin only |

### Tasks
| Method | Endpoint | Access |
|---|---|---|
| GET | /api/tasks?page=1&pageSize=10&status=Todo&priority=High | All roles |
| GET | /api/tasks/{id} | All roles |
| POST | /api/tasks | All roles |
| PUT | /api/tasks/{id} | All roles |
| DELETE | /api/tasks/{id} | Admin, Manager |

### Dashboard
| Method | Endpoint | Access |
|---|---|---|
| GET | /api/dashboard/stats | All roles |

---

## Resume Talking Points

- Designed and built a full-stack project management system using **ASP.NET Core 8 Web API** and **Angular 17** with standalone components and signals
- Implemented **JWT authentication** with role-based access control (Admin / Manager / Member) using ASP.NET Core Identity middleware
- Built a **RESTful API** with pagination, multi-field filtering, and sorting across all endpoints
- Used **Entity Framework Core** with code-first migrations, fluent configuration, and seed data
- Developed interactive dashboards with **Chart.js** (doughnut, bar, stacked bar charts) using live API data
- Containerised the full stack with **Docker** and **Docker Compose**, deployed to **Azure App Service** and **Azure Static Web Apps**
- Applied clean architecture: separated Controllers, Services (interfaces + implementations), DTOs, and EF Core models
