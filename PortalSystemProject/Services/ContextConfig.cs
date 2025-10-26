using Domains.UserModel;
using Microsoft.AspNetCore.Identity;
using DAL.DbContext;

namespace BL.Config
{
    public class ContextConfig
    {
        private readonly PortalContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        private static readonly string seedAdminEmail = "admin@gmail.com";

        // 🟢 Constructor Injection
        public ContextConfig(
            PortalContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedDataAsync()
        {
            await SeedRolesAsync();
            await SeedAdminUserAsync();
        }

        private async Task SeedRolesAsync()
        {
            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole<Guid>("Admin"));

        }

        private async Task SeedAdminUserAsync()
        {
            var adminEmail = seedAdminEmail;
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,

                };

                var result = await _userManager.CreateAsync(admin, "admin123");

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}
