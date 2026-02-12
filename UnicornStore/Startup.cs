using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UnicornStore.Data;
using UnicornStore.Models;

namespace UnicornStore
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Add Entity Framework services
            // Note: EntityFrameworkCore packages have been removed.
            // If database functionality is required, add the appropriate EntityFrameworkCore packages back.
            // services.AddDbContext<UnicornStoreContext>(options =>
            //     options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            // Add Identity services
            // Note: AddEntityFrameworkStores requires Microsoft.AspNetCore.Identity.EntityFrameworkCore package
            // If Identity with EF stores is required, add the package and uncomment the configuration below.
            // services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            // {
            //     options.Password.RequireDigit = true;
            //     options.Password.RequiredLength = 6;
            //     options.Password.RequireNonAlphanumeric = false;
            //     options.Password.RequireUppercase = false;
            //     options.Password.RequireLowercase = false;
            // })
            // .AddEntityFrameworkStores<UnicornStoreContext>()
            // .AddDefaultTokenProviders();

            // Add MVC services
            services.AddControllersWithViews();
            services.AddRazorPages();

            // Add session services
            services.AddSession();

            // Add health checks
            // Note: SQL Server health check requires a valid connection string and EntityFrameworkCore
            // services.AddHealthChecks()
            //     .AddSqlServer(Configuration.GetConnectionString("DefaultConnection"));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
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

            // Note: Authentication middleware commented out since Identity services are not configured
            // app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
                // Note: Health checks endpoint commented out since health checks are not configured
                // endpoints.MapHealthChecks("/health");
            });
        }
    }
}
