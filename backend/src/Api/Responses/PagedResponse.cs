namespace JiuJitsuAcademyMembershipApp.Api.Responses;

public class PagedResponse<T>
{
    public required IReadOnlyCollection<T> Data { get; init; }

    public required PaginationMetadata Meta { get; init; }
}

public class PaginationMetadata
{
    public required int Page { get; init; }

    public required int PageSize { get; init; }

    public required int Total { get; init; }
}
