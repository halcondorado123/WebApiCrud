using AutoMapper;
using WebApiCrud.Application.DTO.DTO;
using WebApiCrud.Application.DTO.ViewModel;
using WebApiCrud.Domain.Entities.Models;

public class MappingsProfile : Profile
{
    public MappingsProfile()
    {
        // Create
        CreateMap<CreateProductDTO, ProductDetailME>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Subtotal, opt => opt.Ignore())
            .ForMember(d => d.Tax, opt => opt.Ignore())
            .ForMember(d => d.Total, opt => opt.Ignore());

        // Update
        CreateMap<UpdateProductDTO, ProductDetailME>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Subtotal, opt => opt.Ignore())
            .ForMember(d => d.Tax, opt => opt.Ignore())
            .ForMember(d => d.Total, opt => opt.Ignore());

        // Response
        CreateMap<ProductDetailME, ResponseProductDetailVM>();
    }
}
