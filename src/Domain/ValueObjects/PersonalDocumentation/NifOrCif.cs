namespace SharedKernel.Domain.ValueObjects.PersonalDocumentation;

/// <summary> Represents a Spanish NIF or CIF value. </summary>
public class NifOrCif
{
    /// <summary> Initializes a NIF or CIF with a value. </summary>
    /// <param name="value">The NIF or CIF value.</param>
    public NifOrCif(string value)
    {
        Value = value;
    }

    /// <summary> Initializes a NIF or CIF for framework use. </summary>
    protected NifOrCif() { }

    /// <summary> Creates a NIF or CIF from the specified value. </summary>
    /// <param name="value">The NIF or CIF value.</param>
    /// <returns>The created NIF or CIF.</returns>
    public static NifOrCif Create(string value)
    {
        return new NifOrCif(value);
    }

    /// <summary> Gets the NIF or CIF value. </summary>
    public string Value { get; private set; } = null!;

    /// <summary> Indicates whether the value is a valid NIF or CIF. </summary>
    /// <returns><see langword="true"/> when the value is valid; otherwise, <see langword="false"/>.</returns>
    public bool IsValid()
    {
        return Nif.Create(Value).IsValid() || Cif.Create(Value).IsValid();
    }
}