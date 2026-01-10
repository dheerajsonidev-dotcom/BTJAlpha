using AutoMapper;
using BTJAAlpha.Application.Responses.Invoice;
using BTJAlpha.Application.Features.Invoices.Command.Create;
using BTJAlpha.Application.Features.Projects.Command.Create;
using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Application.Requests.Invoice.InvoiceItem;
using BTJAlpha.Application.Responses.Clients;
using BTJAlpha.Application.Responses.Clients.Address;
using BTJAlpha.Application.Responses.Invoice.InvoiceItem;
using BTJAlpha.Application.Responses.Users;
using BTJAlpha.Appplication.Features.Clients.Command.Create;
using BTJAlpha.Appplication.Features.Clients.Command.Update;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Domain.Entities.Invoice;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Shared.Wrapper;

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
        //CreateMap<Project, ProjectResponse>();
        //CreateMap<PaginatedResult<Project>, PaginatedResult<ProjectResponse>>();
        #endregion
        #region Client
        CreateMap<CreateClientCommand, Client>()
            .ForMember(d => d.Address,
        opt => opt.MapFrom(src => src.Addresses));


        CreateMap<UpdateClientCommand, Client>();
        CreateMap<Client, ClientResponse>();
        CreateMap<PaginatedResult<Client>, PaginatedResult<ClientResponse>>();

        CreateMap<CreateAddressRequest, Address>();
        CreateMap<UpdateAddressRequest, Address>();
        CreateMap<Address, AddressResponse>();
        CreateMap<PaginatedResult<Address>, PaginatedResult<AddressResponse>>();
        #endregion
        #region Invoice
        CreateMap<CreateInvoiceCommand, Invoice>()
            .ForMember(d => d.Items,
            opt => opt.MapFrom(s => s.InvoiceItems ?? new List<CreateInvoiceItemRequest>()));


        CreateMap<UpdateClientCommand, Invoice>();
        CreateMap<Invoice, InvoiceResponse>()
            //.ForMember(d => d.ClientName,
            //opt => opt.MapFrom(s => s.Client != null ? s.Client.Name : null))
            .ForMember(d => d.Items,
            opt => opt.MapFrom(s => s.Items));
        CreateMap<PaginatedResult<Invoice>, PaginatedResult<InvoiceResponse>>();

        CreateMap<CreateInvoiceItemRequest, InvoiceItem>();
        CreateMap<UpdateInvoiceItemRequest, InvoiceItem>();
        CreateMap<InvoiceItem, InvoiceItemResponse>();
        CreateMap<PaginatedResult<InvoiceItem>, PaginatedResult<InvoiceItemResponse>>();
        #endregion
    }
}
