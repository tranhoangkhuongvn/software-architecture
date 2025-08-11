namespace nShop.Inventory.API.AutoMapperProfiles;
public class Grpc2Request: Profile
{
    public Grpc2Request() {
        CreateMap<GrpcAddress, Address>();
        CreateMap<GrpcOpenWarehouseRequest, Warehouse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.CreateVersion7()))
            .ForMember(dest => dest.IsClosed, opt => opt.MapFrom(src => false));

        CreateMap<GrpcCreateReceiptNoteRequest, CreateReceiptNoteRequest>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.CreateVersion7()))
            .ForMember(dest => dest.State, opt => opt.MapFrom(src => ReceiptNoteStates.Draft));

        CreateMap<GrpcReceiptNoteItem, ReceiptNoteItem>()
            .ForMember(dest => dest.ReceiptNoteId, opt => opt.MapFrom(src => Guid.CreateVersion7()))
            .ForMember(dest => dest.QuantityLeft, opt => opt.MapFrom(src => src.Quantity));

        CreateMap<GrpcCreateDeliveryNoteRequest, CreateDeliveryNoteRequest>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.CreateVersion7()))
           .ForMember(dest => dest.OrderId, opt => opt.MapFrom((src) => string.IsNullOrEmpty(src.OrderId) ? (Guid?)null : Guid.Parse(src.OrderId)))
           .ForMember(dest => dest.State, opt => opt.MapFrom(src => DeliveryNoteStates.Draft));
        CreateMap<GrpcDeliveryNoteItem, DeliveryNoteItem>();

        CreateMap<GrpcGetGoodsQuantityRequest, GetGoodsQuantityRequest>()
            .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => Guid.Empty))
            .ForMember(d => d.GoodsIds, e => e.MapFrom((gr, r) => gr.GoodsIds.Select(s => Guid.Parse(s))));

        CreateMap<GrpcGetGoodsQuantityInWarehouseRequest, GetGoodsQuantityRequest>()
            .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => Guid.Parse(src.WarehouseId)))
            .ForMember(d => d.GoodsIds, e => e.MapFrom((gr, r) => gr.GoodsIds.Select(s => Guid.Parse(s))));
    }
}
