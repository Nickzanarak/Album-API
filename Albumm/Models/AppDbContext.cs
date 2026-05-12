using Microsoft.EntityFrameworkCore;

namespace Albumm.Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Album> Albums { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Albumm.Models.File> Files { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Album>().ToTable("Album");
            modelBuilder.Entity<Song>().ToTable("Song");
            modelBuilder.Entity<Albumm.Models.File>().ToTable("File");

            modelBuilder.Entity<Album>()
                .HasOne(a => a.File)
                .WithMany()
                .HasForeignKey(a => a.FileId);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}