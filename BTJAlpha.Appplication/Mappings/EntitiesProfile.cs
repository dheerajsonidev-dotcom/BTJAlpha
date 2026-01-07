using AutoMapper;

using BTJAlpha.Application.Responses.Users;
using BTJAlpha.Appplication.Features.Client.Command.Update;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Domain.Entities.Products;
using BTJAlpha.Shared.Wrapper;
using System.Net;

namespace BTJAlpha.Application.Mappings;

public class EntitiesProfile : Profile
{
    public EntitiesProfile()
    {
        #region User
        CreateMap<ApplicationUser, UserResponse>();
        CreateMap<PaginatedResult<ApplicationUser>, PaginatedResult<UserResponse>>();
        #endregion


        #region Project
        CreateMap<CreateProjectCommand, Project>();
        CreateMap<Project, ProjectResponse>();
        CreateMap<PaginatedResult<Project>, PaginatedResult<ProjectResponse>>();
        #endregion
        #region Client
        CreateMap<CreateClientCommand, Product>()
            .ForMember(d => d.Addresses,
        opt => opt.MapFrom(src => src.Addresses ?? new List<CreateAddressRequest>()));


        CreateMap<UpdateClientCommand, Product>();
        CreateMap<Client, ClientResponse>();
        CreateMap<PaginatedResult<Client>, PaginatedResult<ClientResponse>>();

        CreateMap<CreateAddressRequest, Address>();
        CreateMap<UpdateAddressRequest, Address>();
        CreateMap<Address, AddressResponse>();
        CreateMap<PaginatedVariantResult<Address>, PaginatedResult<AddressResponse>>();
        #endregion
        #region Invoice
        CreateMap<CreateInvoiceCommand, Product>()
            .ForMember(d => d.InvoiceItems,
        opt => opt.MapFrom(src => src.InvoiceItems ?? new List<CreateInvocieItemRequest>()));


        CreateMap<UpdateClientCommand, Invoice>();
        CreateMap<invoice, InvoiceResponse>();
        CreateMap<PaginatedResult<Client>, PaginatedResult<InvoiceResponse>>();

        CreateMap<CreateInvoiceItemRequest, InvoiceItem>();
        CreateMap<UpdateInvoiceItemRequest, InvoiceItem
        CreateMap<InvoiceItem, InvoiceItemResponse>();
        CreateMap<PaginatedVariantResult<InvoiceItem>, PaginatedResult<InvoiceItemResponse>>();
        #endregion
    }

    private void CreateMap<T1, T2>()
    {
        throw new NotImplementedException();
    }
}
