using System.Net;
using System.Text.Json.Serialization;
using AspNetCoreRateLimit;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Filters;
using Identity.Provider.ApplicationServices.Hangfire;
using Identity.Provider.Core.Contexts;
using Identity.Provider.Extensions;
using Identity.Provider.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
try
{
    var builder = WebApplication.CreateBuilder(args);
    AppSettings.Configuration = builder.Configuration;

    var certSetting = AppSettings.GetSection<DockerSetting>("DockerSetting");

    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        // Configure Kestrel to listen on a specific port (e.g., 5001) for HTTPS
        serverOptions.Listen(IPAddress.Any, certSetting.Port, listenOptions =>
        {
            listenOptions.UseHttps(certSetting.CertificatePath, certSetting.CertificatePassword);
        });
    });
    // Add services to the container.
    var loggerConfig = new LoggerConfiguration()
                            .ReadFrom.Configuration(builder.Configuration)
                            .CreateLogger();

    builder.Logging.ClearProviders();
    builder.Logging.AddSerilog(loggerConfig);
    builder.Services.AddControllers(options =>
    {
        options.Filters.Add(new RegexValidationFilter(@"^[\u0600-\u06FFa-zA-Z0-9 _\-{}]*$",
            new[]
            {
                "Email",
                "Password",
                "NewPassword",
                "ConfirmedPassword",
                "RoleId",
                "ConfirmedNewPassword",
                "AllowedCorsOrigins",
                "Regex",
                "ClientUrl",
                "ContentAr",
                "ContentEn",
            }
            ));
    })
         .AddJsonOptions(options =>
         {
             // Enable cycle detection and reference handling
           //  options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
             options.JsonSerializerOptions.MaxDepth = 32;  // Optional, adjust max depth if needed
            // options.JsonSerializerOptions.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());  // Use this for string representation

         });
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme.",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT"
        });
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
       
    });

    string connectionString = builder.Configuration.GetConnectionString("Default");
    Log.Information(connectionString);
    builder.Services.AddRegistredServices();
    builder.Services.AddDbContext<IdentityValuDbContext>(opt =>
    {
        opt.UseSqlServer(connectionString);
    });
 

    builder.Services.AddSecurityConfigurations(builder.Configuration);
    builder.Services.AddHangfireServices(builder.Configuration);
    builder.Services.AddScoped<CoreValidationMiddleware>();

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        try
        {

            var dbContext = scope.ServiceProvider.GetRequiredService<IdentityValuDbContext>();
            if (dbContext.Database.GetPendingMigrations().Any())
                 dbContext.Database.Migrate(); 
            Log.Information("Database migration completed successfully.");

        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Error in Migrate!!");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }

    }

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
   
    app.UseCors("AllowAngularDevClient");
   // app.UseIdentityServer(); // Make sure IdentityServer is before authorization
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<CoreValidationMiddleware>();
 
    app.UseHangfireConfiguration();
    app.UseIpRateLimiting();
    app.MapControllers();

    app.Run();



}
catch (Exception ex)
{

    Log.Fatal(ex, "An unhandled exception occurred.");
    throw;
}
finally
{

    Log.CloseAndFlush();
}

