namespace nShop.Catalog.API.AutoMapperProfiles
{
    public class Grpc2Request: Profile
    {
        public Grpc2Request() {
            CreateMap<GrpcCreateCategoryRequest, CreateCategoryRequest>();
            CreateMap<GrpcCreateProductRequest, CreateProductRequest>();
            CreateMap<GrpcUpdateProductRequest, UpdateProductRequest>();
            CreateMap<GrpcPublishProductRequest, PublishProductRequest>();
            CreateMap<GrpcUnpublishProductRequest, UnpublishProductRequest>();

            CreateMap<GrpcFindCategoryByIdRequest , FindCategoryByIdRequest>();
            CreateMap<FindCategoryByIdResponse, GrpcFindCategoryByIdResponse>();

            CreateMap<GrpcAddVariantRequest, AddVariantRequest>();
            CreateMap<GrpcDimensionValue, AddVariantDimensionValue>();
            CreateMap<GrpcUpdateVariantRequest, UpdateVariantRequest>();
            CreateMap<GrpcUpdateVariantPriceRequest, UpdateVariantPriceRequest>();
        }
    }
}
