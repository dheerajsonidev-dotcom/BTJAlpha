using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;

namespace BTJAlpha.Domain.Entities.Registrations
{
    public class TraineeRegistration : FullAuditableEntity<Guid>
    {
        public string StudentName { get; set; }
        public string CollegeName { get; set; }
        public string Stream { get; set; }
        public string Course { get; set; }          
        public string Notes { get; set; }
        public int PassingYear { get; set; }

        public decimal TotalFee { get; set; }
        public decimal PaidFee { get; set; }
        public decimal RemainingFee => TotalFee - PaidFee;
        public Guid? AddressId { get; set; }         // ✅ FK
        public Address Address { get; set; }        // ✅ Navigation
    }
}
