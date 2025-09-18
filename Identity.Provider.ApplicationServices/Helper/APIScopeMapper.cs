using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.Core.Entities.Identity.Scope;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;


namespace Identity.Provider.ApplicationServices.Helper
{
    public static class APIScopeMapper
    {
        public static ApiScope? ToEntity(this APiScopeDto model)
        {
            return model == null ? null :
                new ApiScope
                {
                    Id = model.Id.Value,

                    Name = model.Name,
                    DisplayName = model.DisplayName,
                    Description = model.Description,
                    ScopeClaims = model.ScopeClaims?.Select(c => new ScopeClaim
                    {
                        ApiScopeId = model.Id.Value,
                        Type = c,
                    }).ToList() ?? new List<ScopeClaim>(),
                    ApiScopeProperties = GetAPIScopeProperties(model),

                };
        }
        public static APiScopeDto? ToScopeDto(this ApiScope model)
        {
            return model == null ? null :
                new APiScopeDto
                {
                    Id = model.Id,
                    Name = model.Name,
                    DisplayName = model.DisplayName,
                    Description = model.Description,
                    // ShowInDiscoveryDocument = true, // if this scope will appear when call /.well-known/openid-configuration end point
                    ScopeClaims = model.ScopeClaims?.Select(s => s.Type).ToList() ?? new List<string>(),
                    Coniguration = GetScopeConfigurations(model),
                };
        }
        #region Private Methods

        private static List<ApiScopeProperty> GetAPIScopeProperties(APiScopeDto model)
        {
            var result = new List<ApiScopeProperty>();
            if (model.Coniguration.TwoFactorEnabled)
            {
                result.Add(new ApiScopeProperty()
                {
                    ApiScopeId = model.Id.Value,
                    Key = StringConstants.ScopesProperties.TwoFactorAuthType,
                    Value = Enum.GetName(typeof(TwoFactorAuthType), model.Coniguration.twoFactorAuthType)
                });
            }
            if (model.Coniguration.AccessLifeTimeTokenInMinuts.HasValue &&
                model.Coniguration.AccessLifeTimeTokenInMinuts.Value > 0)
                result.Add(new ApiScopeProperty()
                {
                    ApiScopeId = model.Id.Value,
                    Key = StringConstants.ScopesProperties.TokenExpirationTime,
                    Value = model.Coniguration.AccessLifeTimeTokenInMinuts.Value.ToString()
                });

            return result;


        }



        private static ScopeConiguration GetScopeConfigurations(ApiScope scope)
        {
            var result = new ScopeConiguration();

            foreach (var property in scope.ApiScopeProperties)
            {
                switch (property.Key)
                {
                    case StringConstants.ScopesProperties.TokenExpirationTime:
                        result.AccessLifeTimeTokenInMinuts = int.Parse(property.Value);
                        break;

                    case StringConstants.ScopesProperties.TwoFactorAuthType:
                        result.twoFactorAuthType = Enum.Parse<TwoFactorAuthType>(property.Value);
                        result.TwoFactorEnabled = true;
                        break;

                }

            }


            return result;
        }
        #endregion;


    }
}
