using DomainLayer.Contracts;
using DomainLayer.IdentityModule;
using DomainLayer.Models.PropertyModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Persistence.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence
{
    public class DataSeeding(StoreDbContext _dbContext
        , UserManager<ApplicationUser> _userManager,
        RoleManager<IdentityRole> _roleManager
        , StoreIdentityDbContext _identityDbContext) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            try
            {
                var MigrationPending = await _dbContext.Database.GetPendingMigrationsAsync();
                if (MigrationPending.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                if (!_dbContext.properties.Any())
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(),
                        @"..", "Persistence", "Data", "DataSeed", "Properties.json");
                    path = Path.GetFullPath(path);

                    using var PropertyData = File.OpenRead(path);


                    var Properties = await JsonSerializer.DeserializeAsync<List<Property>>(PropertyData);
                    if (Properties is not null && Properties.Any())
                        await _dbContext.properties.AddRangeAsync(Properties);
                }
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex) { }
        }

        public async Task IdentityDataSeedingAsync()
        {
            try
            {

                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!_userManager.Users.Any())
                {
                    var User1 = new ApplicationUser()
                    {
                        Email = "loayayad2017@gmail.com",
                        DisplayName = "Loay ELsayed",
                        PhoneNumber = "01123062981",
                        UserName = "Loay05"
                    };
                    await _userManager.CreateAsync(User1, "Lol01012345$");

                    await _userManager.AddToRoleAsync(User1, "SuperAdmin");
                }

                await _identityDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
