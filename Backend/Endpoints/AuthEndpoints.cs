using Backend.Auth;
using Backend.Dto;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using Backend.Db.Models;

namespace Backend.Endpoints
{
    [Route("~/")]
    public class AuthEndpoints(IUserService userService) : ControllerBase
    {
        [HttpPost]
        [AllowAnonymous]
        [Route("login")]
        public async Task<Results<Ok<JwtTokenResponse>, UnauthorizedHttpResult, ProblemHttpResult>> LoginUser(
            [FromServices] IJwtTokenGenerator jwtTokenGenerator,
            [FromServices] IValidator<LoginDto> validator,
            [FromBody] LoginDto user)
        {
            var validationResult = validator.Validate(user);
            if (!validationResult.IsValid)
            {
                return TypedResults.Problem(new HttpValidationProblemDetails(validationResult.ToDictionary()));
            }
            var dbUser = await userService.GetVerifiedUser(user);
            if (dbUser is null)
                return TypedResults.Unauthorized();
            var token = jwtTokenGenerator.GenerateToken(dbUser);
            return TypedResults.Ok(new JwtTokenResponse() { AccessToken = token });
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("register")]
        public async Task<Results<ProblemHttpResult, Created<User>>> RegisterUser(
            [FromBody] RegisterDto user,
            [FromServices] IValidator<RegisterDto> validator)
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
            return TypedResults.Created($"users/{userCreated.Id}", userCreated);
        }

        [Authorize]
        [HttpGet]
        [Route("test-auth")]
        public async Task<string> TestAuthentication() => "Is authenticated";
        [Authorize(Policy = "IsAdminUser")]
        [HttpGet]
        [Route("test-admin")]
        public async Task<string> TestIsAdminRole() => "Is admin";
    }
}