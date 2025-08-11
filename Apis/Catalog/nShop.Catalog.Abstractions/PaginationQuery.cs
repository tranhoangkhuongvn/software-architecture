namespace nShop.Catalog
{
    public record PaginationQuery
    {
        int PageSize { get; set; } = 20;
        int Page { get; set; } = 0;
    }
}
