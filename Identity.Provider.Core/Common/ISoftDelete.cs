namespace Identity.Provider.Core.Common
{
    public interface ISoftDelete<TUserLogId>
    {
        public DateTime? DeletedAt { get; set; }
        public TUserLogId? DeletedBy { get; set; }

    }
}
