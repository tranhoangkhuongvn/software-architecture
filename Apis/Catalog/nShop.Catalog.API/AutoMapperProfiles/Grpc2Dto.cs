namespace nShop.Catalog.API.AutoMapperProfiles
{
    public class Grpc2Dto: Profile
    {
        public Grpc2Dto()
        {
            //CreateMap<CreateCategoryRequest, CategoryDto>();
            //CreateMap<UpdateCategoryRequest, CategoryDto>();
            //CreateMap<GrpcCategory, CategoryDto>();

            CreateMap<GrpcVariationDimension, VariationDimensionDto>();
            CreateMap<VariationDimensionDto, GrpcVariationDimension>();

            CreateMap<GrpcProduct, ProductDto>();
            CreateMap<ProductDto, GrpcProduct>();

            CreateMap<GrpcVariant, ProductVariantDto>();
            CreateMap<ProductVariantDto, GrpcVariant>();
           
            CreateMap<GrpcDimensionValue, ProductVariantValueDto>();
            CreateMap<ProductVariantValueDto, GrpcDimensionValue>();
           
        }
    }
}
