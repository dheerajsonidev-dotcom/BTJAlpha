using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Payroll;
using BTJAlpha.Domain.Entities.Payroll;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Payroll.Commands.GenerateSlip
{
    public class GenerateSalarySlipCommand
        : IRequest<Result<Guid>>
    {
        public GenerateSalarySlipRequest Request { get; set; }
    }

    public class GenerateSalarySlipCommandHandler
        : IRequestHandler<GenerateSalarySlipCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GenerateSalarySlipCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            GenerateSalarySlipCommand command,
            CancellationToken ct)
        {
            var salary = await _unitOfWork.Repository<Salary>()
                .Entities()
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == command.Request.EmployeeId && x.IsActive);

            if (salary == null)
                return Result<Guid>.Fail("Salary not configured");

            var slip = new SalarySlip
            {
                SalaryId = salary.Id,
                EmployeeId = salary.EmployeeId,
                EmployeeCode = salary.EmployeeCode,
                EmployeeName = salary.EmployeeName,
                Month = command.Request.Month,
                Year = command.Request.Year,

                GrossSalary = salary.MonthlyGross,
                BasicSalary = salary.MonthlyGross * salary.BasicPercent / 100,
                HRA = salary.MonthlyGross * salary.HRAPercent / 100,
                DA = salary.MonthlyGross * salary.DAPercent / 100,
                EPF = salary.MonthlyGross * salary.EPFPercent / 100
            };

            slip.NetSalary = slip.GrossSalary - slip.EPF;

            await _unitOfWork.Repository<SalarySlip>().AddAsync(slip, ct);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                slip.Id,
                "Salary slip generated successfully");
        }
    }
}
