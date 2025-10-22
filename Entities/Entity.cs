namespace identity_service.Entities
{
    public abstract class Entity<TID>
    {
        public TID Id { get; init; }
        protected Entity(TID id)
        {
            Id = id;
        }
    }
}
