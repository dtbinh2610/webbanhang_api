using Microsoft.EntityFrameworkCore;


using webbanhang_api.Models;

namespace webbanhang_api.Data
{
    public class WebDbContext : DbContext
    {
        public WebDbContext(DbContextOptions<WebDbContext> options)
     : base(options)
        {


        }
       
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillDetail> BillDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bill>()
         .Property(b => b.Created)
         .HasDefaultValueSql("getdate()");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSeeding((context, _) =>
            {
                if (!context.Set<User>().Any())
                {
                    var users = new List<User>
                                 {
                                     new User { username = "admin", password = "admin" },
                                     new User { username = "binh", password = "binh" }
                                 };

                    context.Set<User>().AddRange(users);
                    context.SaveChanges();

                    Console.WriteLine("✅ Seeded initial users successfully!");
                }
            });
        }
    }
}
