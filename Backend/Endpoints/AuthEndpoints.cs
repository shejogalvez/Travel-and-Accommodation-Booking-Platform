using Backend.Auth;
using Backend.Dto;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using Backend.Db.Models;

namespace Backend.Endpoints
{
    public static class AuthEndpoints
    {
        public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group, bool IsDevelopment)
        {
            group.MapPost("/login", LoginUser);
            group.MapPost("/register", RegisterUser);

            if (IsDevelopment)
            {
                group.MapGet("/test-auth", TestAuthentication);

                group.MapGet("/test-admin", TestIsAdminRole);
            }

            return group;

        }

        public static async Task<Results<Ok<JwtTokenResponse>, UnauthorizedHttpResult>> LoginUser(
            [FromServices] IJwtTokenGenerator jwtTokenGenerator,
            [FromServices] IUserService userService,
            LoginDto user)
        {
            var dbUser = await userService.GetVerifiedUser(user);
            if (dbUser is null)
                return TypedResults.Unauthorized();
            var token = jwtTokenGenerator.GenerateToken(dbUser);
            return TypedResults.Ok(new JwtTokenResponse() { AccessToken = token });
        }

        public static async Task<Results<ProblemHttpResult, Created<User>>> RegisterUser(
            [FromServices] IUserService userService,
            RegisterDto user,
            IValidator<RegisterDto> validator)
        {
            var validationResult = validator.Validate(user);
            if (!validationResult.IsValid)
            {
                return TypedResults.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
            }
            var userCreated = await userService.RegisterUser(user);
            // TODO: create dto for user in db
            userCreated.HashedPassword = "";
            // TODO?: create endpoint for users
            return TypedResults.Created($"users/{userCreated.UserId}", userCreated);
        }

        [Authorize]
        public static async Task<string> TestAuthentication() => "Is authenticated";
        [Authorize]
        public static async Task<string> TestIsAdminRole() => "Is admin";
    }
}