using Eticket.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;



namespace Eticket.Date
{
    public class ApplicationDbContext: DbContext
    {
        public DbSet<Actors> actors { get; set; }
        public DbSet<Cinemas> cinemas { get; set; }
        public DbSet<Categories> categories { get; set; }
        public DbSet<Movies> movies { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {


            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;initial catalog=etickets;Integrated Security=True;" +
                "Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
