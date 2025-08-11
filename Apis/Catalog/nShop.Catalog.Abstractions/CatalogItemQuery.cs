namespace nShop.Catalog
{
    public record CatalogItemQuery
    {
        public Guid[] Ids = [];
        public double PriceFrom { get; set; } = double.MinValue;
        public double PriceTo { get; set; } = double.MaxValue;
        public PaginationQuery Pagination { get; set; } = new();
    }
}
