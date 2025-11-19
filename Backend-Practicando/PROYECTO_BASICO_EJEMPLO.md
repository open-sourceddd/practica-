# 📚 Proyecto Básico de Ejemplo - Entendiendo la Estructura

Este documento explica cómo crear un proyecto básico paso a paso para entender cada parte de la arquitectura.

## 🎯 Objetivo del Ejemplo

Crear un sistema simple de gestión de **Productos** que demuestre:
- Bounded Contexts (Shared + Catalog)
- Layered Architecture (4 capas)
- CQRS Pattern
- Repository Pattern
- Unit of Work Pattern

---

## 📋 Estructura del Proyecto Básico

```
ProyectoBasico/
├── Shared/                          # Bounded Context Compartido
│   ├── Domain/
│   │   └── Repositories/
│   │       ├── IBaseRepository.cs
│   │       └── IUnitOfWork.cs
│   └── Infrastructure/
│       └── Persistence/
│           └── EFC/
│               ├── Configuration/
│               │   └── AppDbContext.cs
│               └── Repositories/
│                   ├── BaseRepository.cs
│                   └── UnitOfWork.cs
│
└── Catalog/                          # Bounded Context Catalog (Productos)
    ├── Domain/                       # Capa de Dominio
    │   ├── Model/
    │   │   ├── Aggregates/
    │   │   │   └── Product.cs        # Entidad simple
    │   │   ├── Commands/
    │   │   │   └── CreateProductCommand.cs
    │   │   └── Queries/
    │   │       └── GetProductByIdQuery.cs
    │   ├── Repositories/
    │   │   └── IProductRepository.cs
    │   └── Services/
    │       ├── IProductCommandService.cs
    │       └── IProductQueryService.cs
    │
    ├── Application/                  # Capa de Aplicación
    │   └── Internal/
    │       ├── CommandServices/
    │       │   └── ProductCommandService.cs
    │       └── QueryServices/
    │           └── ProductQueryService.cs
    │
    ├── Infrastructure/               # Capa de Infraestructura
    │   └── Persistence/
    │       └── EFC/
    │           └── Repositories/
    │               └── ProductRepository.cs
    │
    └── Interfaces/                  # Capa de Interfaces
        └── REST/
            ├── ProductsController.cs
            ├── Resources/
            │   ├── CreateProductResource.cs
            │   └── ProductResource.cs
            └── Transform/
                ├── CreateProductCommandFromResourceAssembler.cs
                └── ProductResourceFromEntityAssembler.cs
```

---

## 🔨 Implementación Paso a Paso

### PASO 1: Shared - Interfaces Base

#### 1.1 IBaseRepository.cs
```csharp
namespace ProyectoBasico.Shared.Domain.Repositories;

// Interfaz genérica para operaciones CRUD básicas
public interface IBaseRepository<TEntity>
{
    Task AddAsync(TEntity entity);              // Agregar
    Task<TEntity?> FindByIdAsync(int id);       // Buscar por ID
    void Update(TEntity entity);                // Actualizar
    void Remove(TEntity entity);                // Eliminar
    Task<IEnumerable<TEntity>> ListAsync();      // Listar todos
}
```

**¿Qué hace?**
- Define operaciones comunes que TODAS las entidades necesitan
- Es genérica (`<TEntity>`) para trabajar con cualquier tipo de entidad

#### 1.2 IUnitOfWork.cs
```csharp
namespace ProyectoBasico.Shared.Domain.Repositories;

// Patrón Unit of Work - gestiona transacciones
public interface IUnitOfWork
{
    Task CompleteAsync();  // Guarda todos los cambios pendientes
}
```

**¿Qué hace?**
- Permite agrupar múltiples operaciones en una sola transacción
- `CompleteAsync()` ejecuta `SaveChanges()` en EF Core

---

### PASO 2: Shared - Implementaciones Base

#### 2.1 BaseRepository.cs
```csharp
using Microsoft.EntityFrameworkCore;
using ProyectoBasico.Shared.Domain.Repositories;
using ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Repositories;

// Implementación genérica usando EF Core
public class BaseRepository<TEntity> : IBaseRepository<TEntity> 
    where TEntity : class
{
    protected readonly AppDbContext Context;
    
    public BaseRepository(AppDbContext context)
    {
        Context = context;
    }
    
    public async Task AddAsync(TEntity entity)
    {
        await Context.Set<TEntity>().AddAsync(entity);
    }
    
    public async Task<TEntity?> FindByIdAsync(int id)
    {
        return await Context.Set<TEntity>().FindAsync(id);
    }
    
    public void Update(TEntity entity)
    {
        Context.Set<TEntity>().Update(entity);
    }
    
    public void Remove(TEntity entity)
    {
        Context.Set<TEntity>().Remove(entity);
    }
    
    public async Task<IEnumerable<TEntity>> ListAsync()
    {
        return await Context.Set<TEntity>().ToListAsync();
    }
}
```

**¿Qué hace?**
- Implementa todas las operaciones CRUD usando EF Core
- `Context.Set<TEntity>()` obtiene el DbSet para la entidad
- Es genérica, funciona para cualquier entidad

#### 2.2 UnitOfWork.cs
```csharp
using ProyectoBasico.Shared.Domain.Repositories;
using ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();  // Guarda todos los cambios
    }
}
```

**¿Qué hace?**
- Ejecuta `SaveChangesAsync()` que persiste todos los cambios pendientes
- Útil cuando haces múltiples operaciones y quieres que se guarden todas juntas

#### 2.3 AppDbContext.cs
```csharp
using Microsoft.EntityFrameworkCore;
using ProyectoBasico.Catalog.Domain.Model.Aggregates;

namespace ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Configuration;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Configurar entidad Product
        builder.Entity<Product>().HasKey(p => p.Id);
        builder.Entity<Product>().Property(p => p.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Product>().Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Entity<Product>().Property(p => p.Price)
            .IsRequired()
            .HasPrecision(18, 2);
    }
}
```

**¿Qué hace?**
- Configura cómo se mapean las entidades a tablas de base de datos
- Define claves primarias, restricciones, tipos de datos, etc.

---

### PASO 3: Catalog Domain - Entidad Simple

#### 3.1 Product.cs (Aggregate Root)
```csharp
using ProyectoBasico.Catalog.Domain.Model.Commands;

namespace ProyectoBasico.Catalog.Domain.Model.Aggregates;

// Entidad del dominio - Aggregate Root
public class Product
{
    public int Id { get; }                    // ID autogenerado
    public string Name { get; private set; }  // Nombre del producto
    public decimal Price { get; private set; } // Precio
    
    // Constructor privado para EF Core
    private Product()
    {
        Name = string.Empty;
    }
    
    // Constructor desde Command
    public Product(CreateProductCommand command)
    {
        // Validaciones simples
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Product name cannot be empty");
        
        if (command.Price <= 0)
            throw new ArgumentException("Price must be greater than zero");
        
        Name = command.Name;
        Price = command.Price;
    }
    
    // Método para actualizar precio (ejemplo de lógica de negocio)
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new ArgumentException("Price must be greater than zero");
        
        Price = newPrice;
    }
}
```

**¿Qué hace?**
- Representa un Producto en el dominio
- Contiene lógica de negocio (validaciones)
- Es el "Aggregate Root" - punto de entrada para operaciones

**Conceptos clave:**
- `Id { get; }` - Solo lectura, lo genera la BD
- `Name { get; private set; }` - Solo se puede cambiar desde dentro de la clase
- Validaciones en el constructor

---

### PASO 4: Catalog Domain - Commands y Queries (CQRS)

#### 4.1 CreateProductCommand.cs
```csharp
namespace ProyectoBasico.Catalog.Domain.Model.Commands;

// Command = Intención de ESCRIBIR datos
public record CreateProductCommand(
    string Name,
    decimal Price
);
```

**¿Qué hace?**
- Representa la INTENCIÓN de crear un producto
- Es un `record` (inmutable, solo datos)
- Parte del patrón CQRS para operaciones de escritura

#### 4.2 GetProductByIdQuery.cs
```csharp
namespace ProyectoBasico.Catalog.Domain.Model.Queries;

// Query = Intención de LEER datos
public record GetProductByIdQuery(int Id);
```

**¿Qué hace?**
- Representa la INTENCIÓN de consultar un producto
- Parte del patrón CQRS para operaciones de lectura

**Diferencia Command vs Query:**
- **Command**: Modifica datos (Create, Update, Delete)
- **Query**: Solo lee datos (Get, List, Search)

---

### PASO 5: Catalog Domain - Interfaces

#### 5.1 IProductRepository.cs
```csharp
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Shared.Domain.Repositories;

namespace ProyectoBasico.Catalog.Domain.Repositories;

// Interfaz específica para Product
public interface IProductRepository : IBaseRepository<Product>
{
    // Hereda: AddAsync, FindByIdAsync, Update, Remove, ListAsync
    // Agrega métodos específicos si los necesitas
    Task<Product?> FindByNameAsync(string name);
}
```

**¿Qué hace?**
- Extiende `IBaseRepository<Product>` para heredar operaciones CRUD
- Agrega métodos específicos del dominio (FindByNameAsync)

**¿Por qué una interfaz?**
- El Domain NO debe depender de Infrastructure
- La interfaz define el CONTRATO, la implementación está en Infrastructure

#### 5.2 IProductCommandService.cs
```csharp
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Catalog.Domain.Model.Commands;

namespace ProyectoBasico.Catalog.Domain.Services;

// Servicio para operaciones de COMANDO (escritura)
public interface IProductCommandService
{
    Task<Product?> Handle(CreateProductCommand command);
}
```

#### 5.3 IProductQueryService.cs
```csharp
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Catalog.Domain.Model.Queries;

namespace ProyectoBasico.Catalog.Domain.Services;

// Servicio para operaciones de QUERY (lectura)
public interface IProductQueryService
{
    Task<Product?> Handle(GetProductByIdQuery query);
}
```

**¿Qué hace?**
- Separa responsabilidades: Commands (escribir) vs Queries (leer)
- Parte del patrón CQRS

---

### PASO 6: Catalog Application - Implementación de Servicios

#### 6.1 ProductCommandService.cs
```csharp
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Catalog.Domain.Model.Commands;
using ProyectoBasico.Catalog.Domain.Repositories;
using ProyectoBasico.Catalog.Domain.Services;
using ProyectoBasico.Shared.Domain.Repositories;

namespace ProyectoBasico.Catalog.Application.Internal.CommandServices;

// Implementa la lógica de casos de uso para COMMANDS
public class ProductCommandService : IProductCommandService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    // Dependency Injection
    public ProductCommandService(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<Product?> Handle(CreateProductCommand command)
    {
        // 1. Validar que no exista un producto con el mismo nombre
        var existing = await _productRepository.FindByNameAsync(command.Name);
        if (existing != null)
            throw new Exception("Product with this name already exists");
        
        // 2. Crear el producto (validaciones en el constructor)
        var product = new Product(command);
        
        // 3. Agregar al repositorio
        await _productRepository.AddAsync(product);
        
        // 4. Guardar cambios (Unit of Work)
        await _unitOfWork.CompleteAsync();
        
        // 5. Retornar el producto creado
        return product;
    }
}
```

**Flujo paso a paso:**
1. **Validar**: Verificar reglas de negocio (unicidad)
2. **Crear**: Instanciar la entidad (validaciones en constructor)
3. **Agregar**: Añadir al repositorio (aún no se guarda en BD)
4. **Persistir**: `CompleteAsync()` ejecuta `SaveChanges()` → INSERT en BD
5. **Retornar**: Devolver la entidad creada

#### 6.2 ProductQueryService.cs
```csharp
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Catalog.Domain.Model.Queries;
using ProyectoBasico.Catalog.Domain.Repositories;
using ProyectoBasico.Catalog.Domain.Services;

namespace ProyectoBasico.Catalog.Application.Internal.QueryServices;

// Implementa la lógica de casos de uso para QUERIES
public class ProductQueryService : IProductQueryService
{
    private readonly IProductRepository _productRepository;
    
    public ProductQueryService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    
    public async Task<Product?> Handle(GetProductByIdQuery query)
    {
        // Simplemente busca y retorna
        return await _productRepository.FindByIdAsync(query.Id);
    }
}
```

**¿Qué hace?**
- Más simple que CommandService
- Solo lee datos, no necesita UnitOfWork
- Retorna la entidad encontrada o null

---

### PASO 7: Catalog Infrastructure - Implementación del Repositorio

#### 7.1 ProductRepository.cs
```csharp
using Microsoft.EntityFrameworkCore;
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Catalog.Domain.Repositories;
using ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Configuration;
using ProyectoBasico.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace ProyectoBasico.Catalog.Infrastructure.Persistence.EFC.Repositories;

// Implementación concreta usando EF Core
public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }
    
    // Implementa el método específico de la interfaz
    public async Task<Product?> FindByNameAsync(string name)
    {
        return await Context.Set<Product>()
            .FirstOrDefaultAsync(p => p.Name == name);
    }
    
    // Hereda de BaseRepository:
    // - AddAsync
    // - FindByIdAsync
    // - Update
    // - Remove
    // - ListAsync
}
```

**¿Qué hace?**
- Extiende `BaseRepository<Product>` → hereda operaciones CRUD
- Implementa métodos específicos usando LINQ y EF Core
- `Context.Set<Product>()` obtiene el DbSet para hacer consultas

**¿Por qué aquí y no en Domain?**
- Domain solo tiene interfaces (abstracciones)
- Infrastructure tiene implementaciones concretas (EF Core, MySQL)
- Si cambias de MySQL a PostgreSQL, solo cambias Infrastructure

---

### PASO 8: Catalog Interfaces - Controller y DTOs

#### 8.1 CreateProductResource.cs (DTO de entrada)
```csharp
namespace ProyectoBasico.Catalog.Interfaces.REST.Resources;

// DTO para recibir datos del cliente HTTP
public record CreateProductResource(
    string Name,
    decimal Price
);
```

#### 8.2 ProductResource.cs (DTO de salida)
```csharp
namespace ProyectoBasico.Catalog.Interfaces.REST.Resources;

// DTO para enviar datos al cliente HTTP
public record ProductResource(
    int Id,
    string Name,
    decimal Price
);
```

**¿Qué hace?**
- **Resources = DTOs** (Data Transfer Objects)
- Separan el formato HTTP del modelo de dominio
- Permiten cambiar la API sin afectar el dominio

#### 8.3 Assemblers (Transformadores)

**CreateProductCommandFromResourceAssembler.cs**
```csharp
using ProyectoBasico.Catalog.Domain.Model.Commands;
using ProyectoBasico.Catalog.Interfaces.REST.Resources;

namespace ProyectoBasico.Catalog.Interfaces.REST.Transform;

// Convierte Resource (HTTP) → Command (Domain)
public static class CreateProductCommandFromResourceAssembler
{
    public static CreateProductCommand ToCommandFromResource(CreateProductResource resource)
    {
        return new CreateProductCommand(
            resource.Name,
            resource.Price
        );
    }
}
```

**ProductResourceFromEntityAssembler.cs**
```csharp
using ProyectoBasico.Catalog.Domain.Model.Aggregates;
using ProyectoBasico.Catalog.Interfaces.REST.Resources;

namespace ProyectoBasico.Catalog.Interfaces.REST.Transform;

// Convierte Entity (Domain) → Resource (HTTP)
public static class ProductResourceFromEntityAssembler
{
    public static ProductResource ToResourceFromEntity(Product entity)
    {
        return new ProductResource(
            entity.Id,
            entity.Name,
            entity.Price
        );
    }
}
```

**¿Qué hace?**
- **Assemblers = Transformadores**
- Convierten entre capas: HTTP ↔ Domain
- Mantienen separación de responsabilidades

#### 8.4 ProductsController.cs
```csharp
using Microsoft.AspNetCore.Mvc;
using ProyectoBasico.Catalog.Domain.Model.Commands;
using ProyectoBasico.Catalog.Domain.Services;
using ProyectoBasico.Catalog.Interfaces.REST.Resources;
using ProyectoBasico.Catalog.Interfaces.REST.Transform;

namespace ProyectoBasico.Catalog.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductCommandService _commandService;
    private readonly IProductQueryService _queryService;
    
    public ProductsController(
        IProductCommandService commandService,
        IProductQueryService queryService)
    {
        _commandService = commandService;
        _queryService = queryService;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductResource resource)
    {
        try
        {
            // 1. Transformar Resource → Command
            var command = CreateProductCommandFromResourceAssembler
                .ToCommandFromResource(resource);
            
            // 2. Ejecutar Command Service
            var result = await _commandService.Handle(command);
            
            if (result == null)
                return StatusCode(500, new { message = "Error creating product" });
            
            // 3. Transformar Entity → Resource
            var productResource = ProductResourceFromEntityAssembler
                .ToResourceFromEntity(result);
            
            // 4. Retornar 201 Created
            return StatusCode(201, productResource);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("already exists"))
                return Conflict(new { message = ex.Message });
            
            return StatusCode(500, new { message = "Internal server error" });
        }
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var query = new GetProductByIdQuery(id);
        var result = await _queryService.Handle(query);
        
        if (result == null)
            return NotFound(new { message = "Product not found" });
        
        var resource = ProductResourceFromEntityAssembler
            .ToResourceFromEntity(result);
        
        return Ok(resource);
    }
}
```

**Flujo completo del Controller:**
```
HTTP Request
    ↓
Controller recibe Resource (DTO)
    ↓
Assembler: Resource → Command
    ↓
CommandService.Handle(Command)
    ↓
Repository + UnitOfWork → BD
    ↓
Assembler: Entity → Resource
    ↓
HTTP Response
```

---

## 🔄 Flujo Completo: Crear un Producto

```
1. Cliente HTTP
   POST /api/v1/products
   Body: { "name": "Laptop", "price": 999.99 }
   
2. ProductsController.CreateProduct()
   ↓ Recibe CreateProductResource
   
3. CreateProductCommandFromResourceAssembler
   ↓ Convierte Resource → CreateProductCommand
   
4. ProductCommandService.Handle()
   ↓ Valida unicidad (FindByNameAsync)
   ↓ Crea Product (validaciones en constructor)
   ↓ AddAsync al repositorio
   ↓ CompleteAsync() → SaveChanges()
   
5. MySQL Database
   ↓ INSERT INTO products (name, price) VALUES (...)
   
6. ProductResourceFromEntityAssembler
   ↓ Convierte Product → ProductResource
   
7. HTTP Response 201 Created
   Body: { "id": 1, "name": "Laptop", "price": 999.99 }
```

---

## 📊 Diagrama de Capas

```
┌─────────────────────────────────────┐
│   INTERFACES LAYER                  │
│   - ProductsController              │  ← HTTP Endpoints
│   - Resources (DTOs)                │  ← Formato HTTP
│   - Assemblers                      │  ← Transformación
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   APPLICATION LAYER                │
│   - ProductCommandService           │  ← Orquesta casos de uso
│   - ProductQueryService             │  ← Orquesta consultas
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   DOMAIN LAYER                      │
│   - Product (Aggregate)             │  ← Lógica de negocio
│   - Commands/Queries                 │  ← Intenciones
│   - Repository Interfaces            │  ← Contratos
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   INFRASTRUCTURE LAYER               │
│   - ProductRepository                │  ← Implementación EF Core
│   - AppDbContext                     │  ← Configuración BD
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   DATABASE (MySQL)                   │
│   - products table                   │
└─────────────────────────────────────┘
```

---

## 🎓 Conceptos Clave Explicados

### 1. **Bounded Context**
- **Shared**: Código reutilizable (repositorios base, UnitOfWork)
- **Catalog**: Lógica específica de productos

### 2. **Layered Architecture**
- **Domain**: Reglas de negocio puras (sin dependencias externas)
- **Application**: Orquesta casos de uso
- **Infrastructure**: Implementaciones técnicas
- **Interfaces**: HTTP, DTOs

### 3. **CQRS (Command Query Responsibility Segregation)**
- **Commands**: Modifican datos (CreateProductCommand)
- **Queries**: Solo leen datos (GetProductByIdQuery)
- **Separación**: Diferentes servicios para cada tipo

### 4. **Repository Pattern**
- **Interfaz en Domain**: Define el contrato
- **Implementación en Infrastructure**: Usa EF Core
- **Beneficio**: Fácil cambio de tecnología

### 5. **Unit of Work**
- Agrupa múltiples operaciones
- `CompleteAsync()` guarda todos los cambios juntos
- Útil para transacciones

### 6. **Dependency Injection**
- Las dependencias se inyectan por constructor
- Facilita testing y mantenimiento
- Configurado en `Program.cs`

---

## ✅ Checklist de Aprendizaje

- [ ] Entiendo qué es un Bounded Context
- [ ] Entiendo las 4 capas de la arquitectura
- [ ] Entiendo la diferencia entre Command y Query (CQRS)
- [ ] Entiendo el patrón Repository
- [ ] Entiendo qué hace Unit of Work
- [ ] Entiendo cómo fluyen los datos desde HTTP hasta BD
- [ ] Entiendo por qué usamos Assemblers
- [ ] Entiendo la separación Domain vs Infrastructure

---

## 🚀 Próximo Paso

Una vez entiendas este ejemplo básico, podrás aplicar los mismos conceptos al proyecto completo de StreamVerse (Users).

**Diferencias principales:**
- StreamVerse tiene más validaciones de negocio
- StreamVerse tiene enums (EUserStatus)
- StreamVerse tiene más reglas condicionales
- Pero la **estructura es la misma** ✨

---

**¡Ahora tienes las bases para entender cualquier proyecto con esta arquitectura!** 🎉

