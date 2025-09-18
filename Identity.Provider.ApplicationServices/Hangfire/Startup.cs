using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Provider.ApplicationServices.Hangfire
{
    public static class Startup
    {
        public static IServiceCollection AddHangfireServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Hangfire services
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection"),
                    new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval = TimeSpan.FromSeconds(5),
                        UseRecommendedIsolationLevel = true,
                        DisableGlobalLocks = true
                    }));

            // Add Hangfire server
            services.AddHangfireServer(options =>
            {
                options.WorkerCount = Environment.ProcessorCount * 5;  
                options.Queues = new[] { "default", "critical", "low" };  
            });

            // Register your background job services
            // services.AddScoped<IBackgroundJobService, BackgroundJobService>();
            return services;
        }

        public static IApplicationBuilder UseHangfireConfiguration(this IApplicationBuilder app)
        {
            // Configure Hangfire Dashboard
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                DashboardTitle = "Jobs Dashboard",
                // Optional: Add authorization
                // Authorization = new[] { new HangfireCustomAuthorizationFilter() }
            });
            // Optional: Configure recurring jobs
            ConfigureRecurringJobs();
            return app;
        }

        private static void ConfigureRecurringJobs()
        {
            // Example of setting up recurring jobs
            //  RecurringJob.AddOrUpdate<IBackgroundJobService>("daily-cleanup", service => service.DailyCleanup(), Cron.Daily);
        }
    }
}
