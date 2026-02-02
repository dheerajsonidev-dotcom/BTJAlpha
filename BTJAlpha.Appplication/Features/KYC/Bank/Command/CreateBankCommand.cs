//using AutoMapper;
//using BTJAlpha.Application.Interfaces.Persistence;
//using BTJAlpha.Shared.Wrapper;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using BTJAlpha.Domain.Entities.KYC;

//namespace BTJAlpha.Application.Features.KYC.Bank.Command;

//public class CreateBankCommand : IRequest<Result<Guid>>
//{
//    public string BankName { get; set; }
//    public string AccountHolderName { get; set; }
//    public string AccountNumber { get; set; }
//    public string IfscOrSwiftCode { get; set; }
//}

//public class CreateBankCommandHandler
//    : IRequestHandler<CreateBankCommand, Result<Guid>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IMapper _mapper;

//    public CreateBankCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
//    {
//        _unitOfWork = unitOfWork;
//        _mapper = mapper;
//    }

//    public async Task<Result<Guid>> Handle(CreateBankCommand request, CancellationToken ct)
//    {
//        try
//        {
//            var repo = _unitOfWork.Repository<BTJAlpha.Domain.Entities.KYC.Bank>();

//            if (await repo.Entities().AnyAsync(x => x.KycId == request.KycId, ct))
//                return await Result<Guid>.FailAsync("Bank already exists for this KYC.");

//            var bank = _mapper.Map<BTJAlpha.Domain.Entities.KYC.Bank>(request);

//            await repo.AddAsync(bank);
//            await _unitOfWork.SaveAsync(ct);

//            return await Result<Guid>.SuccessAsync(bank.Id, "Bank added successfully.");
//        }
//        catch (Exception ex)
//        {
//            return Result<Guid>.Fail(ex.InnerException?.Message ?? ex.Message);
//        }
//    }
//}
