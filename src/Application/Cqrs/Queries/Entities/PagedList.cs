using SharedKernel.Application.Cqrs.Queries.Contracts;

namespace SharedKernel.Application.Cqrs.Queries.Entities;

/// <summary> Represents a paged result. </summary>
/// <typeparam name="T">The type of items in the page.</typeparam>
public class PagedList<T> : IPagedList<T>
{
    /// <summary> Initializes a paged result. </summary>
    /// <param name="totalRecordsFiltered">The number of records after filtering.</param>
    /// <param name="items">The items included in the page.</param>
    public PagedList(int totalRecordsFiltered, IEnumerable<T> items)
    {
        TotalRecords = totalRecordsFiltered;
        TotalRecordsFiltered = totalRecordsFiltered;
        Items = items;
    }

    /// <summary> Creates an empty paged result. </summary>
    /// <returns>An empty paged result.</returns>
    public static PagedList<T> Empty() => Instance;

    /// <summary> Total records before filtered. </summary>
    public int TotalRecords { get; }

    /// <summary> Total records after filtered. </summary>
    public int TotalRecordsFiltered { get; }

    /// <summary> Paged items. </summary>
    public IEnumerable<T> Items { get; }

    private static PagedList<T> Instance => new(0, []);
}