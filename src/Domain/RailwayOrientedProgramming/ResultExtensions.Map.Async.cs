// ReSharper disable InvokeAsExtensionMethod
#if !NET40

namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary> . </summary>
public static partial class ResultExtensions
{
    /// <summary> . </summary>
    public static async Task<Result<TU>> Map<T, TU>(this Result<T> result, Func<T, Task<TU>> mapper)
    {
        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        return Result<TU>.Create(await mapper(result.HasValue ? result.Value : default!), result.Messages);
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> Map<T, TU>(this Task<Result<T>> resultTask, Func<T, TU> mapper)
    {
        var result = await resultTask;

        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        return Result<TU>.Create(mapper(result.HasValue ? result.Value : default!), result.Messages);
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> Map<T, TU>(this Task<Result<T>> resultTask, Func<T, Task<TU>> mapper)
    {
        var result = await resultTask;

        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        return Result<TU>.Create(await mapper(result.HasValue ? result.Value : default!), result.Messages);
    }
}

#endif