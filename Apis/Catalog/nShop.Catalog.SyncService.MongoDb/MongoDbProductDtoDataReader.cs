//namespace nShop.Catalog.SyncService.MongoDb;
//internal class MongoDbProductDtoDataReader : MongoDbReadModelSyncDataReader<ProductDto>
//{
//    private readonly IMongoCollection<ProductVariantDto> variantCollection;

//    public MongoDbProductDtoDataReader(IMongoClient mongoDbClient, ILogger<MongoDbReadModelSyncDataReader<ProductDto>> logger) : base(mongoDbClient, logger)
//    {
//        this.variantCollection = mongoDbClient.GetDatabase("Catalog").GetCollection<ProductVariantDto>("ProductVariantDto");
//    }

//    override public async Task<ProductDto?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
//    {
//        var p = await base.FindByIdAsync(id, cancellationToken);

//        if (p != null)
//        {
//            logger.LogInformation("Loading variants by product: {id}", id);

//            var variants = await variantCollection.FindAsync(v => v.ProductId == id, cancellationToken: cancellationToken);
//            p.Variants = await variants.ToListAsync(cancellationToken);
//        }

//        return p;
//    }            
//}

