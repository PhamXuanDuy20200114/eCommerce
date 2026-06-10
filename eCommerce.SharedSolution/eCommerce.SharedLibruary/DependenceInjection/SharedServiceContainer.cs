using eCommerce.SharedLibruary.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace eCommerce.SharedLibruary.DependenceInjection
{
    public static class SharedServiceContainer
    {
        public static IServiceCollection AddSharedService<TContext>
            (this IServiceCollection services,  IConfiguration config, string fileName) where TContext: DbContext
        {
            // Add Generic Database Context
            services.AddDbContext<TContext>(option => option.UseSqlServer(
                config
                .GetConnectionString("eCommerceConnection"), sqlserverOption =>
                sqlserverOption.EnableRetryOnFailure()));

            // Config Serilog logging
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Debug()
                .WriteTo.Console()
                .WriteTo.File(path: $"{fileName}-.text",
                restrictedToMinimumLevel:Serilog.Events.LogEventLevel.Information,
                outputTemplate:"{Timestamp:yyyy-MM-dd HH-mm-ss.fff zzz} [{Level:u3}] {message: lj}{NewLine}{Exception}",
                rollingInterval:RollingInterval.Day).CreateLogger();
            //Add JWT Authenication Scheme
            JWTAuthenticationScheme.AddJWTAuthentication(services, config); 
            
            return services;
        }

        public static IApplicationBuilder UseSharedPolicies(this IApplicationBuilder app)
        {
            //Use global Exception
            app.UseMiddleware<GlobalException>();

            // Regist middleware to block all outsiders API call
            //app.UseMiddleware<ListenToOnlyApiGateway>();


            return app;
        }
    }
}
