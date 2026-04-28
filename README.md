# Travel and Accommodation Booking Platform

A comprehensive backend API for managing travel accommodations, hotel bookings, and shopping cart management. Built with .NET 10 and SQL Server, providing secure authentication, advanced validation, and RESTful endpoints.

## Project Structure

```
├── Backend/              # Main API application
├── Backend.Db/          # Data access layer with Entity Framework Core
├── Backend.Test/        # Unit and integration tests
└── app.slnx             # Solution file
```

## Technology Stack

### Core Framework
- **.NET 10** - Latest .NET runtime for high performance and modern C# features
- **ASP.NET Core** - Web framework for building APIs

### Data Access
- **Entity Framework Core 10.0** - ORM for database interactions
  - SQL Server support for production
  - SQLite support for testing
- **Migrations** - Auto-applied on application startup

### Authentication & Security
- **JWT Bearer Tokens** - Stateless authentication
- **Microsoft.AspNetCore.Authentication.JwtBearer** - JWT validation
- **Microsoft.Identity.Web** - Identity management integration
- **Password Hashing** - ASP.NET Core Identity password hasher

### Validation
- **FluentValidation 12.1** - Declarative validation rules for DTOs and entities
- Custom validation filters for endpoint-level validation

### API Documentation
- **NSwag/OpenAPI** - Automatic API documentation and schema generation

### Testing
- **xUnit** - Modern unit testing framework
- **Moq & Moq.EntityFrameworkCore** - Mocking framework for isolated unit tests
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing utilities
- **Coverlet** - Code coverage collection

## Architecture Patterns

### 1. **Repository Pattern**
Generic repository implementation (`IRepository<T>`) for data access abstraction:
- `Repository<T>` - Generic base repository
- `HotelRepository` - Specialized hotel queries
- `UserRepository` - User-specific data operations
- `ShoppingCartRepository` - Cart operations

### 2. **Unit of Work Pattern**
Manages transactions and repository lifecycle:
- Coordinates multiple repositories within a single transaction scope
- Automatic transaction handling with configurable isolation levels
- Supports rollback on failure

### 3. **Service Layer**
Business logic abstraction:
- `UserService` - User management and validation
- `JwtTokenGenerator` - Token generation and claims handling
- `BookingService` - Booking creation with availability checks
- `ShoppingCartService` - Cart management
- `SeedInitialUserService` - Database seeding

### 4. **Minimal APIs / Endpoint-Based Architecture**
Clean separation of concerns:
- `AuthEndpoints` - Authentication routes (login, register)
- `HotelEndpoints` - Hotel search and details
- `ShoppingEndpoints` - Cart operations
- `Admin/*Controllers` - Admin panel operations

### 5. **Result Pattern**
Functional error handling without exceptions:
- `Result<T>` - Success/failure encapsulation with value
- `Result` - Pure success/failure without value
- `Error` - Typed errors (NotFound, Conflict, Validation, Unauthorized)
- Extension methods for mapping and transformation

### 6. **Dependency Injection**
Full DI container configuration:
- Scoped services for request-scoped operations
- Transient services for lightweight operations
- Factory pattern for DbContext creation

### 7. **DTO Pattern**
Data transfer objects for API contracts:
- Request DTOs (LoginDto, RegisterDto, HotelSearchRequest, etc.)
- Response DTOs (JwtTokenResponse, HotelResultDto, etc.)
- Admin DTOs for management operations

## Setup & Deployment

### Prerequisites
- .NET 10 SDK
- SQL Server 2019+ (or LocalDB for development)
- Visual Studio Code or Visual Studio 2022 (optional)

### Configuration
Update `appsettings.json` with your environment settings:

```json
{
  "ConnectionStrings": {
    "TravelAndBookingDbContextConnection": "Server=.;Database=TravelAndBookingDb;Trusted_Connection=True;"
  },
  "Jwt": {
    "Secret": "your-secret-key-min-32-chars-long",
    "Issuer": "your-issuer",
    "Audience": "your-audience"
  },
  "RootAdminData": {
    "Username": "admin",
    "Email": "admin@example.com",
    "Password": "AdminPassword123!"
  }
}
```

### Running the Application

1. **Navigate to the Backend directory**
   ```powershell
   cd Backend
   ```

2. **Restore dependencies**
   ```powershell
   dotnet restore
   ```

3. **Run the application**
   ```powershell
   dotnet run
   ```
   
   Or use watch mode for development:
   ```powershell
   dotnet watch
   ```

4. **The API will be available at**
   - HTTP: `http://localhost:5155`
   - HTTPS: `https://localhost:7149`
   - OpenAPI/Swagger: `http://localhost:5155/swagger`

### Database Setup

**Important:** Database migrations are automatically applied when the application starts. You do **NOT** need to run `dotnet ef database update` manually.

The application performs the following on startup via extension methods:

1. **ApplyMigrations()** - Creates the database (if needed) and applies all pending migrations
2. **SeedInitialUsers()** - Creates the initial admin user from `RootAdminData` configuration
3. **Database Seeding** (Development only) - Populates sample data if enabled

### Running Tests

Run all tests:
```powershell
dotnet test
```

Run tests with code coverage:
```powershell
dotnet test /p:CollectCoverage=true
```

Run specific test class:
```powershell
dotnet test --filter "BookingServiceTest"
```

### Development Workflow

1. **Hot Reload**
   ```powershell
   cd Backend
   dotnet watch
   ```

2. **Create Migrations** (if schema changes)
   ```powershell
   cd Backend.Db
   dotnet ef migrations add MigrationName
   ```

3. **View API Documentation**
   Navigate to `http://localhost:5155/swagger` to explore endpoints

## Environment-Specific Configuration

### Development (`appsettings.Development.json`)
- OpenAPI documentation enabled
- Database seeding enabled
- Detailed error messages
- Query tracking enabled

### Production
- Disable OpenAPI exposure
- Implement rate limiting
- Enable HTTPS enforcement
- Connection pooling optimization

## Testing Strategy

- **Unit Tests** - Service and business logic testing with mocks
- **Integration Tests** - Full application pipeline testing with real migrations
- **Repository Tests** - Data access layer validation
- **xUnit Fixtures** - Reusable test setup and teardown

## Contributing

Follow these patterns when adding features:
1. Create DTOs for API contracts
2. Implement FluentValidation rules
3. Add business logic in services
4. Use Repository pattern for data access
5. Write unit tests covering success and error paths
6. Document endpoint behavior in code comments

## License

This project is provided as-is for educational and commercial use.


