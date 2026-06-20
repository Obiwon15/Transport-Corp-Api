using IdentityModel;
using IdentityServer4.EntityFramework.DbContexts;
using IdentityServer4.EntityFramework.Mappers;
using LME.Core.Entities;
using LME.IdentityServer.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Security.Claims;

namespace LME.IdentityServer.Utils
{
    public class DatabaseSeed
    {
        public static void SeedDatabase(IApplicationBuilder app)
        {

            using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope()) {

                scope.ServiceProvider.GetRequiredService<PersistedGrantDbContext>().Database.Migrate();

                var context = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
                context.Database.Migrate();

                scope.ServiceProvider.GetRequiredService<IdentityServerDbContext>().Database.Migrate();

                EnsureSeedData(context);

                var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                var admin = userMgr.FindByNameAsync("admin").Result;
                if (admin == null) {
                    admin = new User
                    {
                        UserName = "admin",
                        Email = "admin@lme.com",
                        EmailConfirmed = true,

                    };
                    var result = userMgr.CreateAsync(admin, "Pass123$").Result;
                    if (!result.Succeeded) {
                        throw new Exception(result.Errors.First().Description);
                    }

                    result = userMgr.AddClaimsAsync(admin, new Claim[]{
                            new Claim(JwtClaimTypes.Name, "Admin admin"),
                            new Claim(JwtClaimTypes.GivenName, "Admin"),
                            new Claim(JwtClaimTypes.FamilyName, "Admin"),
                            new Claim(JwtClaimTypes.Email, "admin@lme.com"),
                            new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                        }).Result;
                    if (!result.Succeeded) {
                        throw new Exception(result.Errors.First().Description);
                    }
                    Console.WriteLine("admin created");
                }
                else {
                    Console.WriteLine("admin already exists");
                }
            }

            Console.WriteLine("Done seeding database.");
        }

        private static void EnsureSeedData(ConfigurationDbContext context)
        {
            if (!context.Clients.Any()) {
                Console.WriteLine("Clients being populated");
                foreach (var client in IdentityConfig.GetClients().ToList()) {
                    context.Clients.Add(client.ToEntity());
                }
                context.SaveChanges();
            }
            else {
                Console.WriteLine("Clients already populated");
            }

            if (!context.IdentityResources.Any()) {
                Console.WriteLine("IdentityResources being populated");
                foreach (var resource in IdentityConfig.GetIdentityResources().ToList()) {
                    context.IdentityResources.Add(resource.ToEntity());
                }
                context.SaveChanges();
            }
            else {
                Console.WriteLine("IdentityResources already populated");
            }

            if (!context.ApiResources.Any()) {
                Console.WriteLine("ApiResources being populated");
                foreach (var resource in IdentityConfig.GetApiResources().ToList()) {
                    context.ApiResources.Add(resource.ToEntity());
                }
                context.SaveChanges();
            }
            else {
                Console.WriteLine("ApiResources already populated");
            }
        }
    }
}