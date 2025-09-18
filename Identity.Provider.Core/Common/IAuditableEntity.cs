namespace Identity.Provider.Core.Common
{
    public interface IAuditableEntity<TUserLogId>
    {
        public DateTime? CreatedAt { get; set; }
        public TUserLogId? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public TUserLogId? UpdatedBy { get; set; }
    }
}
