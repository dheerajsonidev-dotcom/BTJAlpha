namespace BTJAlpha.Domain.Entities.BaseEntity
{
    public interface IAuditableEntity<TId> : IAuditableEntity, IEntity<TId>
    {
    }

    public interface IAuditableEntity 
    {
        string CreatedBy { get; set; }

        DateTime CreatedOn { get; set; }

        string? LastModifiedBy { get; set; }

        DateTime? LastModifiedOn { get; set; }
    }
}
