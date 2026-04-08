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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Jwt:Secret")),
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


var app = builder.Build();

app.UseAuthentication();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/login", async ([FromServices] JwtTokenGenerator jwtTokenGenerator, [FromServices] UserService userService, LoginDto user) =>
{
    // imagine that I created a user schema in DB with roles and stuff
    if (!await userService.VerifyUserCredentials(user))
        return Results.Unauthorized();
    var token = jwtTokenGenerator.GenerateToken(user);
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

app.Run();
