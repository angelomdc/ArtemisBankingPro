namespace ABP.Application.DTOs;

public class PagedResult<T>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalRecords { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling((double)TotalRecords / PageSize);

    public IReadOnlyList<T> Data { get; set; }
        = new List<T>();
}
