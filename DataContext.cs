namespace FootballWebAPI;

using FootballWebAPI.Models;

using Microsoft.EntityFrameworkCore;
using Npgsql;

    public class DataContext: DbContext
    {
    
    
    //protected readonly IConfiguration Configuration;
    public DataContext(DbContextOptions options): base(options)
    {

    }

    /*public DataContext(IConfiguration configuration)
    {
        Configuration = configuration;
        //Setup values here
        //Environment.GetEnvironmentVariable("AzureWebJobsStorage");
    }*/

    //Connecting with Models namespace.
    public DbSet<Arena> Arenas { get; set; }

}
