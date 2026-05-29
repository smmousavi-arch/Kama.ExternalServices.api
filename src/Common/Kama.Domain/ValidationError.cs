namespace Kama.Domain;

public sealed record ValidationError : Error
{

    public ValidationError(Error error)
      : base(
          code: error.Code,
          description: error.Description,
          type: error.Type)
    {
        Errors = [error];
    }

    public Error[] Errors { get; }
}
