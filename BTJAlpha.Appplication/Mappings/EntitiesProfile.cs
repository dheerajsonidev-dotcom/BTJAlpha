using AutoMapper;
using Zenvy.Application.Features.Brands.Command.Create;
using Zenvy.Application.Features.Categories.Command.Create;
using Zenvy.Application.Features.Colors.Command.Create;
using Zenvy.Application.Features.Fabrics.Command.Create;
using Zenvy.Application.Features.Products.Command.Create;
using Zenvy.Application.Features.Products.Command.Update;
using Zenvy.Application.Features.Sizes.Command.Create;
using Zenvy.Application.Requests.Products.ProductVariants;
using Zenvy.Application.Responses.Products;
using Zenvy.Application.Responses.Products.Brands;
using Zenvy.Application.Responses.Products.Categories;
using Zenvy.Application.Responses.Products.Colors;
using Zenvy.Application.Responses.Products.Fabric;
using Zenvy.Application.Responses.Products.Size;
using Zenvy.Application.Responses.Users;
using Zenvy.Domain.Entities.Identity;
using Zenvy.Domain.Entities.Products;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Mappings;

public class EntitiesProfile : Profile
{
    public EntitiesProfile()
    {
        #region User
        CreateMap<ApplicationUser, UserResponse>();
        CreateMap<PaginatedResult<ApplicationUser>, PaginatedResult<UserResponse>>();
        #endregion

        #region Brand
        CreateMap<CreateBrandCommand, Brand>();
        CreateMap<Brand, BrandResponse>();
        CreateMap<PaginatedResult<Brand>, PaginatedResult<BrandResponse>>();
        #endregion

        #region Category
        CreateMap<CreateCategoryCommand, Category>();
        CreateMap<Category, CategoryResponse>();
        CreateMap<PaginatedResult<Category>, PaginatedResult<CategoryResponse>>();
        #endregion
        #region Color
        CreateMap<CreateColorCommand, Color>();
        CreateMap<Color, ColorResponse>();
        CreateMap<PaginatedResult<Color>, PaginatedResult<ColorResponse>>();
        #endregion
        #region Size
        CreateMap<CreateSizeCommand, Size>();
        CreateMap<Size, SizeResponse>();
        CreateMap<PaginatedResult<Size>, PaginatedResult<SizeResponse>>();
        #endregion
        #region Fabric
        CreateMap<CreateFabricCommand, Fabric>();
        CreateMap<Fabric, FabricResponse>();
        CreateMap<PaginatedResult<Fabric>, PaginatedResult<FabricResponse>>();
        #endregion
        #region Products
        CreateMap<CreateProductCommand, Product>()
            .ForMember(d => d.Variants,
        opt => opt.MapFrom(src => src.Variants ?? new List<CreateProductVariantRequest>()));
        //CreateMap<CreateProductCommand, Product>()
       //.ForMember(d => d.Product,
       // opt => opt.MapFrom(src => (src.Category.FirstOrDefault()) != null ? (src.Category.FirstOrDefault()).Role.Name : ""));
     CreateMap<Product, ProductResponse>()
    .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
    .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand.Name))
    .ForMember(d => d.FabricName, o => o.MapFrom(s => s.Fabric.Name));


        CreateMap<UpdateProductCommand, Product>();
        CreateMap<Product, ProductResponse>();
        CreateMap<PaginatedResult<Product>, PaginatedResult<ProductResponse>>();

        CreateMap<CreateProductVariantRequest, ProductVariant>();
        CreateMap<UpdateProductVariantRequest, ProductVariant>();
        CreateMap<ProductVariant, ProductVariantResponse>();
        CreateMap<PaginatedVariantResult<ProductVariant>, PaginatedResult<ProductVariantResponse>>();
        #endregion
    }

}
