#if !NET40

namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary> . </summary>
public static partial class ResultExtensions
{
    /// <summary> . </summary>
    public static async Task<Result<TU>> Bind<T, TU>(this Task<Result<T>> resultTask, Func<T, Task<Result<TU>>> predicate)
    {
        var result = await resultTask;

        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        var result2 = await predicate(result.HasValue ? result.Value : default!);

        var messages = result.Messages.Concat(result2.Messages);

        if (result2.HasValue)
            return Result<TU>.Create(result2.Value, messages);

        return Result<TU>.Create(messages);
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> Bind<T, TU>(this Task<Result<T>> resultTask, Func<T, Result<TU>> predicate)
    {
        var result = await resultTask;

        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        var result2 = predicate(result.HasValue ? result.Value : default!);

        var messages = result.Messages.Concat(result2.Messages);

        if (result2.HasValue)
            return Result<TU>.Create(result2.Value, messages);

        return Result<TU>.Create(messages);
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> Bind<T, TU>(this Result<T> result, Func<T, Task<TU>> predicate)
    {
        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        var result2 = await predicate(result.HasValue ? result.Value : default!);

        return Result<TU>.Create(result2, result.Messages);
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> Bind<T, TU>(this Result<T> result, Func<T, Task<Result<TU>>> predicate)
    {
        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        var result2 = await predicate(result.HasValue ? result.Value : default!);

        var messages = result.Messages.Concat(result2.Messages);

        if (result2.HasValue)
            return Result<TU>.Create(result2.Value, messages);

        return Result<TU>.Create(messages);
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> TryBind<T, TU>(this Result<T> result, Func<T, Task<TU>> predicate,
        Func<Exception, Result<TU>>? capture = default, Func<Task>? finallyFunc = default)
    {
        if (!result.IsSuccess)
            return Result<TU>.Create(result.Messages);

        Result<TU> resultError;
        try
        {
            return await predicate(result.Value);
        }
        catch (Exception ex)
        {
            resultError = capture?.Invoke(ex) ?? Result<TU>.Create([Error.Create(ex.Message)]);
        }
        finally
        {
            await finallyFunc?.Invoke()!;
        }

        return resultError;
    }

    /// <summary> . </summary>
    public static async Task<Result<TU>> TryBind<T, TU, TException>(this Result<T> result, Func<T, Task<TU>> predicate,
        Func<TException, Result<TU>> captureCustom, Func<Exception, Result<TU>>? capture = default,
        Func<Task>? finallyFunc = default) where TException : Exception
    {
        if (!result.IsSuccess)
            return Result<TU>.Create(result.Messages);

        Result<TU> resultError;
        try
        {
            return await predicate(result.Value);
        }
        catch (TException e)
        {
            resultError = captureCustom(e);
        }
        catch (Exception ex)
        {
            resultError = capture?.Invoke(ex) ?? Result<TU>.Create([Error.Create(ex.Message)]);
        }
        finally
        {
            await finallyFunc?.Invoke()!;
        }

        return resultError;
    }
}

#endif