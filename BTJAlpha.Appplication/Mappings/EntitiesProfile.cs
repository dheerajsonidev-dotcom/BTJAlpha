using AutoMapper;
using BTJAAlpha.Application.Responses.Invoice;
using BTJAAlpha.Application.Responses.Project;
using BTJAlpha.Application.Features.KYCs.Command;
using BTJAlpha.Application.Features.Meetings.Command.Create;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Application.Requests.Invoice;
using BTJAlpha.Application.Requests.Invoice.InvoiceItem;
using BTJAlpha.Application.Requests.Kyc;
using BTJAlpha.Application.Requests.Kyc.Bank;
using BTJAlpha.Application.Requests.Leads;
using BTJAlpha.Application.Requests.Meeting;
using BTJAlpha.Application.Requests.Payroll;
using BTJAlpha.Application.Requests.Project;
using BTJAlpha.Application.Requests.Registrations;
using BTJAlpha.Application.Responses.Clients;
using BTJAlpha.Application.Responses.Clients.Address;
using BTJAlpha.Application.Responses.Invoice.InvoiceItem;
using BTJAlpha.Application.Responses.Kyc;
using BTJAlpha.Application.Responses.Kyc.Bank;
using BTJAlpha.Application.Responses.Leads;
using BTJAlpha.Application.Responses.Meetings;
using BTJAlpha.Application.Responses.Payroll;
using BTJAlpha.Application.Responses.Registrations;
using BTJAlpha.Application.Responses.Users;
using BTJAlpha.Appplication.Features.Clients.Command.Create;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Domain.Entities.KYCs;
using BTJAlpha.Domain.Entities.Leads;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Domain.Entities.Payroll;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Domain.Entities.Registrations;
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

        CreateMap<PaginatedResult<Project>, PaginatedResult<ProjectResponse>>();
        #endregion

        #region Client

        // ================= CREATE =================

        CreateMap<CreateClientCommand, Client>()
            .ForMember(d => d.KycId, opt => opt.Ignore())
            .ForMember(d => d.Address, opt => opt.MapFrom(s => s.Address))
            .ForMember(d => d.Kyc, opt => opt.MapFrom(s => s.Kyc));

        CreateMap<CreateAddressRequest, Address>()
            .ForMember(d => d.Id, opt => opt.Ignore());

        CreateMap<CreateKycRequest, KYC>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Bank, opt => opt.MapFrom(s => s.Bank));

        CreateMap<CreateBankRequest, Bank>()
            .ForMember(d => d.Id, opt => opt.Ignore());


        // ================= UPDATE =================

        CreateMap<UpdateClientRequest, Client>()
            .ForMember(d => d.KycId, opt => opt.Ignore())
            .ForMember(d => d.Address, opt =>
            {
                opt.Condition(src => src.Address != null); // Prevent null overwrite
                opt.MapFrom(src => src.Address);
            })
            .ForMember(d => d.Kyc, opt =>
            {
                opt.Condition(src => src.Kyc != null); // Prevent null overwrite
                opt.MapFrom(src => src.Kyc);
            });

        CreateMap<UpdateAddressRequest, Address>()
            .ForMember(d => d.Id, opt => opt.Ignore());

        CreateMap<UpdateKycRequest, KYC>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Bank, opt =>
            {
                opt.Condition(src => src.Bank != null);
                opt.MapFrom(src => src.Bank);
            });

        CreateMap<UpdateBankRequest, Bank>()
            .ForMember(d => d.Id, opt => opt.Ignore());


        // ================= RESPONSE =================

        CreateMap<Client, ClientResponse>();
        CreateMap<Address, AddressResponse>();

        CreateMap<PaginatedResult<Client>, PaginatedResult<ClientResponse>>();
        CreateMap<PaginatedResult<Address>, PaginatedResult<AddressResponse>>();

        #endregion


        #region Invoice
        // Creation
        CreateMap<CreateInvoiceRequest, Invoice>()
            .ForMember(dest => dest.InvoiceItems, opt => opt.MapFrom(src => src.InvoiceItems));
        CreateMap<InvoiceItemRequest, InvoiceItem>();

        // Update
        CreateMap<UpdateInvoiceRequest, Invoice>()
            .ForMember(dest => dest.InvoiceItems, opt => opt.Ignore()) // Handled manually by sync logic
            .ForMember(dest => dest.InvoiceNumber, opt => opt.Ignore()); // Prevent changing INV number


        CreateMap<Invoice, InvoiceResponse>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
            .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name));
        CreateMap<PaginatedResult<Invoice>, PaginatedResult<InvoiceResponse>>();

        CreateMap<InvoiceItemRequest, InvoiceItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(d => d.InvoiceId, o => o.Ignore());
        //by madhur start
        CreateMap<UpdateInvoiceItemRequest, InvoiceItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        //by madhur end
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


        CreateMap<PaginatedResult<Meeting>, PaginatedResult<MeetingResponse>>();
        #endregion

        #region Lead

        // Create
        CreateMap<CreateLeadRequest, Lead>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore());
        // Status is controlled by backend (New by default)

        // Update
        CreateMap<UpdateLeadRequest, Lead>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore());

        // Entity → Response
        CreateMap<Lead, LeadResponse>()
        .ForMember(dest => dest.Status,
        opt => opt.MapFrom(src => src.Status.ToString()));
        
        // Pagination
        CreateMap<PaginatedResult<Lead>, PaginatedResult<LeadResponse>>();

        #endregion

        #region Registration

        // Create
        CreateMap<CreateTraineeRegistrationRequest, TraineeRegistration>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RemainingFee, opt => opt.Ignore())
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedOn, opt => opt.Ignore());

        // Update
        CreateMap<UpdateTraineeRegistrationRequest, TraineeRegistration>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RemainingFee, opt => opt.Ignore())
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedOn, opt => opt.Ignore());

        // Entity → Response
        CreateMap<TraineeRegistration, TraineeRegistrationResponse>()
            .ForMember(dest => dest.RemainingFee,
                opt => opt.MapFrom(src => src.TotalFee - src.PaidFee));

        // Pagination
        CreateMap<
            PaginatedResult<TraineeRegistration>,
            PaginatedResult<TraineeRegistrationResponse>>();

        #endregion

        #region Salary

        // Create Salary
        CreateMap<CreateSalaryRequest, Salary>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());

        // Entity → Response
        CreateMap<Salary, SalaryResponse>();

        // Pagination
        CreateMap<PaginatedResult<Salary>, PaginatedResult<SalaryResponse>>();

        #endregion

        #region SalarySlip

        // Entity → Response
        CreateMap<SalarySlip, SalarySlipResponse>()
            .ForMember(dest => dest.MonthYear,
                opt => opt.MapFrom(src => $"{src.Month}/{src.Year}"));

        // Pagination
        CreateMap<PaginatedResult<SalarySlip>, PaginatedResult<SalarySlipResponse>>();

        #endregion

        #region KYC

        // =====================================================
        // KYC — COMMAND → ENTITY (WRITE)
        // =====================================================

        CreateMap<CreateKycCommand, KYC>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.KycStatus, o => o.Ignore())
            .ForMember(d => d.Bank, o => o.MapFrom(s => s.Bank));

        CreateMap<UpdateKycCommand, KYC>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.KycStatus, o => o.Ignore())
            .ForMember(d => d.Bank, o => o.MapFrom(s => s.Bank));

        CreateMap<CreateBankRequest, Bank>()
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<UpdateBankRequest, Bank>()
            .ForMember(d => d.Id, o => o.Ignore());

        // =====================================================
        // KYC — ENTITY → RESPONSE (READ)
        // =====================================================

        CreateMap<KYC, KycResponse>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Notes, o => o.MapFrom(s => s.Notes))
            .ForMember(d => d.Bank, o => o.MapFrom(s => s.Bank));

        CreateMap<Bank, BankResponse>();

        // =====================================================
        // PAGINATION MAPPING (CRITICAL FIX)
        // =====================================================

        CreateMap<
            PaginatedResult<KYC>,
            PaginatedResult<KycResponse>
        >();

        #endregion

    }
}
