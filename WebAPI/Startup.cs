using Microsoft.EntityFrameworkCore;
using WebAPI.Data;

namespace WebAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<PersonContext>(opt =>
                opt.UseSqlServer(Configuration.GetConnectionString("PersonConnection")));
            services.AddControllers();

            // Set "UseMockData": true in appsettings to run without SQL Server.
            if (Configuration.GetValue<bool>("UseMockData"))
                services.AddScoped<IPersonRepo, MockPersonRepo>();
            else
                services.AddScoped<IPersonRepo, SqlPersonRepo>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
