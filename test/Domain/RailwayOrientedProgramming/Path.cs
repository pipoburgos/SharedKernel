using SharedKernel.Domain.RailwayOrientedProgramming;
using SharedKernel.Domain.ValueObjects;

namespace SharedKernel.Domain.Tests.RailwayOrientedProgramming;

public class Path : ValueObject<Path>
{
    protected Path() { }

    protected Path(string value) : this()
    {
        Value = value;
    }

    public static Result<Path> CreateResult(string value)
    {
        return Result
            .Create(new Path(value))
            .Ensure(x => !string.IsNullOrWhiteSpace(value) && Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out _),
                () => Error.Create("Invalid Path", nameof(Path)));
    }

    public string Value { get; private set; } = null!;
}