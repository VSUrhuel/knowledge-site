# Lurnyx - C# and Project Coding Conventions

## 1. Introduction

This document outlines the standard coding conventions and best practices for the Lurnyx project. The purpose of these standards is to ensure our codebase is consistent, readable, and easy to maintain for all team members.

---

## 2. C# Naming Conventions

We will follow the standard Microsoft C# naming conventions.

### 2.1. PascalCase

Use `PascalCase` for all public members, types, and classes.

- **Classes, Structs, Enums, Records:**
  ```csharp
  public class TrainingService { }
  public enum UserRole { }
  ```
- **Methods & Properties:**
  ```csharp
  public int TrainingId { get; set; }
  public async Task<User> GetUserByIdAsync(int id) { }
  ```
- **Constants (`public const`, `public static readonly`):**
  ```csharp
  public const int DefaultPageSize = 20;
  ```

### 2.2. camelCase

Use `camelCase` for local variables and method parameters.

```csharp
public void UpdateUser(int userId, UserViewModel updatedUser)
{
    var userFromDb = _repository.GetUserById(userId);
    // ...
}
```

### 2.3. Private and Internal Fields

Private or internal fields must be prefixed with an underscore (`_`) and use `camelCase`.

```csharp
public class TrainingService : ITrainingService
{
    private readonly ITrainingRepository _trainingRepository;
    private readonly ILogger<TrainingService> _logger;

    public TrainingService(ITrainingRepository trainingRepository, ILogger<TrainingService> logger)
    {
        _trainingRepository = trainingRepository;
        _logger = logger;
    }
}
```

### 2.4. Interfaces

Interface names must be prefixed with a capital `I` and use `PascalCase`.

```csharp
public interface IUserService
{
    // ...
}
```

### 2.5. Asynchronous Methods

All methods that are awaitable must have the `Async` suffix.

```csharp
public async Task<bool> SaveChangesAsync()
{
    // ...
}
```

---

## 3. File and Folder Naming Conventions

### 3.1. File Naming

- C# file names must match the name of the public class they contain (e.g., `TrainingService.cs` contains the `TrainingService` class).
- Partial view files must be prefixed with an underscore (e.g., `_Layout.cshtml`, `_CardPartial.cshtml`).

### 3.2. Folder Naming

- All folder names should use `PascalCase` (e.g., `Controllers`, `ViewModels`, `Services`).
- **ViewModels:** ViewModels in the `Lurnyx.WebApp` project should be organized into sub-folders corresponding to the controller that uses them.
  - `Lurnyx.WebApp/Models/AccountViewModels/LoginViewModel.cs`
  - `Lurnyx.WebApp/Models/TrainingViewModels/TrainingDetailViewModel.cs`

---

## 4. C# Best Practices

### 4.1. File Organization & `using` Directives

- Organize `using` statements with system namespaces first, followed by third-party libraries, and finally our own project's namespaces.

### 4.2. Asynchronous Programming

- **Always** use the `async` and `await` keywords for I/O-bound operations, including database calls (`ToListAsync`, `SaveChangesAsync`), file access, and external API calls.
- Controller actions that perform I/O should return `Task<IActionResult>`.

### 4.3. Dependency Injection (DI)

- Services, repositories, and other dependencies should always be injected into a class via its constructor. Never use `new` to instantiate a service or repository.

  ```csharp
  // Correct way
  public class AccountController : Controller
  {
      private readonly IUserService _userService;

      public AccountController(IUserService userService)
      {
          _userService = userService;
      }
  }
  ```

### 4.4. Controllers

- Controllers should be "thin." Their only job is to handle the web request, call a service to do the real work, and return a view or response.
- **No business logic** should be placed directly in a controller. All logic must be delegated to the `Lurnyx.Services` layer.
- Controllers should receive and return **ViewModel** objects, never the raw database entities from `Lurnyx.Data.Models`.

### 4.5. Services

- The `Lurnyx.Services` project contains all the business logic for the application.
- A service method takes input (often from a ViewModel), performs operations (validations, calculations, orchestrating repository calls), and returns a result.

### 4.6. Repositories

- The `Lurnyx.Data` project contains repositories. A repository's only responsibility is to execute database operations (CRUD - Create, Read, Update, Delete).
- Repositories should not contain any business logic.

---

## 5. ViewModels

- **Purpose:** ViewModels are classes specifically designed to carry data to and from a View. They prevent security issues like over-posting and separate the concerns of our database models from our UI.
- **Usage:**
  1.  A controller action receives a `ViewModel` from a user's form submission.
  2.  The controller passes this `ViewModel` to a service.
  3.  The service maps the `ViewModel` to a database entity before saving it.
  4.  When retrieving data, the service maps a database entity to a `ViewModel` before returning it to the controller.
