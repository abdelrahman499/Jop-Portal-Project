using BL.Contracts;
using BL.Mapping;
using BL.Services;
using DAL.Contracts;
using DAL.DbContext;
using DAL.Repositories;
using Domains.UserModel;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortalSystemProject.Services;
using Serilog;

namespace PortalSystemProject
{
    public class RegisterServciesHelper
    {
        public static void RegisteredServices(WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<PortalContext>(options =>
          options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
           .AddCookie(options =>
           {
               options.LoginPath = "/Login";
               options.AccessDeniedPath = "/access-denied";
           });


            builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.Password.RequiredLength = 4;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
                
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ ";
            })
                .AddEntityFrameworkStores<PortalContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddAuthorization();



            // Configure Serilog for logging
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
                    tableName: "Log",
                    autoCreateSqlTable: true)
                .CreateLogger();
            builder.Host.UseSerilog();



            //builder.Services.AddAutoMapper(typeof(MappingProfile));
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });



            builder.Services.AddCors(builder =>
            {
                builder.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // register services 
            builder.Services.AddScoped(typeof(ITableRepository<>), typeof(TableRepository<>));
            //builder.Services.AddScoped<ITestService, TestService>();
            builder.Services.AddScoped<IApplicationRepository, ApplicationService>();
            builder.Services.AddScoped<ICompanyRepository, CompanyService>();
            builder.Services.AddScoped<IEmployerProfileRepository, EmployerProfileService>();
            builder.Services.AddScoped<ICVFileRepository, CVFileService>();
            builder.Services.AddScoped<IJobCategoryRepository, JobCategoryService>();
            builder.Services.AddScoped<IJobPostRepository, JobPostService>();
            builder.Services.AddScoped<IJobSeekerProfileRepository, JobSeekerProfileService>();
            builder.Services.AddScoped<IJobTypeRepository, JobTypeService>();
            builder.Services.AddScoped<ISavedJobRepository, SavedJobService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IMessageRepository, MessageService>();


            //builder.Services.AddScoped<IApplicationUserRepository, ApplicationUserService>();
        }
    }
}
