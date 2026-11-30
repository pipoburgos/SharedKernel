namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary> Para incorporar validaciones a una cadena de resultados. </summary>
public static partial class ResultExtensions
{
    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> EnsureAsync<T>(this Result<T> result, Func<T, Result<T>> validation)
    {
        if (result.IsFailure)
            return result;

        return result.Bind(validation);
    }

    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> EnsureAsync<T>(this Result<T> result, Func<T, bool> predicate, Func<IEnumerable<IResultMessage>> errorsFunc)
    {
        if (result.IsFailure || predicate(result.Value))
            return result;

        return Result<T>.Create([.. result.Messages, .. errorsFunc()]);
    }

    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> EnsureAsync<T>(this Result<T> result, Func<T, bool> predicate, IResultMessage message)
    {
        if (result.IsFailure || predicate(result.Value))
            return result;

        return Result<T>.Create([.. result.Messages, message]);
    }

    ///// <summary> Incorpora una validación acumulando todos sus mensajes. </summary>
    //public static async Result<T> EnsureAppendAsync<T>(
    //    this Result<T> result,
    //    Func<T, Task<Result<Unit>>> validation)
    //{
    //    if (!result.HasValue)
    //        return result;

    //    var validationResult = await validation(result.Value);

    //    var messages = result.Messages.Concat(validationResult.Messages);

    //    return validationResult.HasErrors
    //        ? Result<T>.Create(messages)
    //        : Result<T>.Create(result.Value, messages);
    //}

    /// <summary> Incorpora una validación acumulando sus mensajes. </summary>
    public static Result<T> EnsureAppendAsync<T>(
        this Result<T> result,
        Func<T, bool> predicate,
        Func<IEnumerable<IResultMessage>> messagesFunc)
    {
        if (!result.HasValue || predicate(result.Value))
            return result;

        var messages = result.Messages.Concat(messagesFunc());

        var resultMessages = messages.ToList();
        return resultMessages.Any(x => x.IsError)
            ? Result<T>.Create(resultMessages)
            : Result<T>.Create(result.Value, resultMessages);
    }

    /// <summary> Incorpora una validación acumulando un mensaje. </summary>
    public static Result<T> EnsureAppendAsync<T>(
        this Result<T> result,
        Func<T, bool> predicate,
        IResultMessage message)
    {
        if (!result.HasValue || predicate(result.Value))
            return result;

        var messages = result.Messages.ToList();
        messages.Add(message);

        var resultMessages = messages.ToList();
        return resultMessages.Any(x => x.IsError)
            ? Result<T>.Create(resultMessages)
            : Result<T>.Create(result.Value, resultMessages);
    }
}