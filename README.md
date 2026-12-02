# Artemis Banking Pro

Plataforma bancaria digital desarrollada como proyecto académico
utilizando ASP.NET Core, Onion Architecture y SQL Server.

## Tecnologías

- .NET 9
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT Authentication
- CQRS y MediatR
- FluentValidation
- AutoMapper
- Serilog
- Swagger
- Docker y smtp4dev
- xUnit

## Arquitectura

| Proyecto | Responsabilidad |
|---|---|
| ABP.Domain | Entidades y enumeraciones |
| ABP.Application | DTOs, interfaces, CQRS y validadores |
| ABP.Infrastructure | Identity, JWT, correo y seguridad |
| ABP.Persistence | Base de datos, repositorios y servicios |
| ABP.WebApp | Aplicación web MVC |
| ABP.WebAPI | API REST |
| ABP.UnitTests | Pruebas unitarias |
| ABP.IntegrationTests | Pruebas de integración |

## Requisitos

- SDK de .NET 9
- SQL Server o SQL Server Express
- Git
- Docker Desktop
- Visual Studio o Visual Studio Code
- Entity Framework Core CLI 9

## Configuración inicial

1. Clonar el repositorio.
2. Ejecutar dotnet restore.
3. Configurar SQL Server y las cadenas de conexión locales.
4. Configurar User Secrets para WebApp y WebAPI.
5. Ejecutar las migraciones de Entity Framework.
6. Iniciar Docker Desktop y smtp4dev.
7. Ejecutar la WebApp y la WebAPI.

Consultar el script Setup.ps1 para la configuración inicial.

## Ejecutar WebApp

    dotnet run --project ABP.WebApp

URL local: http://localhost:5207

## Ejecutar WebAPI

    dotnet run --project ABP.WebAPI

Swagger: http://localhost:5177/swagger

## Servidor de correo

    docker start abp-mail

Bandeja de correo: http://localhost:5050

## Roles del sistema

- Administrador
- Cajero
- Cliente
- Comercio

Los usuarios predeterminados son admin, cajero, cliente y comercio.
Las credenciales son exclusivamente para desarrollo local.

## Funcionalidades implementadas - Parte 1

- Arquitectura Onion.
- Entidades y configuración de base de datos.
- Repositorios genéricos y Unit of Work.
- Autenticación y autorización por roles.
- Activación de cuentas.
- Recuperación de contraseñas.
- Gestión de usuarios WebApp.
- Gestión de usuarios WebAPI.
- Autenticación JWT.
- Swagger.
- CQRS y MediatR.
- FluentValidation.
- AutoMapper.
- Serilog.
- Rate Limiting.
- Global Exception Handler.
- Layout compartido.
- Seeding de usuarios y comercio.

## Pruebas automatizadas

    dotnet test ABP.UnitTests

Para las pruebas de integración, iniciar primero la WebAPI
con una base de datos local y los usuarios predeterminados.

    dotnet test ABP.IntegrationTests

Resultados de la Parte 1:

- 37 pruebas unitarias exitosas.
- 15 pruebas de integración exitosas.
- 52 pruebas exitosas en total.

## Organización de ramas

- main: base estable del proyecto.
- feature/parte-2: integrante 2.
- feature/parte-3: integrante 3.
- feature/parte-4: integrante 4.

Todos los cambios deben integrarse mediante Pull Requests.

## Reglas de colaboración

- No trabajar directamente sobre main.
- No subir contraseñas, claves JWT ni archivos de secretos.
- No eliminar funcionalidades existentes.
- Coordinar los cambios en entidades compartidas.
- Coordinar la creación de migraciones.
- Compilar y ejecutar las pruebas antes de cada Pull Request.

## Estado

Parte 1 implementada y probada en desarrollo local.
Las partes restantes serán desarrolladas por los demás integrantes.

Pendiente de integración final, pruebas de concurrencia
y revisión de seguridad para producción.

Proyecto académico. No destinado a operaciones bancarias reales.
