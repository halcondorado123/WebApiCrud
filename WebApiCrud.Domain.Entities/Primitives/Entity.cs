namespace WebApiCrud.Domain.Entities.Primitives
{
    public abstract class Entity<TKey>
    {
        public TKey Id { get; set; }
    }
}
