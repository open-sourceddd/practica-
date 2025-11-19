# Guía Paso a Paso: Desarrollo de StreamVerse API

## 📋 Tabla de Contenidos
1. [Arquitectura General](#arquitectura-general)
2. [Estructura del Proyecto](#estructura-del-proyecto)
3. [Paso 1: Configuración Inicial](#paso-1-configuración-inicial)
4. [Paso 2: Bounded Context Shared](#paso-2-bounded-context-shared)
5. [Paso 3: Bounded Context CRM - Domain Layer](#paso-3-bounded-context-crm---domain-layer)
6. [Paso 4: Bounded Context CRM - Application Layer](#paso-4-bounded-context-crm---application-layer)
7. [Paso 5: Bounded Context CRM - Infrastructure Layer](#paso-5-bounded-context-crm---infrastructure-layer)
8. [Paso 6: Bounded Context CRM - Interfaces Layer](#paso-6-bounded-context-crm---interfaces-layer)
9. [Paso 7: Configuración Final](#paso-7-configuración-final)
10. [Flujo de Datos Completo](#flujo-de-datos-completo)

---

## 🏗️ Arquitectura General

### Principios Aplicados:
- **Domain-Driven Design (DDD)**: Separación en Bounded Contexts
- **Layered Architecture**: 4 capas (Domain, Application, Infrastructure, Interfaces)
- **CQRS Pattern**: Separación de Commands (escritura) y Queries (lectura)
- **Repository Pattern**: Abstracción del acceso a datos
- **Unit of Work Pattern**: Gestión de transacciones

### Bounded Contexts:
1. **Shared**: Elementos comunes (repositorios base, UnitOfWork, DbContext)
2. **CRM**: Gestión de usuarios/suscriptores

---

## 📁 Estructura del Proyecto

```
Backend-Practicando/
├── Shared/                          # Bounded Context Compartido
│   ├── Domain/
│   │   └── Repositories/
│   │       ├── IBaseRepository.cs
│   │       └── IUnitOfWork.cs
│   └── Infrastructure/
│       ├── Persistence/
│       │   └── EFC/
│       │       ├── Configuration/
│       │       │   ├── AppDbContext.cs
│       │       │   └── Extensions/
│       │       └── Repositories/
│       │           ├── BaseRepository.cs
│       │           └── UnitOfWork.cs
│       └── Interfaces/
│           └── ASP/
│               └── Configuration/
│                   ├── KebabCaseRouteNamingConvention.cs
│                   └── Extensions/
│
├── CRM/                              # Bounded Context CRM
│   ├── Domain/                       # Capa de Dominio
│   │   ├── Model/
│   │   │   ├── Aggregates/
│   │   │   │   ├── User.cs
│   │   │   │   └── UserAudit.cs
│   │   │   ├── Commands/
│   │   │   │   └── CreateUserCommand.cs
│   │   │   ├── Queries/
│   │   │   │   ├── GetUserByIdQuery.cs
│   │   │   │   └── GetUserByUserIdQuery.cs
│   │   │   └── ValueObjects/
│   │   │       ├── EUserStatus.cs
│   │   │       └── SubscriptionChannelType.cs
│   │   ├── Repositories/
│   │   │   └── IUserRepository.cs
│   │   └── Services/
│   │       ├── IUserCommandService.cs
│   │       └── IUserQueryService.cs
│   │
│   ├── Application/                  # Capa de Aplicación
│   │   └── Internal/
│   │       ├── CommandServices/
│   │       │   └── UserCommandService.cs
│   │       └── QueryServices/
│   │           └── UserQueryService.cs
│   │
│   ├── Infrastructure/               # Capa de Infraestructura
│   │   └── Persistence/
│   │       └── EFC/
│   │           └── Repositories/
│   │               └── UserRepository.cs
│   │
│   └── Interfaces/                  # Capa de Interfaces
│       └── REST/
│           ├── UsersController.cs
│           ├── Resources/
│           │   ├── CreateUserResource.cs
│           │   └── UserResource.cs
│           └── Transform/
│               ├── CreateUserCommandFromResourceAssembler.cs
│               └── UserResourceFromEntityAssembler.cs
│
├── Program.cs
└── appsettings.json
```

---

## 🔧 Paso 1: Configuración Inicial

### 1.1 Actualizar el archivo .csproj

**Objetivo**: Agregar todas las dependencias necesarias.

**Archivo**: `Backend-Practicando.csproj`

```xml
<ItemGroup>
    <!-- Audit Trails -->
    <PackageReference Include="EntityFrameworkCore.CreatedUpdatedDate" Version="8.0.0"/>
    
    <!-- Entity Framework Core -->
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.10"/>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Relational" Version="9.0.10"/>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Relational.Design" Version="1.1.6"/>
    
    <!-- MySQL -->
    <PackageReference Include="MySql.EntityFrameworkCore" Version="9.0.6"/>
    
    <!-- Naming conventions -->
    <PackageReference Include="Humanizer" Version="2.14.1"/>
    
    <!-- Swagger/OpenAPI -->
    <PackageReference Include="Swashbuckle.AspNetCore" Version="9.0.6"/>
    <PackageReference Include="Swashbuckle.AspNetCore.Annotations" Version="9.0.6"/>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.2"/>
</ItemGroup>
```

**¿Por qué?**
- EntityFrameworkCore: ORM para acceso a datos
- MySql.EntityFrameworkCore: Proveedor MySQL para EF Core
- EntityFrameworkCore.CreatedUpdatedDate: Audit trail automático
- Humanizer: Conversión de nombres (plural, snake_case)
- Swashbuckle: Documentación OpenAPI/Swagger

---

## 🏛️ Paso 2: Bounded Context Shared

### 2.1 Crear Interfaces Base del Dominio

**Archivo**: `Shared/Domain/Repositories/IBaseRepository.cs`

**Propósito**: Define operaciones CRUD básicas que todas las entidades necesitan.

```csharp
public interface IBaseRepository<TEntity>
{
    Task AddAsync(TEntity entity);
    Task<TEntity?> FindByIdAsync(int id);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<IEnumerable<TEntity>> ListAsync();
}
```

**Archivo**: `Shared/Domain/Repositories/IUnitOfWork.cs`

**Propósito**: Patrón Unit of Work para gestionar transacciones.

```csharp
public interface IUnitOfWork
{
    Task CompleteAsync();  // Guarda todos los cambios pendientes
}
```

### 2.2 Crear Extensiones para Naming Conventions

**Archivo**: `Shared/Infrastructure/Persistence/EFC/Configuration/Extensions/StringExtensions.cs`

**Propósito**: Convertir nombres a snake_case para la base de datos.

```csharp
public static string ToSnakeCase(this string text)
{
    // Convierte "FirstName" -> "first_name"
}
```

**Archivo**: `Shared/Infrastructure/Persistence/EFC/Configuration/Extensions/ModelBuilderExtensions.cs`

**Propósito**: Aplicar snake_case a todas las tablas, columnas, índices, etc.

### 2.3 Crear DbContext

**Archivo**: `Shared/Infrastructure/Persistence/EFC/Configuration/AppDbContext.cs`

**Propósito**: Configuración central de Entity Framework Core.

**Características**:
- Configura interceptores para audit trail (CreatedAt, UpdatedAt)
- Aplica naming conventions (snake_case)
- Configura entidades del dominio

### 2.4 Implementar Repositorios Base

**Archivo**: `Shared/Infrastructure/Persistence/EFC/Repositories/BaseRepository.cs`

**Propósito**: Implementación genérica de operaciones CRUD usando EF Core.

**Archivo**: `Shared/Infrastructure/Persistence/EFC/Repositories/UnitOfWork.cs`

**Propósito**: Implementación que guarda cambios con `SaveChangesAsync()`.

### 2.5 Convención de Rutas Kebab-Case

**Archivo**: `Shared/Infrastructure/Interfaces/ASP/Configuration/KebabCaseRouteNamingConvention.cs`

**Propósito**: Convierte rutas de controllers a kebab-case.
- `UsersController` → `/api/v1/users` (no `/api/v1/Users`)

---

## 🎯 Paso 3: Bounded Context CRM - Domain Layer

### 3.1 Crear Value Objects (Enums)

**Archivo**: `CRM/Domain/Model/ValueObjects/EUserStatus.cs`  ✅

**Propósito**: Define los 6 estados posibles de un usuario.

```csharp
public enum EUserStatus
{
    Active = 1,      // Estado por defecto
    Subscribed = 2,
    OnHold = 3,
    Canceled = 4,
    Inactive = 5,
    Suspended = 6
}
```

**Archivo**: `CRM/Domain/Model/ValueObjects/SubscriptionChannelType.cs`✅

**Propósito**: Define los tipos de canal de suscripción.

### 3.2 Crear Commands (CQRS)

**Archivo**: `CRM/Domain/Model/Commands/CreateUserCommand.cs`✅

**Propósito**: Representa la intención de crear un usuario.

**Patrón CQRS**: Los Commands representan operaciones de escritura.

```csharp
public record CreateUserCommand(
    string FirstName,
    string LastName,
    EUserStatus? Status,
    SubscriptionChannelType? SubscriptionChannelType,
    DateTime? JoinedAt,
    DateTime? SubscriptionApprovedAt,
    DateTime? CancellationReportedAt);
```

### 3.3 Crear Queries (CQRS)

**Archivo**: `CRM/Domain/Model/Queries/GetUserByIdQuery.cs`✅

**Propósito**: Representa la intención de consultar un usuario.

**Patrón CQRS**: Las Queries representan operaciones de lectura.

### 3.4 Crear Aggregate Root

**Archivo**: `CRM/Domain/Model/Aggregates/User.cs`✅

**Propósito**: Entidad principal del dominio con lógica de negocio.

**Características**:
- **Validaciones de negocio**:
  - `ValidateFirstName()`: 4-40 caracteres, no nulo/vacío
  - `ValidateLastName()`: 4-40 caracteres, no nulo/vacío
  - `ValidateBusinessRules()`: Reglas condicionales según status

**Reglas de Negocio Implementadas**:
```csharp
// Regla 1: Generar userId automáticamente
UserId = Guid.NewGuid();

// Regla 2: Status por defecto = Active
Status = command.Status ?? EUserStatus.Active;

// Regla 3: Status Subscribed/OnHold/Canceled/Inactive/Suspended 
//          requiere SubscriptionChannelType y JoinedAt
if (statusesRequiringChannelAndJoinedAt.Contains(Status))
{
    if (SubscriptionChannelType == null)
        throw new InvalidOperationException(...);
    if (JoinedAt == null)
        throw new InvalidOperationException(...);
}

// Regla 4: Status Subscribed/Canceled/Inactive/Suspended 
//          requiere SubscriptionApprovedAt
if (statusesRequiringApproval.Contains(Status))
{
    if (SubscriptionApprovedAt == null)
        throw new InvalidOperationException(...);
}

// Regla 5: Status Suspended requiere CancellationReportedAt
if (Status == EUserStatus.Suspended)
{
    if (CancellationReportedAt == null)
        throw new InvalidOperationException(...);
}
```

**Archivo**: `CRM/Domain/Model/Aggregates/UserAudit.cs`✅

**Propósito**: Clase parcial que agrega propiedades de auditoría.
- `CreatedDate` → mapea a columna `created_at`
- `UpdatedDate` → mapea a columna `updated_at`

### 3.5 Crear Interfaces de Repositorio

**Archivo**: `CRM/Domain/Repositories/IUserRepository.cs`✅

**Propósito**: Define operaciones específicas para User.

```csharp
public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> FindByUserIdAsync(Guid userId);
    Task<User?> FindByFirstNameAndLastNameAsync(string firstName, string lastName);
}
```

**¿Por qué extender IBaseRepository?**
- Hereda operaciones CRUD básicas
- Agrega métodos específicos del dominio

### 3.6 Crear Interfaces de Servicios

**Archivo**: `CRM/Domain/Services/IUserCommandService.cs`✅

**Propósito**: Define operaciones de comando (escritura).

```csharp
public interface IUserCommandService
{
    Task<User?> Handle(CreateUserCommand command);
}
```

**Archivo**: `CRM/Domain/Services/IUserQueryService.cs`✅

**Propósito**: Define operaciones de consulta (lectura).

---

## ⚙️ Paso 4: Bounded Context CRM - Application Layer

### 4.1 Implementar Command Service

**Archivo**: `CRM/Application/Internal/CommandServices/UserCommandService.cs`✅

**Propósito**: Orquesta la creación de usuarios.

**Flujo**:
1. Valida que no exista un usuario con el mismo firstName + lastName
2. Crea el usuario (el constructor valida reglas de negocio)
3. Guarda en el repositorio
4. Ejecuta UnitOfWork para persistir cambios

```csharp
public async Task<User?> Handle(CreateUserCommand command)
{
    // Validación de unicidad
    var existingUser = await userRepository
        .FindByFirstNameAndLastNameAsync(command.FirstName, command.LastName);
    if (existingUser is not null)
        throw new Exception("A user with the same first name and last name already exists.");
    
    // Crear usuario (validaciones en constructor)
    var user = new User(command);
    
    // Persistir
    await userRepository.AddAsync(user);
    await unitOfWork.CompleteAsync();
    
    return user;
}
```

### 4.2 Implementar Query Service

**Archivo**: `CRM/Application/Internal/QueryServices/UserQueryService.cs`✅

**Propósito**: Orquesta las consultas de usuarios.

---

## 💾 Paso 5: Bounded Context CRM - Infrastructure Layer

### 5.1 Implementar Repository

**Archivo**: `CRM/Infrastructure/Persistence/EFC/Repositories/UserRepository.cs`

**Propósito**: Implementación concreta usando EF Core.

```csharp
public class UserRepository : BaseRepository<User>, IUserRepository
{
    public async Task<User?> FindByUserIdAsync(Guid userId)
    {
        return await Context.Set<User>()
            .FirstOrDefaultAsync(u => u.UserId == userId);
    }
    
    public async Task<User?> FindByFirstNameAndLastNameAsync(string firstName, string lastName)
    {
        return await Context.Set<User>()
            .FirstOrDefaultAsync(u => u.FirstName == firstName && u.LastName == lastName);
    }
}
```

**¿Por qué extender BaseRepository?**
- Hereda operaciones CRUD básicas
- Solo implementa métodos específicos

---

## 🌐 Paso 6: Bounded Context CRM - Interfaces Layer

### 6.1 Crear Resources (DTOs)

**Archivo**: `CRM/Interfaces/REST/Resources/CreateUserResource.cs`✅

**Propósito**: DTO para recibir datos del cliente HTTP.

**Archivo**: `CRM/Interfaces/REST/Resources/UserResource.cs`✅

**Propósito**: DTO para enviar datos al cliente HTTP.

**Nota**: No incluye `Id` (solo `UserId`), según requisitos.

### 6.2 Crear Assemblers (Transformadores)

**Archivo**: `CRM/Interfaces/REST/Transform/CreateUserCommandFromResourceAssembler.cs`✅

**Propósito**: Convierte `CreateUserResource` → `CreateUserCommand`.

**Archivo**: `CRM/Interfaces/REST/Transform/UserResourceFromEntityAssembler.cs`

**Propósito**: Convierte `User` → `UserResource`.

**¿Por qué Assemblers?**
- Separación de responsabilidades
- Facilita cambios en DTOs sin afectar dominio

### 6.3 Crear Controller

**Archivo**: `CRM/Interfaces/REST/UsersController.cs`✅

**Propósito**: Endpoint REST para crear usuarios.

**Flujo del Endpoint POST `/api/v1/users`**:

```csharp
[HttpPost]
public async Task<IActionResult> CreateUser([FromBody] CreateUserResource resource)
{
    try
    {
        // 1. Transformar Resource → Command
        var command = CreateUserCommandFromResourceAssembler.ToCommandFromResource(resource);
        
        // 2. Ejecutar Command Service
        var result = await userCommandService.Handle(command);
        
        // 3. Transformar Entity → Resource
        var userResource = UserResourceFromEntityAssembler.ToResourceFromEntity(result);
        
        // 4. Retornar 201 Created
        return StatusCode(201, userResource);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });  // 400
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });  // 400
    }
    catch (Exception ex)
    {
        if (ex.Message.Contains("already exists"))
            return Conflict(new { message = ex.Message });  // 409
        
        return StatusCode(500, new { message = "..." });  // 500
    }
}
```

**Códigos HTTP**:
- **201 Created**: Usuario creado exitosamente
- **400 Bad Request**: Validación fallida o regla de negocio violada
- **409 Conflict**: Usuario duplicado (mismo firstName + lastName)
- **500 Internal Server Error**: Error inesperado

---

## 🔌 Paso 7: Configuración Final

### 7.1 Configurar Program.cs

**Archivo**: `Program.cs`

**Configuraciones**:

1. **Controllers con Kebab-Case**:
```csharp
builder.Services.AddControllers(options =>
    options.Conventions.Add(new KebabCaseRouteNamingConvention()));
```

2. **Swagger/OpenAPI**:
```csharp
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options => options.EnableAnnotations());
```

3. **Entity Framework Core con MySQL**:
```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseMySQL(connectionString)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors();
});
```

4. **Dependency Injection**:
```csharp
// Shared
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// CRM
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
```

5. **Crear Base de Datos**:
```csharp
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();  // Crea DB y tablas si no existen
}
```

### 7.2 Configurar appsettings.json

**Archivo**: `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;user=root;password=;database=campaign"
  }
}
```

---

## 🔄 Flujo de Datos Completo

### Escenario: Cliente crea un usuario

```
1. Cliente HTTP
   ↓ POST /api/v1/users
   ↓ Body: { "firstName": "John", "lastName": "Doe", ... }

2. UsersController.CreateUser()
   ↓ Recibe CreateUserResource
   ↓
   ↓ Assembler: Resource → Command
   ↓
   ↓ UserCommandService.Handle(CreateUserCommand)
   ↓
   ↓ IUserRepository.FindByFirstNameAndLastNameAsync()
   ↓ (valida unicidad)
   ↓
   ↓ new User(CreateUserCommand)
   ↓ (valida reglas de negocio en constructor)
   ↓
   ↓ IUserRepository.AddAsync(user)
   ↓
   ↓ IUnitOfWork.CompleteAsync()
   ↓ (SaveChangesAsync() en EF Core)
   ↓
   ↓ MySQL Database
   ↓ (INSERT INTO users ...)

3. UsersController
   ↓ Assembler: User → UserResource
   ↓
   ↓ Return 201 Created + UserResource
   ↓
   ↓ Cliente HTTP recibe respuesta
```

### Capas y Responsabilidades

```
┌─────────────────────────────────────┐
│   INTERFACES LAYER                  │
│   - UsersController                  │  ← Recibe HTTP requests
│   - Resources (DTOs)                 │  ← Formato de datos HTTP
│   - Assemblers                       │  ← Transformación DTO ↔ Domain
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   APPLICATION LAYER                 │
│   - UserCommandService              │  ← Orquesta lógica de negocio
│   - UserQueryService                │  ← Orquesta consultas
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   DOMAIN LAYER                      │
│   - User (Aggregate)                │  ← Lógica de negocio
│   - Commands/Queries                 │  ← Intenciones
│   - Repository Interfaces            │  ← Contratos
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   INFRASTRUCTURE LAYER              │
│   - UserRepository                   │  ← Implementación EF Core
│   - AppDbContext                     │  ← Configuración DB
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   DATABASE (MySQL)                   │
│   - users table                      │
└─────────────────────────────────────┘
```

---

## 📝 Resumen de Conceptos Clave

### 1. **Bounded Context**
- **Shared**: Elementos reutilizables (repositorios base, UnitOfWork)
- **CRM**: Lógica específica de gestión de usuarios

### 2. **Layered Architecture**
- **Domain**: Reglas de negocio puras (sin dependencias externas)
- **Application**: Orquesta casos de uso
- **Infrastructure**: Implementaciones técnicas (EF Core, MySQL)
- **Interfaces**: Controllers, DTOs, HTTP

### 3. **CQRS Pattern**
- **Commands**: Operaciones de escritura (CreateUserCommand)
- **Queries**: Operaciones de lectura (GetUserByIdQuery)
- **Separación**: Diferentes servicios para cada tipo

### 4. **Repository Pattern**
- **Abstracción**: Interfaces en Domain
- **Implementación**: Clases en Infrastructure
- **Beneficio**: Fácil cambio de tecnología (MySQL → PostgreSQL)

### 5. **Unit of Work Pattern**
- **Propósito**: Gestionar transacciones
- **Uso**: `CompleteAsync()` guarda todos los cambios pendientes

### 6. **Aggregate Root**
- **User** es el aggregate root
- Contiene lógica de negocio
- Valida reglas antes de persistir

---

## ✅ Checklist de Implementación

- [x] Configurar dependencias NuGet
- [x] Crear Bounded Context Shared
- [x] Crear Bounded Context CRM - Domain
- [x] Crear Bounded Context CRM - Application
- [x] Crear Bounded Context CRM - Infrastructure
- [x] Crear Bounded Context CRM - Interfaces
- [x] Configurar Program.cs
- [x] Configurar appsettings.json
- [x] Implementar validaciones de negocio
- [x] Implementar endpoint POST /api/v1/users
- [x] Configurar Swagger/OpenAPI
- [x] Configurar MySQL con snake_case

---

## 🚀 Próximos Pasos

1. **Probar el endpoint** con Swagger UI
2. **Verificar base de datos** que se creó correctamente
3. **Probar validaciones** enviando datos inválidos
4. **Revisar logs** para debugging

---

**¡Listo!** Ahora tienes una comprensión completa de cómo se desarrolló esta práctica. 🎉


