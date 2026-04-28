// code snippets stolen from https://dev.to/adrianbailador/result-pattern-in-c-fal

namespace Backend.Db.Utils;
public record Error(int Code, string Description)
{
    public static readonly Error None = new(0, string.Empty);

    // Factory methods for common error types
    public static Error NotFound(string description) =>
        new NotFoundError(404, description);

    public static Error BadRequest(string description) =>
        new ValidationError(400, description);

    public static Error Conflict(string description) =>
        new ConflictError(409, description);

    public static Error Unauthorized(string description) =>
        new UnauthorizedError(401, description);

    public static Error Forbidden(string description) =>
        new UnauthorizedError(403, description);

    public static Error Failure(int code, string description) =>
        new(code, description);
}

// Typed errors for better categorisation
public sealed record NotFoundError(int Code, string Description) 
    : Error(Code, Description);

public sealed record ValidationError(int Code, string Description) 
    : Error(Code, Description);

public sealed record ConflictError(int Code, string Description) 
    : Error(Code, Description);

public sealed record UnauthorizedError(int Code, string Description) 
    : Error(Code, Description);
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new ArgumentException("Success result cannot have an error", nameof(error));
        if (!isSuccess && error == Error.None)
            throw new ArgumentException("Failure result must have an error", nameof(error));

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);

    // Implicit conversion from Error to Result
    public static implicit operator Result(Error error) => Failure(error);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access value of a failed result");

    private Result(TValue value) : base(true, Error.None)
    {
        _value = value;
    }

    private Result(Error error) : base(false, error)
    {
        _value = default;
    }

    public static Result<TValue> Success(TValue value) => new(value);
    public new static Result<TValue> Failure(Error error) => new(error);

    // Implicit conversions for cleaner syntax
    public static implicit operator Result<TValue>(TValue value) => Success(value);
    public static implicit operator Result<TValue>(Error error) => Failure(error);
}


public static class ResultExtensions
{
    // Transform the value if successful
    public static Result<TOut> Map<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, TOut> mapper)
    {
        return result.IsSuccess
            ? Result<TOut>.Success(mapper(result.Value))
            : Result<TOut>.Failure(result.Error);
    }

    // Chain operations that return Results
    public static Result<TOut> Bind<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Result<TOut>> binder)
    {
        return result.IsSuccess
            ? binder(result.Value)
            : Result<TOut>.Failure(result.Error);
    }

    // Handle both success and failure cases
    public static TOut Match<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, TOut> onSuccess,
        Func<Error, TOut> onFailure)
    {
        return result.IsSuccess
            ? onSuccess(result.Value)
            : onFailure(result.Error);
    }

    // Execute action on success
    public static Result<T> Tap<T>(
        this Result<T> result,
        Action<T> action)
    {
        if (result.IsSuccess)
            action(result.Value);
        return result;
    }

    // Convert Result to Result<T>
    public static Result<T> ToResult<T>(this Result result, T value)
    {
        return result.IsSuccess
            ? Result<T>.Success(value)
            : Result<T>.Failure(result.Error);
    }
}