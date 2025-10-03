
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity.SqlServer;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration from appsettings.json and environment variables
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Add services to the container
            builder.Services.AddControllersWithViews(options =>
            {
                options.EnableEndpointRouting = true;
            }).AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });
            builder.Services.AddRazorPages();

            // Add session if needed
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add database connection from Web.config
            builder.Services.AddScoped<DbContext>(provider =>
            {
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                return new DbContext(connectionString);
            });

            // Application settings already configured above via AddNewtonsoftJson

            // Add application services
            ConfigureServices(builder.Services, builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                // Register all areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapRazorPages();
            });

            // Global error handling
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetService<ILogger<Program>>();
                    logger?.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.Run();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Configure services based on environment settings
            var environment = configuration["Environment"] ?? "Development";

            // Configure authentication service
            var authService = configuration["Services/Authentication"] ?? "local";
            if (authService == "aws")
            {
                // AWS Cognito authentication would be configured here
                // Using values from configuration["Authentication/Cognito/..."]
            }
            else
            {
                // Local authentication
            }

            // Configure file service
            var fileService = configuration["Services/FileService"] ?? "local";
            if (fileService == "aws")
            {
                // AWS S3 file service would be configured here
                // Using values from configuration["Files/..."]
            }
            else
            {
                // Local file service
            }

            // Configure logging service
            var loggingService = configuration["Services/LoggingService"] ?? "local";
            if (loggingService == "aws")
            {
                // AWS CloudWatch logging would be configured here
            }
            else
            {
                // Local logging
            }

            // Configure Entity Framework - ensure SQL provider is loaded
            var instance = SqlProviderServices.Instance;
        }
    }
}
