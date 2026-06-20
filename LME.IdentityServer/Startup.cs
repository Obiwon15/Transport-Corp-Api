using LME.Core.Entities;
using LME.IdentityServer.Data;
using LME.IdentityServer.Models;
using LME.IdentityServer.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Cors.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace LME.IdentityServer
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public IHostingEnvironment Environment { get; }

        public Startup(IConfiguration configuration, IHostingEnvironment environment)
        {
            Configuration = configuration;
            Environment = environment;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<IdentityServerDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString(AppConstants.AppDbConnectionName)));

            services.AddIdentity<User, Role>()
                .AddEntityFrameworkStores<IdentityServerDbContext>()
                .AddDefaultTokenProviders();

            services.AddMvc(
              options => options.Filters.Add(new CorsAuthorizationFilterFactory(AppConstants.DefaultCorsPolicyName))
              );

            services.Configure<IISOptions>(iis => {
                iis.AuthenticationDisplayName = "Windows";
                iis.AutomaticAuthentication = false;
            });

            string connectionString = Configuration.GetConnectionString(AppConstants.AppDbConnectionName);
            var migrationsAssembly = typeof(Startup).GetTypeInfo().Assembly.GetName().Name;

            var idsrvBuilder = services.AddIdentityServer(options => {
                options.Events.RaiseErrorEvents = true;
                options.Events.RaiseInformationEvents = true;
                options.Events.RaiseFailureEvents = true;
                options.Events.RaiseSuccessEvents = true;
            }).AddAspNetIdentity<User>()

             .AddConfigurationStore(options => {
                 options.ConfigureDbContext = b =>
                     b.UseSqlServer(connectionString,
                         sql => sql.MigrationsAssembly(migrationsAssembly));
             })
              .AddOperationalStore(options => {
                  options.ConfigureDbContext = b =>
                      b.UseSqlServer(connectionString,
                          sql => sql.MigrationsAssembly(migrationsAssembly));

                  options.EnableTokenCleanup = true;
                  // options.TokenCleanupInterval = 15; 
                  // frequency in seconds to cleanup stale grants. 15 is useful during debugging
              });

            var certificate = new CertificateModel();
            Configuration.Bind(AppConstants.CertificateSection, certificate);

            var path = Path.Combine(Environment.ContentRootPath, certificate.Path);
            var cert = new X509Certificate2(path, certificate.Password);

            idsrvBuilder.AddSigningCredential(cert);
        }

        public void Configure(IApplicationBuilder app)
        {
            if (Environment.IsDevelopment()) {

                DatabaseSeed.SeedDatabase(app);
                app.UseDeveloperExceptionPage();
            }
            else {
                app.UseExceptionHandler("/Error");
            }

            app.UseStaticFiles();

            app.UseIdentityServer();
            app.UseMvcWithDefaultRoute();
        }
    }
}