# DentalRecall SaaS

Sistema de gestión de citas y recordatorios automáticos para clínicas dentales (Micro-SaaS B2B).

## 🛠️ Tecnologías
- **Backend:** ASP.NET Core 10, C#, Entity Framework Core 10
- **Base de Datos:** SQL Server (Docker)
- **Frontend:** Angular (Próximamente)
- **Seguridad:** JWT Authentication, BCrypt
- **Arquitectura:** Clean Architecture, Multi-Tenant (Global Query Filters), BackgroundServices.

## 🚀 Características
- **Multi-Tenant:** Aislamiento total de datos por clínica.
- **Seguridad:** Autenticación JWT con claims de Tenant.
- **Automatización:** Worker en segundo plano para envío de recordatorios.
- **Despliegue:** Dockerizado.

## ⚙️ Cómo ejecutar
1. Clona el repositorio.
2. Levanta SQL Server con `docker compose up -d`.
3. Ejecuta las migraciones con `dotnet ef database update`.
4. Corre el proyecto `DentalRecall.WebAPI`.
