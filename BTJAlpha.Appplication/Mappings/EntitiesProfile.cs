using AutoMapper;
using BTJAAlpha.Application.Responses.Invoice;
using BTJAAlpha.Application.Responses.Project;
using BTJAlpha.Application.Features.Invoices.Command.Create;
using BTJAlpha.Application.Features.Meetings.Command.Create;
using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Application.Requests.Invoice.InvoiceItem;
using BTJAlpha.Application.Requests.Meeting;
using BTJAlpha.Application.Requests.Project;
using BTJAlpha.Application.Responses.Clients;
using BTJAlpha.Application.Responses.Clients.Address;
using BTJAlpha.Application.Responses.Invoice.InvoiceItem;
using BTJAlpha.Application.Responses.Meetings;
using BTJAlpha.Application.Responses.Users;
using BTJAlpha.Appplication.Features.Clients.Command.Create;
using BTJAlpha.Appplication.Features.Clients.Command.Update;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Shared.Wrapper;

public class EntitiesProfile : Profile
{
    public EntitiesProfile()
    {
        #region User
        CreateMap<ApplicationUser, UserResponse>();
        CreateMap<PaginatedResult<ApplicationUser>, PaginatedResult<UserResponse>>();
        #endregion

        #region Project
        CreateMap<CreateProjectRequest, Project>();
        CreateMap<UpdateProjectRequest, Project>();

        CreateMap<Project, ProjectResponse>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.BillingType, opt => opt.MapFrom(src => src.BillingType.ToString()));
        #endregion

        #region Client
        CreateMap<CreateClientCommand, Client>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Addresses,
                opt => opt.MapFrom(src => src.Address));

        CreateMap<UpdateClientCommand, Client>()
            .ForMember(d => d.Addresses, opt => opt.Ignore());

        CreateMap<Client, ClientResponse>();
        CreateMap<PaginatedResult<Client>, PaginatedResult<ClientResponse>>();

        CreateMap<CreateAddressRequest, Address>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.ClientId, opt => opt.Ignore());

        CreateMap<UpdateAddressRequest, Address>();

        CreateMap<Address, AddressResponse>();
        CreateMap<PaginatedResult<Address>, PaginatedResult<AddressResponse>>();

        #endregion

        #region Invoice
        CreateMap<CreateInvoiceCommand, Invoice>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Items,
                opt => opt.MapFrom(s => s.InvoiceItems ?? new List<CreateInvoiceItemRequest>()));

        CreateMap<Invoice, InvoiceResponse>()
            .ForMember(d => d.Items,
                opt => opt.MapFrom(s => s.Items));

        CreateMap<PaginatedResult<Invoice>, PaginatedResult<InvoiceResponse>>();

        CreateMap<CreateInvoiceItemRequest, InvoiceItem>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.InvoiceId, opt => opt.Ignore());

        CreateMap<UpdateInvoiceItemRequest, InvoiceItem>();

        CreateMap<InvoiceItem, InvoiceItemResponse>();
        CreateMap<PaginatedResult<InvoiceItem>, PaginatedResult<InvoiceItemResponse>>();
        #endregion

        #region Meeting
        CreateMap<CreateMeetingCommand, Meeting>();
        CreateMap<CreateMeetingCommand, Project>();
        CreateMap<CreateMeetingRequest, Meeting>()
            .ForMember(dest => dest.MeetingSummary, opt => opt.MapFrom(src => src.MeetingSummary))
            .ForMember(dest => dest.RequiresFollowUp, opt => opt.MapFrom(src => src.RequiresFollowUp))
            .ForMember(dest => dest.SuggestedFollowUpDate, opt => opt.MapFrom(src => src.SuggestedFollowUpDate));
        CreateMap<UpdateMeetingRequest, Meeting>()
     .ForMember(dest => dest.Id, opt => opt.Ignore());


        CreateMap<Meeting, MeetingResponse>()
    .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client != null ? src.Client.Name : string.Empty))
    .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project != null ? src.Project.Name : string.Empty))
    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        #endregion
    }
}
