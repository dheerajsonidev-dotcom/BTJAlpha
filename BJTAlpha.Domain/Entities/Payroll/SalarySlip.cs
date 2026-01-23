using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Payroll
{
    public class SalarySlip : FullAuditableEntity<Guid>
    {
        public Guid SalaryId { get; set; }

        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal DA { get; set; }
        public decimal EPF { get; set; }

        public decimal GrossSalary { get; set; }
        public decimal NetSalary { get; set; }
    }
}
