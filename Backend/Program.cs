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
using Backend.ECommerce;
using System.Text.Json.Serialization;
using Backend.Utils.Extensions;
using Backend.Db;
using Backend.Utils;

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
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<HotelRepository>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IRandomGenerator, RandomGenerator>();

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("IsAdminUser", x => x.RequireRole("Admin"));

builder.Services.AddTransient<SeedInitialUserService>();
builder.Services.Configure<InitialUserOptions>(builder.Configuration.GetSection("RootAdminData"));

builder.Services.AddControllers();
builder.Services.AddScoped<ShoppingCartService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.ConfigureHttpJsonOptions(opt =>
    opt.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddScoped<Func<TravelAndBookingDbContext>>(
    (provider) => () => provider.GetService<TravelAndBookingDbContext>()!);
builder.Services.AddScoped<DbFactory>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// initialize DB
await app.ApplyMigrations();
await app.SeedInitialUsers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
    await app.UseDbSeeding();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
