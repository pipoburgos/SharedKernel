
namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary>
/// Represents the result of an operation.
/// A successful result always contains a value and may contain warnings.
/// A failed result contains errors and does not contain a value.
/// </summary>
public readonly record struct Result<T>
{
    /// <summary>
    /// Creates a successful result with a null value.
    /// </summary>
    public static Result<T> Empty()
    {
        return new Result<T>(((T?)default)!);
    }

    private readonly bool _hasValue;

    /// <summary>
    /// Gets the result value.
    /// </summary>
    public T Value =>
        _hasValue
            ? field!
            : throw new InvalidOperationException(
                "The result does not contain a value.");

    /// <summary>
    /// Gets the messages associated with the result.
    /// </summary>
    public IEnumerable<IResultMessage> Messages { get; } = new List<IResultMessage>();

    /// <summary>
    /// Indicates whether the result contains a value.
    /// </summary>
    public bool HasValue => _hasValue;

    /// <summary>
    /// Indicates whether the operation completed successfully.
    /// </summary>
    public bool IsSuccess => Messages != null && Messages.All(x => !x.IsError);

    /// <summary>
    /// Indicates whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Implicitly converts a value into a successful result.
    /// </summary>
    public static implicit operator Result<T>(T value) => new(value);

    /// <summary>
    /// Returns a string representation of the result.
    /// </summary>
    public override string ToString()
    {
        return HasValue
            ? Value?.ToString() ?? string.Empty
            : Messages != null ? string.Join(", ", Messages.Select(x => x.ToString())) : string.Empty;
    }

    private Result(IEnumerable<IResultMessage> errors)
    {
        if (errors == null)
            throw new ArgumentException(@"At least one error is required.", nameof(errors));

        var messages = errors.ToArray();

        if (messages.Length == 0)
            throw new ArgumentException(@"At least one message is required.", nameof(errors));

        //if (!messages.Any(x => x.IsError))
        //    throw new ArgumentException(@"A failed result must contain at least one error.", nameof(errors));

        Value = default;
        _hasValue = false;
        Messages = messages;
    }

    private Result(T value, IEnumerable<IResultMessage>? messages = null)
    {
        var list = messages?.ToArray() ?? [];

        if (list.Any(m => m.IsError))
            throw new ArgumentException(@"A successful result cannot contain errors.", nameof(messages));

        Value = value;
        _hasValue = true;
        Messages = list;
    }

    /// <summary> Creates a successful result. </summary>
    public static Result<T> Create(T value)
    {
        return new Result<T>(value);
    }

    /// <summary> Creates a successful result with warnings. </summary>
    public static Result<T> Create(T value, IEnumerable<IResultMessage> messages)
    {
        return new Result<T>(value, messages);
    }

    /// <summary> Creates a failed result. </summary>
    public static Result<T> Create(IEnumerable<IResultMessage> errors)
    {
        return new Result<T>(errors);
    }

    /// <summary> Creates a failed result. </summary>
    public static Result<Unit> Create(IResultMessage errors)
    {
        return new Result<Unit>([errors]);
    }
}
