using System.Diagnostics.CodeAnalysis;

namespace Kama.Domain;

public class Result
{
    public Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None ||
            !isSuccess && error == Error.None)
        {
            throw new ArgumentException("Invalid error", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public Error Error { get; }

    public static Result Success() => new(true, Error.None);

    public static Result<TValue> Success<TValue>(TValue data, int totalCount = 0) =>
        new(data, true, Error.None, totalCount);

    public static Result Failure(Error error) => new(false, error);


    public static Result<TValue> Failure<TValue>(Error error) =>
        new(default, false, error);

    public static Result<TValue> Failure<TValue>(TValue data, Error error) =>
    new(data, false, error);
}

public class Result<TValue> : Result
{
    public int TotalCount { get; private set; }

    private readonly TValue? _data;

    public Result(TValue? data, bool isSuccess, Error error, int totalCount = 0)
        : base(isSuccess, error)
    {
        TotalCount = totalCount;
        _data = data;
    }

    [NotNull]
    public TValue Data => IsSuccess
        ? _data!
        : default;

    public static implicit operator Result<TValue>(TValue? data) =>
        data is not null ? Success(data) : Failure<TValue>(Error.NullValue);

    public static Result<TValue> ValidationFailure(Error error) =>
        new(default, false, error);
}
