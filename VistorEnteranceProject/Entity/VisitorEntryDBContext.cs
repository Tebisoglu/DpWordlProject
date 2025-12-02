using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class VisitorEntryDBContext : DbContext
    {
        public VisitorEntryDBContext(DbContextOptions<VisitorEntryDBContext> options)
            : base(options) 
        {
        }
        
        public DbSet<VisitorEntryEntity> VisitorEntryEntities { get; set; }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // => optionsBuilder.UseNpgsql(@"Host=localhost;Port=5432;Database=VisitorEntranceDB;Username=postgres;Password=123456");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Team>().HasData(
            //// ... takım verileri ...
            //);
            base.OnModelCreating(modelBuilder);
        }
    }
}
