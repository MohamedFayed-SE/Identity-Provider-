namespace Identity.Provider.Core.Common
{
    public class BaseAuditableEntity<TId, TUserLogId> : ISoftDelete<TUserLogId?>, IAuditableEntity<TUserLogId>, IEntity<TId>
    {
        public TId Id { get; set; }
        public DateTime? DeletedAt { get; set; }
        public TUserLogId? DeletedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public TUserLogId? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public TUserLogId? UpdatedBy { get; set; }
      

        protected BaseAuditableEntity()
        {
            HandleGenerateId();
        }

        private void HandleGenerateId()
        {
            if (typeof(TId) == typeof(Guid))
            {
                GetType().GetProperty(nameof(Id)).SetValue(this, Guid.NewGuid());
            }
        }
    }
}
