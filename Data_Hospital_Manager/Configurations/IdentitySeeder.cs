using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Hospital_Manager.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Data_Hospital_Manager.Configurations
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = { "Adimn", "Doctor", "Patient" };
            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));                
                }
            }
        }
        public static async Task SeedAdminAsync(UserManager<User> userManager, string password)
        {
            var adminUsername = "admin";
            var adminEmail = "admin@gmail.com";
            var user = await userManager.FindByNameAsync(adminUsername);
            if (user == null)
            {
                user = new User
                {
                    UserName = adminUsername,
                    Email = adminEmail,
                    FirstName = adminUsername,
                    LastName = adminUsername
                };
                var result=await userManager.CreateAsync(user, password);

                if(!result.Succeeded)
                {
                    throw new Exception("Admin creation failed");
                }
                var roleResult = await userManager.AddToRoleAsync(user, "Admin");
                if (roleResult.Succeeded)
                {
                    throw new Exception("Admin role assignment failed");
                }

            }
            else if(!await userManager.IsInRoleAsync(user, "Admin"))
            {
                throw new Exception("Admin username is already taken");
            }



        }
    }
    
}
