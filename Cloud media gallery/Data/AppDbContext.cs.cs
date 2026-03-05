using Cloud_media_gallery.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cloud_media_gallery.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MediaFile> MediaFiles => Set<MediaFile>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<MediaFileTag> MediaFileTags => Set<MediaFileTag>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MediaFileTag>()
                .HasKey(x => new { x.MediaFileId, x.TagId });

            builder.Entity<MediaFileTag>()
                .HasOne(x => x.MediaFile)
                .WithMany(x => x.MediaFileTags)
                .HasForeignKey(x => x.MediaFileId);

            builder.Entity<MediaFileTag>()
                .HasOne(x => x.Tag)
                .WithMany(x => x.MediaFileTags)
                .HasForeignKey(x => x.TagId);

            builder.Entity<Tag>()
                .HasIndex(t => new { t.OwnerUserId, t.Name })
                .IsUnique();
        }
    }
}
