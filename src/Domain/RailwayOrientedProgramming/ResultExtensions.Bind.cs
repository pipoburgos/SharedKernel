namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary> Es el operador más importante de ROP. Recibe una función que devuelve otro Result. </summary>
// ReSharper disable once PartialTypeWithSinglePart
public static partial class ResultExtensions
{
    /// <summary>
    /// Executes the next operation if the result is successful,
    /// preserving all messages.
    /// </summary>
    public static Result<TU> Bind<T, TU>(this Result<T> result, Func<T, Result<TU>> predicate)
    {
        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        var next = predicate(result.Value);

        var messages = result.Messages.Concat(next.Messages);

        return next.IsFailure
            ? Result<TU>.Create(messages)
            : Result<TU>.Create(next.Value, messages);
    }

    /// <summary> Es el operador más importante de ROP. Recibe una función que devuelve otro Result. </summary>
    public static Result<TU> TryBind<T, TU>(this Result<T> result, Func<T, TU> predicate,
        Func<Exception, Result<TU>>? capture = default, Action? finallyFunc = default)
    {
        if (result.IsFailure)
            return Result<TU>.Create(result.Messages);

        Result<TU> resultError;
        try
        {
            return predicate(result.Value);
        }
        catch (Exception ex)
        {
            resultError = capture?.Invoke(ex) ?? Result<TU>.Create([Error.Create(ex.Message)]);
        }
        finally
        {
            finallyFunc?.Invoke();
        }

        return resultError;
    }

    /// <summary> Es el operador más importante de ROP. Recibe una función que devuelve otro Result. </summary>
    public static Result<TU> TryBind<T, TU, TException>(this Result<T> result, Func<T, TU> predicate,
        Func<TException, Result<TU>> captureCustom, Func<Exception, Result<TU>>? capture = default,
        Action? finallyFunc = default) where TException : Exception
    {
        if (!result.IsSuccess)
            return Result<TU>.Create(result.Messages);

        Result<TU> resultError;
        try
        {
            return predicate(result.Value);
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
            finallyFunc?.Invoke();
        }

        return resultError;
    }
}
