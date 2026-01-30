namespace BTJAlpha.Application.Requests.Payroll
{
    public class GenerateSalarySlipRequest
    {
        public Guid EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
