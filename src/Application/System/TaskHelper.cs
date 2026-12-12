namespace SharedKernel.Application.System;

/// <summary>Gets a task that has already completed successfully.</summary>
/// <returns>The successfully completed task.</returns>
public static class TaskHelper
{

#if NET46_OR_GREATER || NET5_OR_GREATER || NETCOREAPP1_0_OR_GREATER || NETSTANDARD2_0_OR_GREATER
    /// <summary>Gets a task that has already completed successfully.</summary>
    /// <returns>The successfully completed task.</returns>
    public static Task CompletedTask => Task.CompletedTask;

    /// <summary> Create a task that will be completed when the time comes. </summary>
    /// <returns></returns>
    public static Task DelayToUtcHour(int hour, int minute, int second, CancellationToken cancellationToken)
    {
        return Task.Delay(DelayCommon(DateTime.UtcNow, hour, minute, second), cancellationToken);
    }

    /// <summary> Create a task that will be completed when the time comes. </summary>
    /// <returns></returns>
    public static Task DelayToHour(int hour, int minute, int second, CancellationToken cancellationToken)
    {
        return Task.Delay(DelayCommon(DateTime.Now, hour, minute, second), cancellationToken);
    }

    /// <summary>
    /// Executes an asynchronous function synchronously.
    /// </summary>
    /// <typeparam name="TResult">The type returned by the asynchronous function.</typeparam>
    /// <param name="func">The asynchronous function to execute.</param>
    /// <returns>The result returned by the asynchronous function.</returns>
    public static TResult RunSync<TResult>(Func<Task<TResult>> func) => Create().StartNew(func).Unwrap().GetAwaiter().GetResult();

    /// <summary>
    /// Executes an asynchronous function synchronously.
    /// </summary>
    /// <param name="func">The asynchronous function to execute.</param>
    public static void RunSync(Func<Task> func) => Create().StartNew(func).Unwrap().GetAwaiter().GetResult();

    /// <summary>
    /// Waits for a task to finish.
    /// </summary>
    /// <typeparam name="TResult">The type returned by the task.</typeparam>
    /// <param name="task">The task to wait for.</param>
    /// <returns>The result returned by the task.</returns>
    public static TResult RunSync<TResult>(Task<TResult> task) => Create().StartNew(async () => await task).Unwrap().GetAwaiter().GetResult();

    /// <summary>
    /// Waits for a task to finish.
    /// </summary>
    /// <param name="task">The task to wait for.</param>
    public static void RunSync(Task task) => Create().StartNew(async () => await task).Unwrap().GetAwaiter().GetResult();

    private static TimeSpan DelayCommon(DateTime dateTime, int hour, int minute = 0, int second = 0)
    {
        var next = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, hour, minute, second, DateTimeKind.Local);

        if (next < dateTime)
            next = next.AddDays(1);

        return next - dateTime;
    }

    private static TaskFactory Create() => new(CancellationToken.None, TaskCreationOptions.None, TaskContinuationOptions.None, TaskScheduler.Default);
#else
    /// <summary>Gets a task that has already completed successfully.</summary>
    /// <returns>The successfully completed task.</returns>
    public static Task CompletedTask => new(() => { });

#endif

}