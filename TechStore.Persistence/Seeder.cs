using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TechStore.Shared.Constants.Enums;

namespace TechStore.Persistence
{
    public static class Seeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                context.Users.Add(new Entities.User
                {
                    Id = Guid.NewGuid(),
                    Account = "system@techstore.com",
                    Password = "123123",
                    UserRole = UserRole.Admin,
                    UserType = UserType.Employee
                });
            }
            await context.SaveChangesAsync();
        }
    }
}
