using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FootballWebAPI
{
    public class Startup
    {

        public Startup(IConfigurationRoot configuration)
        {
            Configuration = configuration;           
        }

        public IConfigurationRoot Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
     
            //Add DbContext to use our new database configuration.
            //Adjust with Docker
            services.AddDbContext<DataContext>(options => options.UseNpgsql(Configuration.GetConnectionString("FOOTBALLAPI")));
        }
        public void Configure(IApplicationBuilder app)
        {
            app.UseRouting();
            app.UseEndpoints(x => x.MapControllers());
        }
    }
}
