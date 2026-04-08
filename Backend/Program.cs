using System.Text;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.Auth;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;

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

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<JwtTokenGenerator>();

builder.Services.AddValidation();
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("IsAdminUser", x => x.RequireRole("Admin"));

builder.Services.AddTransient<SeedInitialUserService>();
builder.Services.Configure<InitialUserOptions>(builder.Configuration.GetSection("RootAdminData"));

var app = builder.Build();

app.SeedInitialUsers();

app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/login", async ([FromServices] JwtTokenGenerator jwtTokenGenerator, [FromServices] UserService userService, LoginDto user) =>
{
    var dbUser = await userService.VerifyUserCredentials(user);
    if (dbUser is null)
        return Results.Unauthorized();
    var token = jwtTokenGenerator.GenerateToken(dbUser);
    return Results.Ok(new JwtTokenResponse() { AccessToken = token });
});

app.MapPost("/register", async ([FromServices] UserService userService, RegisterDto user, IValidator<RegisterDto> validator) =>
{
    var validationResult = validator.Validate(user);
    if (!validationResult.IsValid)
    {
        return Results.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
    }
    var userCreated = await userService.RegisterUser(user);
    // TODO: create dto for user in db
    userCreated.HashedPassword = "";
    // TODO: create endpoint for users
    return Results.Created($"users/{userCreated.UserId}", userCreated);
});

app.MapGet("/test-auth", [Authorize] async () =>
{
    return "Is authenticated";
});

app.MapGet("/test-admin", [Authorize(Policy = "IsAdminUser")] async () =>
{
    return "Is admin";
});

app.Run();
