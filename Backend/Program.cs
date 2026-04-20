using System.Text;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Auth;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Backend.Endpoints;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)),
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
    };

});

string ConnectionString = builder.Configuration.GetConnectionString("TravelAndBookingDbContextConnection") ?? throw new InvalidOperationException("Connection string 'TravelAndBookingDbContextConnection' not found.");
builder.Services.AddDbContext<TravelAndBookingDbContext>(options =>
{
    options.UseSqlServer(ConnectionString);
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<HotelRepository>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(IRepositoryRequestValidator<>), typeof(RepositoryRequestValidator<>));

builder.Services.AddValidation();
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("IsAdminUser", x => x.RequireRole("Admin"));

builder.Services.AddTransient<SeedInitialUserService>();
builder.Services.Configure<InitialUserOptions>(builder.Configuration.GetSection("RootAdminData"));

var app = builder.Build();

app.SeedInitialUsers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("").MapAuthEndpoints(app.Environment.IsDevelopment());

var apiGroup = app.MapGroup("/api").RequireAuthorization(); 
var hotelsGroup = apiGroup.MapGroup("/hotels");
hotelsGroup.MapHotelEndpoints();

app.Run();
