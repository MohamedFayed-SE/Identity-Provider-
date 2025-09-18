namespace Identity.Provider.Core.Common
{
    public class Entity<TId> : IEntity<TId>
    {
        public TId Id { get; set; }
    }
}
