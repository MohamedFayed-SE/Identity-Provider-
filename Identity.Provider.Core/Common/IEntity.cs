namespace Identity.Provider.Core.Common
{
    public interface IEntity<TId>
    {
        public TId Id { get; set; }
    }
}
