using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Payroll;
using BTJAlpha.Domain.Entities.Payroll;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Payroll.Commands.Create
{
    public class CreateSalaryCommand : IRequest<Result<Guid>>
    {
        public CreateSalaryRequest Request { get; set; }
    }

    public class CreateSalaryCommandHandler
        : IRequestHandler<CreateSalaryCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateSalaryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateSalaryCommand command,
            CancellationToken ct)
        {
            var salary = new Salary
            {
                EmployeeId = command.Request.EmployeeId,
                EmployeeCode = command.Request.EmployeeCode,
                EmployeeName = command.Request.EmployeeName,
                MonthlyGross = command.Request.MonthlyGross
            };

            await _unitOfWork.Repository<Salary>().AddAsync(salary, ct);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                salary.Id,
                "Salary created successfully");
        }
    }
}
