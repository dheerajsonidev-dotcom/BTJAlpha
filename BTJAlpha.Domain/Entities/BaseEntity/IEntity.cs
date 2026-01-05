namespace Zenvy.Domain.Entities.BaseEntity
{
    public interface IEntity<TId> 
    {
        public TId Id { get; set; }
    }
}
