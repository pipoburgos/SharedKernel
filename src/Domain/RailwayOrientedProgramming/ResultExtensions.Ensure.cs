namespace SharedKernel.Domain.RailwayOrientedProgramming;

/// <summary> Para incorporar validaciones a una cadena de resultados. </summary>
public static partial class ResultExtensions
{
    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> Ensure<T>(this Result<T> result, Func<T, Result<T>> predicate)
    {
        if (result.IsFailure)
            return result;

        return result.Bind(predicate);
    }

    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, Func<T, IResultMessage> errorFunc)
    {
        if (result.IsFailure || predicate(result.Value))
            return result;

        return Result<T>.Create([.. result.Messages, errorFunc(result.Value)]);
    }

    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, Func<IResultMessage> errorFunc)
    {
        if (result.IsFailure || predicate(result.Value))
            return result;

        return Result<T>.Create([.. result.Messages, errorFunc()]);
    }

    /// <summary> Incorpora una validación. Detiene la cadena si ya hay errores. </summary>
    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, IResultMessage message)
    {
        if (result.IsFailure || predicate(result.Value))
            return result;

        return Result<T>.Create([.. result.Messages, message]);
    }

    /// <summary> Incorpora una validación acumulando todos sus mensajes. </summary>
    public static Result<T> EnsureAppend<T>(this Result<T> result, Func<T, Result<Unit>> validation)
    {
        if (!result.HasValue)
            return result;

        var validationResult = validation(result.Value);

        var messages = result.Messages.Concat(validationResult.Messages);


        return validationResult.HasValue
            ? Result<T>.Create(result.Value, messages)
            : Result<T>.Create(messages);
    }

    /// <summary> Incorpora una validación acumulando sus mensajes. </summary>
    public static Result<T> EnsureAppend<T>(this Result<T> result, Func<T, bool> predicate, Func<IResultMessage> messageFunc)
    {
        if (!result.HasValue || predicate(result.Value))
            return result;

        var messages = result.Messages.ToList();
        messages.Add(messageFunc());

        var resultMessages = messages.ToList();
        return resultMessages.Any(x => x.IsError)
            ? Result<T>.Create(resultMessages)
            : Result<T>.Create(result.Value, resultMessages);
    }

    /// <summary> Incorpora una validación acumulando un mensaje. </summary>
    public static Result<T> EnsureAppend<T>(this Result<T> result, Func<T, bool> predicate, IResultMessage message)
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