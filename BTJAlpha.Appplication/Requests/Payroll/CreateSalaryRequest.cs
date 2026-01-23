namespace BTJAlpha.Application.Requests.Payroll
{
    public class CreateSalaryRequest
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public decimal MonthlyGross { get; set; }
    }
}
