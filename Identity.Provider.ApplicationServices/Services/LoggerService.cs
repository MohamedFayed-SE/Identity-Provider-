using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace Identity.Provider.ApplicationServices.Services
{
    public class LoggerService(IGenericRepository<Logger,Guid> repository, ILogger<LoggerService> logger) : ILoggerService
    {
        public async Task LogAsync(Logger customeLogger)
        {
            try
            {
                await repository.AddAsync(customeLogger);
                await repository.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
        }
    }

}
