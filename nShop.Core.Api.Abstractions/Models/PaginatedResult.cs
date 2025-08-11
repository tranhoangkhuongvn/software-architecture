namespace nShop.Core.Api.Abstractions.Models
{
    public class PaginatedResult<T>(int page, int pageSize, long totalCount, IEnumerable<T> result, IEnumerable<ResultError>? errors = default) where T : class
    {
        public int Page { get; set; } = page;
        public int PageSize { get; set; } = pageSize;
        public long TotalCount { get; set; } = totalCount;
        public IEnumerable<T> Result { get; set; } = result;
        public IEnumerable<ResultError> Errors { get; set; } = errors ?? [];
        public bool IsSuccess => !Errors.Any();
        public bool IsError => Errors.Any();
    }
}
