 using PromiseGroupTask.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromiseGroupTask.Database
{
    public class AppDbContext : DbContext
    {
        public DbSet<MyCategory> Categories { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            builder.UseSqlServer("Server=localhost;Database=PromiseGroupTask;User Id=admin;Password=12345;Trusted_Connection=false;MultipleActiveResultSets=True;");
        }
    }
}
