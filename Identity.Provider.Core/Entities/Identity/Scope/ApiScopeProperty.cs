namespace Identity.Provider.Core.Entities.Identity.Scope
{
    public class ApiScopeProperty : Property
    {
        public int ApiScopeId { get; set; }
        public ApiScope ApiScope { get; set; }
    }
}
