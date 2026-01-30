using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Payroll
{
    public class Salary : FullAuditableEntity<Guid>
    {
        // Employee reference (NO Employee entity)
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public decimal MonthlyGross { get; set; }

        // Percentages
        public decimal BasicPercent { get; set; } = 50;
        public decimal HRAPercent { get; set; } = 35;
        public decimal DAPercent { get; set; } = 10;
        public decimal EPFPercent { get; set; } = 12;

        public bool IsActive { get; set; } = true;
    }
}
