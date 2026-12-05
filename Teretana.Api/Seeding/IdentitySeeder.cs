using Microsoft.AspNetCore.Identity;

namespace Teretana.Api.Seeding;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider sp, IConfiguration config)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in new[] { "Admin", "Member" })
            if (!await roles.RoleExistsAsync(r))
                await roles.CreateAsync(new IdentityRole(r));

        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrEmpty(password)) return;

        var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        const string email = "admin@teretana.com";

        if (await users.FindByEmailAsync(email) is null)
        {
            var admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await users.CreateAsync(admin, password);
            if (result.Succeeded)
                await users.AddToRoleAsync(admin, "Admin");
        }
    }
}