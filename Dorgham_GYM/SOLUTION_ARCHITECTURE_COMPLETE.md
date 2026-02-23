# Complete Solution Architecture Guide

## ??? Solution Overview

This is a **3-Layer Architecture** solution with **4 projects**:

```
???????????????????????????????????????????????????????????????????
?                    PRESENTATION LAYER                           ?
???????????????????????????????????????????????????????????????????
?  Dorgham_GYM (MVC)         ?   TechnicalTask.API (Web API)     ?
?  - Cookie Authentication    ?   - JWT Authentication            ?
?  - Razor Views              ?   - Swagger/OpenAPI               ?
?  - Session Management       ?   - RESTful Endpoints             ?
???????????????????????????????????????????????????????????????????
                              ?
???????????????????????????????????????????????????????????????????
?                    BUSINESS LOGIC LAYER                         ?
???????????????????????????????????????????????????????????????????
?              TechnicalTask.BusinessLogic                        ?
?  - Entities (Domain Models)                                     ?
?  - DTOs (Data Transfer Objects)                                 ?
?  - Interfaces (Contracts)                                       ?
?  - Services (Business Logic)                                    ?
?  - Utils (Helpers)                                              ?
?  - AutoMapper Configuration                                     ?
???????????????????????????????????????????????????????????????????
                              ?
???????????????????????????????????????????????????????????????????
?                    DATA ACCESS LAYER                            ?
???????????????????????????????????????????????????????????????????
?              TechnicalTask.DataAccess                           ?
?  - DbContext                                                    ?
?  - Repositories                                                 ?
?  - Unit of Work                                                 ?
?  - Migrations                                                   ?
???????????????????????????????????????????????????????????????????
                              ?
???????????????????????????????????????????????????????????????????
?                      DATABASE                                   ?
?                   SQL Server                                    ?
???????????????????????????????????????????????????????????????????
```

---

## ?? Project Structure

### 1. TechnicalTask.BusinessLogic (Class Library)

**Purpose**: Contains all business logic, domain models, and contracts.

```
TechnicalTask.BusinessLogic/
??? Entities/
?   ??? General/
?   ?   ??? BaseEntity.cs          ? All entities inherit from this
?   ?   ??? ApplicationUser.cs     ? Identity User (int ID)
?   ??? Buiseness/
?       ??? Customer.cs            ? Customer profile entity
?       ??? Order.cs               ? Order entity
??? DTOs/
?   ??? AccountDtos/
?   ?   ??? LoginUserDto.cs        ? Login model
?   ?   ??? RegisterUserDto.cs     ? Base registration model
?   ?   ??? ConfirmEmailDto.cs     ? Email confirmation model
?   ?   ??? ForgotPasswordDto.cs   ? Password reset request
?   ?   ??? ResetPasswordDto.cs    ? Password reset model
?   ??? CustomerDtos/
?   ?   ??? RegisterCustomerDto.cs ? Customer registration (extends RegisterUserDto)
?   ?   ??? DisplayCustomerDto.cs  ? Customer display model
?   ?   ??? UpdateCustomerDto.cs   ? Customer update model
?   ??? OrderDtos/
?       ??? DisplayOrderDto.cs     ? Order display model
?       ??? CreateOrderDto.cs      ? Order creation model
??? Interfaces/
?   ??? IRepositories/
?   ?   ??? IBaseRepository.cs     ? Generic CRUD interface
?   ?   ??? ICustomerRepo.cs       ? Customer-specific operations
?   ?   ??? IOrderRepo.cs          ? Order-specific operations
?   ??? IServices/
?   ?   ??? IAccountService.cs     ? Authentication operations
?   ?   ??? ICustomerService.cs    ? Customer operations
?   ?   ??? IOrderService.cs       ? Order operations
?   ?   ??? IEmailService.cs       ? Email operations
?   ??? IUnitOfWorks/
?       ??? IUnitOfWork.cs         ? Unit of Work interface
??? Services/
?   ??? AccountService.cs          ? Authentication implementation
?   ??? CustomerService.cs         ? Customer business logic
?   ??? OrderService.cs            ? Order business logic
?   ??? EmailService.cs            ? Email sending implementation
??? Utils/
?   ??? Result.cs                  ? Standard response wrapper
?   ??? MyCalims.cs                ? Custom claim constants
?   ??? MyTokenHandler.cs          ? JWT token generator
??? MapperConfigration/
    ??? MappingConfig.cs           ? AutoMapper profiles
```

### 2. TechnicalTask.DataAccess (Class Library)

**Purpose**: Database access, repositories, and migrations.

```
TechnicalTask.DataAccess/
??? Data/
?   ??? ApplicationDBContext.cs    ? EF Core DbContext
??? Repositories/
?   ??? BaseRepository.cs          ? Generic repository implementation
?   ??? CustomerRepo.cs            ? Customer repository
?   ??? OrderRepo.cs               ? Order repository
??? UnitOfWorks/
?   ??? UnitOfWork.cs              ? Unit of Work implementation
??? Migrations/
    ??? 20250926192105_Init_DB.cs
    ??? 20250927130111_AddCustomerTable.cs
    ??? 20250928195200_AddOrderTable.cs
    ??? ApplicationDBContextModelSnapshot.cs
```

### 3. Dorgham_GYM (MVC Web Application)

**Purpose**: Frontend MVC application with cookie-based authentication.

```
Dorgham_GYM/
??? Controllers/
?   ??? HomeController.cs          ? Home page controller
?   ??? AccountController.cs       ? Authentication controller
??? Views/
?   ??? Home/
?   ?   ??? Index.cshtml           ? Home page (Hero Slider)
?   ?   ??? Privacy.cshtml
?   ??? Account/
?   ?   ??? Login.cshtml
?   ?   ??? Register.cshtml
?   ?   ??? ConfirmEmail.cshtml
?   ?   ??? ForgotPassword.cshtml
?   ?   ??? ForgotPasswordConfirmation.cshtml
?   ?   ??? ResetPassword.cshtml
?   ??? Shared/
?       ??? _Layout.cshtml         ? Main layout
?       ??? _ValidationScriptsPartial.cshtml
??? Helpers/
?   ??? SessionHelper.cs           ? Session extension methods
??? wwwroot/
?   ??? css/
?   ?   ??? site.css
?   ?   ??? gym-theme.css
?   ?   ??? hero-slider.css
?   ?   ??? pagination.css
?   ??? js/
?   ?   ??? site.js
?   ?   ??? auth-forms.js
?   ?   ??? hero-slider.js
?   ??? Images/
?       ??? home/
?           ??? logo.jpeg
?           ??? slider_1.jpeg
?           ??? slider_2.jpeg
?           ??? slider_3.jpeg
??? Program.cs                     ? App configuration
```

### 4. TechnicalTask.API (Web API)

**Purpose**: RESTful API with JWT authentication.

```
TechnicalTask.API/
??? Controllers/
?   ??? AccountController.cs       ? Auth endpoints
?   ??? OrderController.cs         ? Order endpoints
??? Program.cs                     ? API configuration
??? appsettings.json               ? Configuration
```

---

## ?? Design Patterns Used

### 1. Repository Pattern

**Location**: `TechnicalTask.DataAccess/Repositories/`

**Interface** (BusinessLogic):
```csharp
public interface IBaseRepository<T> where T : BaseEntity
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    T Add(T entity);
    T Update(T entity);
    T Delete(int id);
}
```

**Implementation** (DataAccess):
```csharp
public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDBContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(ApplicationDBContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public IEnumerable<T> GetAll() => _dbSet.Where(e => !e.IsDeleted);
    public T GetById(int id) => _dbSet.SingleOrDefault(e => e.Id == id && !e.IsDeleted);
    
    public T Add(T entity)
    {
        entity.CreatedAt = DateTime.Now;
        return _dbSet.Add(entity).Entity;
    }

    public T Update(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        entity.UpdatedAt = DateTime.Now;
        return entity;
    }

    public T Delete(int id)
    {
        T entity = _dbSet.Find(id);
        if (entity == null) return null;
        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.Now;
        return entity;
    }
}
```

**Specific Repository**:
```csharp
public interface IOrderRepo : IBaseRepository<Order>
{
    IEnumerable<Order> GetAllDeleted();
}

public class OrderRepo : BaseRepository<Order>, IOrderRepo
{
    public OrderRepo(ApplicationDBContext context) : base(context) { }
    public IEnumerable<Order> GetAllDeleted() => _dbSet.Where(o => o.IsDeleted);
}
```

### 2. Unit of Work Pattern

**Interface** (BusinessLogic):
```csharp
public interface IUnitOfWork
{
    Task SaveChangesAsync();
    ICustomerRepo CustomerRepo { get; }
    IOrderRepo OrderRepo { get; }
}
```

**Implementation** (DataAccess):
```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDBContext context;
    private readonly ICustomerRepo customerRepo;
    private readonly IOrderRepo orderRepo;

    public UnitOfWork(ApplicationDBContext context) => this.context = context;

    public ICustomerRepo CustomerRepo => customerRepo ?? new CustomerRepo(context);
    public IOrderRepo OrderRepo => orderRepo ?? new OrderRepo(context);

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
```

### 3. Result Pattern (Response Wrapper)

**Location**: `TechnicalTask.BusinessLogic/Utils/Result.cs`

```csharp
public class Result<T> where T : class
{
    public bool IsFail { get; set; }
    public string Message { get; set; }
    public T ReturnedObj { get; set; }

    public Result<T> Fail(string message = "", T returnedObj = null)
    {
        IsFail = true;
        Message = message;
        return this;
    }
    
    public Result<T> Success(string message = "", T returnedObj = null)
    {
        IsFail = false;
        Message = message;
        ReturnedObj = returnedObj;
        return this;
    }
}
```

**Usage in Service**:
```csharp
public Result<DisplayCustomerDto> GetCustomerById(int id)
{
    var result = new Result<DisplayCustomerDto>(isFail: false);
    try
    {
        var customer = unitOfWork.CustomerRepo.GetById(id);
        if (customer == null)
            return result.Fail("Customer not found");
        var customerDto = mapper.Map<DisplayCustomerDto>(customer);
        return result.Success(returnedObj: customerDto);
    }
    catch (Exception ex)
    {
        return result.Fail(ex.Message);
    }
}
```

**Usage in Controller**:
```csharp
[HttpGet("GetOrderById/{id}")]
public IActionResult GetOrderById(int id)
{
    var result = orderService.GetById(id);
    return result.IsFail ? BadRequest(result) : Ok(result);
}
```

### 4. DTO Pattern (Data Transfer Objects)

**Purpose**: Separate domain models from API/View models.

**Registration DTO Hierarchy**:
```csharp
// Base registration DTO
public class RegisterUserDto 
{
    [Required, MaxLength(40)]
    public string UserName { get; set; }
    [Required, MaxLength(40), EmailAddress]
    public string Email { get; set; }
    [Required, MaxLength(20)]
    public string Password { get; set; }
    [Compare("Password")]
    public string ConfirmPassword { get; set; }
}

// Extended for Customer
public class RegisterCustomerDto : RegisterUserDto
{
    [Required, MaxLength(50)]
    public string FullName { get; set; }
    [MaxLength(50)]
    public string Address { get; set; }
    [Range(0, 2)]
    public int Gender { get; set; }
}
```

### 5. Soft Delete Pattern

**Location**: `TechnicalTask.BusinessLogic/Entities/General/BaseEntity.cs`

```csharp
public class BaseEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }  // Soft delete flag
}
```

**All queries automatically filter deleted records**:
```csharp
public IEnumerable<T> GetAll() => _dbSet.Where(e => !e.IsDeleted);
public T GetById(int id) => _dbSet.SingleOrDefault(e => e.Id == id && !e.IsDeleted);
```

---

## ?? Authentication Patterns

### MVC (Dorgham_GYM) - Cookie + Identity

```csharp
// Program.cs
builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<ApplicationDBContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.LoginPath = "/Account/Login";
});
```

**Login Flow**:
```csharp
var principal = await signInManager.CreateUserPrincipalAsync(user);
var authProps = new AuthenticationProperties { IsPersistent = model.RememberMe };
await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal, authProps);
HttpContext.Session.SetUserSession(user.Id, user.UserName, user.Email);
```

### API (TechnicalTask.API) - JWT

```csharp
// Program.cs
builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = false,
    ValidateAudience = false,
    ValidateIssuerSigningKey = true,
    ValidateLifetime = true,
    IssuerSigningKey = MyTokenHandler.GetSecurityKey()
});
```

---

## ??? Entity Relationships

```
???????????????????        ???????????????????
? ApplicationUser ?        ?    Customer     ?
?  (Identity)     ??????????                 ?
?  int Id (PK)    ? 1 : 1  ?  int Id (FK)    ?
?  UserName       ?        ?  FullName       ?
?  Email          ?        ?  Address        ?
?  PhoneNumber    ?        ?  Gender         ?
?  PasswordHash   ?        ?  BannedUntil    ?
???????????????????        ?  BannedCount    ?
                           ???????????????????
                                    ?
                                    ? 1 : Many
                                    ?
                           ???????????????????
                           ?     Order       ?
                           ?  int Id (PK)    ?
                           ?  Title          ?
                           ?  Details        ?
                           ?  Price          ?
                           ?  CustomerId(FK) ?
                           ???????????????????
```

**Customer ? ApplicationUser (1:1)**:
```csharp
public class Customer : BaseEntity
{
    [ForeignKey("Id")]
    public virtual ApplicationUser User { get; set; }
    public virtual ICollection<Order> Orders { get; set; }
}
```

**Customer ? Order (1:Many)**:
```csharp
public class Order : BaseEntity
{
    [ForeignKey(nameof(Customer))]
    public int? CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
}
```

---

## ?? AutoMapper Configuration

**Location**: `TechnicalTask.BusinessLogic/MapperConfigration/MappingConfig.cs`

```csharp
public class MappingConfig : Profile
{
    public MappingConfig()
    {
        // User mappings
        CreateMap<RegisterUserDto, ApplicationUser>().ReverseMap();
        
        // Customer registration ? User (with inheritance)
        CreateMap<RegisterCustomerDto, ApplicationUser>()
            .IncludeBase<RegisterUserDto, ApplicationUser>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ReverseMap();
        
        // Customer registration ? Customer entity
        CreateMap<RegisterCustomerDto, Customer>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ReverseMap();
        
        // Order mappings
        CreateMap<DisplayOrderDto, Order>().ReverseMap();
        CreateMap<CreateOrderDto, Order>().ReverseMap();
        
        // Customer display mapping (with custom AfterMap)
        CreateMap<Customer, DisplayCustomerDto>().AfterMap((src, dist) =>
        {
            dist.Email = src.User?.Email;
            dist.UserName = src.User?.UserName;
        }).ReverseMap();
        
        CreateMap<Customer, UpdateCustomerDto>().ReverseMap();
        CreateMap<DisplayCustomerDto, UpdateCustomerDto>().ReverseMap();
    }
}
```

---

## ?? Dependency Injection Registration

### MVC (Dorgham_GYM/Program.cs)
```csharp
// Database
builder.Services.AddDbContext<ApplicationDBContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("TechTaskDB")));

// Identity with cookie auth
builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>()
    .AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingConfig));

// Email Service
builder.Services.AddScoped<IEmailService>(sp => new EmailService(...));

// Business Services
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

### API (TechnicalTask.API/Program.cs)
```csharp
// Database (with lazy loading)
builder.Services.AddDbContext<ApplicationDBContext>(options => 
    options.UseLazyLoadingProxies().UseSqlServer(...));

// Identity without cookie (API uses JWT)
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();

// Same services as MVC
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

---

## ?? Service Layer Pattern

### Standard Service Structure

```csharp
public class ExampleService : IExampleService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public ExampleService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    // GET ALL
    public Result<IEnumerable<DisplayExampleDto>> GetAll()
    {
        var result = new Result<IEnumerable<DisplayExampleDto>>(isFail: false);
        try
        {
            var entities = unitOfWork.ExampleRepo.GetAll();
            var dtos = mapper.Map<IEnumerable<DisplayExampleDto>>(entities);
            return result.Success(returnedObj: dtos);
        }
        catch (Exception ex)
        {
            return result.Fail(ex.Message);
        }
    }

    // GET BY ID
    public Result<DisplayExampleDto> GetById(int id)
    {
        var result = new Result<DisplayExampleDto>(isFail: false);
        try
        {
            var entity = unitOfWork.ExampleRepo.GetById(id);
            if (entity == null)
                return result.Fail("Example not found");
            var dto = mapper.Map<DisplayExampleDto>(entity);
            return result.Success(returnedObj: dto);
        }
        catch (Exception ex)
        {
            return result.Fail(ex.Message);
        }
    }

    // ADD
    public async Task<Result<CreateExampleDto>> Add(CreateExampleDto dto)
    {
        var result = new Result<CreateExampleDto>(isFail: false);
        try
        {
            // Validation logic here
            var entity = mapper.Map<Example>(dto);
            unitOfWork.ExampleRepo.Add(entity);
            await unitOfWork.SaveChangesAsync();
            var newDto = mapper.Map<CreateExampleDto>(entity);
            return result.Success("Added successfully", newDto);
        }
        catch (Exception ex)
        {
            return result.Fail(ex.Message);
        }
    }

    // UPDATE
    public async Task<Result<UpdateExampleDto>> Update(UpdateExampleDto dto)
    {
        var result = new Result<UpdateExampleDto>(isFail: false);
        try
        {
            var entity = unitOfWork.ExampleRepo.GetById(dto.Id);
            if (entity == null)
                return result.Fail("Not found");
            mapper.Map(dto, entity);
            unitOfWork.ExampleRepo.Update(entity);
            await unitOfWork.SaveChangesAsync();
            return result.Success("Updated successfully", dto);
        }
        catch (Exception ex)
        {
            return result.Fail(ex.Message);
        }
    }

    // DELETE (soft)
    public async Task<Result<string>> Delete(int id)
    {
        var result = new Result<string>(isFail: false);
        try
        {
            unitOfWork.ExampleRepo.Delete(id);
            await unitOfWork.SaveChangesAsync();
            return result.Success("Deleted successfully");
        }
        catch (Exception ex)
        {
            return result.Fail(ex.Message);
        }
    }
}
```

---

## ?? Naming Conventions

### Files & Classes
| Type | Convention | Example |
|------|------------|---------|
| Entity | PascalCase, Singular | `Customer.cs` |
| DTO (Display) | Display + EntityName + Dto | `DisplayCustomerDto.cs` |
| DTO (Create) | Create + EntityName + Dto | `CreateOrderDto.cs` |
| DTO (Update) | Update + EntityName + Dto | `UpdateCustomerDto.cs` |
| Interface | I + Name | `ICustomerService.cs` |
| Repository Interface | I + Entity + Repo | `ICustomerRepo.cs` |
| Service | EntityName + Service | `CustomerService.cs` |
| Repository | EntityName + Repo | `CustomerRepo.cs` |

### Namespaces
```
TechnicalTask.BusinessLogic.Entities.General
TechnicalTask.BusinessLogic.Entities.Buiseness
TechnicalTask.BusinessLogic.DTOs.AccountDtos
TechnicalTask.BusinessLogic.DTOs.CustomerDtos
TechnicalTask.BusinessLogic.DTOs.OrderDtos
TechnicalTask.BusinessLogic.Interfaces.IRepositories
TechnicalTask.BusinessLogic.Interfaces.IServices
TechnicalTask.BusinessLogic.Interfaces.IUnitOfWorks
TechnicalTask.BusinessLogic.Services
TechnicalTask.BusinessLogic.Utils
TechnicalTask.BusinessLogic.MapperConfigration
TechnicalTask.DataAccess.Data
TechnicalTask.DataAccess.Repositories
TechnicalTask.DataAccess.UnitOfWorks
TechnicalTask.DataAccess.Migrations
```

---

## ?? Adding New Feature Checklist

When adding a new entity (e.g., `Product`):

### 1. BusinessLogic Layer

- [ ] Create entity: `Entities/Buiseness/Product.cs` (inherits BaseEntity)
- [ ] Create DTOs: `DTOs/ProductDtos/`
  - [ ] `DisplayProductDto.cs`
  - [ ] `CreateProductDto.cs`
  - [ ] `UpdateProductDto.cs`
- [ ] Create interface: `Interfaces/IRepositories/IProductRepo.cs`
- [ ] Create service interface: `Interfaces/IServices/IProductService.cs`
- [ ] Implement service: `Services/ProductService.cs`
- [ ] Add to IUnitOfWork: `IProductRepo ProductRepo { get; }`
- [ ] Add AutoMapper mappings: `MappingConfig.cs`

### 2. DataAccess Layer

- [ ] Add DbSet: `DbSet<Product> Products { get; set; }`
- [ ] Create repository: `Repositories/ProductRepo.cs`
- [ ] Update UnitOfWork: Add `ProductRepo` property
- [ ] Create migration: `dotnet ef migrations add AddProductTable`

### 3. Presentation Layer (MVC)

- [ ] Register service: `builder.Services.AddScoped<IProductService, ProductService>();`
- [ ] Create controller: `Controllers/ProductController.cs`
- [ ] Create views: `Views/Product/`

### 4. Presentation Layer (API)

- [ ] Register service: `builder.Services.AddScoped<IProductService, ProductService>();`
- [ ] Create controller: `Controllers/ProductController.cs`

---

## ?? Key Patterns Summary

| Pattern | Purpose | Location |
|---------|---------|----------|
| Repository | Abstract data access | DataAccess/Repositories |
| Unit of Work | Transaction management | DataAccess/UnitOfWorks |
| Result<T> | Standardized responses | BusinessLogic/Utils |
| DTO | Data transfer objects | BusinessLogic/DTOs |
| Soft Delete | Never hard delete | BaseEntity.IsDeleted |
| AutoMapper | Object mapping | BusinessLogic/MapperConfigration |
| DI/IoC | Dependency injection | Program.cs |
| Identity | User authentication | Microsoft.AspNetCore.Identity |

---

## ?? Important Notes

1. **All entities must inherit from BaseEntity** for audit trail and soft delete
2. **Never call SaveChanges directly** - use `unitOfWork.SaveChangesAsync()`
3. **Always use Result<T> pattern** in services for consistent error handling
4. **DTOs separate concerns** - never expose entities directly
5. **AutoMapper handles conversions** - add mappings in MappingConfig
6. **Interfaces defined in BusinessLogic** - implementations in DataAccess
7. **Services depend on IUnitOfWork** - not individual repositories
8. **API uses JWT** - MVC uses Cookie authentication
9. **Lazy loading enabled in API** - not in MVC

---

**Status**: ? Architecture Fully Documented
**Last Updated**: 2024
