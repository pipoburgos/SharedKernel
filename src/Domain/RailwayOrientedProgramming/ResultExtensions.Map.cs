namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary> Para transformar el valor de un Result exitoso. </summary>
public static partial class ResultExtensions
{
    /// <summary> Para transformar el valor de un Result exitoso. </summary>
    public static Result<TU> Map<T, TU>(this Result<T> result, Func<T, TU> mapper)
    {
        return result.IsSuccess
            ? Result<TU>.Create(mapper(result.HasValue ? result.Value : default!), result.Messages)
            : Result<TU>.Create(result.Messages);
    }
}