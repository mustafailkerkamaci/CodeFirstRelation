using CodeFirstRelatiomn.Properties.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstRelatiomn.Properties.Context
{
    public class PatikaSecondDbContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) // veri tabanina baglanti yolunu veririrz
        {

            optionsBuilder.UseSqlServer(@"server=ILKERKAMACI\SQLEXPRESS; database=PatikaCodeFirstDb2; Trusted_Connection=true; TrustServerCertificate=true;");// projenin hangi adresteki Dbye baglnaacagini belirttigim yer.
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<PostEntity> Posts { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserEntity>()
                .HasMany(u => u.Posts) 
                .WithOne(p => p.User)  
                .HasForeignKey(p => p.UserId);
        }


    }
}
