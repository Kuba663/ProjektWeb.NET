using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace API.DB
{
    public class Context(DbContextOptions<Context> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Novel> Novels { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(e => e.Related)
                .WithMany(e => e.Related)
                .UsingEntity<UserRelationship>(
                    "UserRelationship",
                    r => r.HasOne<User>().WithMany(e => e.UserRelationships).HasForeignKey(e => e.FromUserId),
                    l => l.HasOne<User>().WithMany(e => e.UserRelationships).HasForeignKey(e => e.ToUserId),
                    j => j.Property(e => e.Relationship)
                ).HasMany(e => e.WrittenNovels)
                .WithOne(e => e.Author).HasForeignKey(e => e.AuthorID);
            modelBuilder.Entity<Novel>()
                .HasMany(e => e.Tags)
                .WithMany(e => e.TaggedNovels)
                .UsingEntity<NovelTag>(
                    "NovelTag",
                    r => r.HasOne<Tag>().WithMany(e => e.NovelTags).HasForeignKey(e => e.NovelId),
                    l => l.HasOne<Novel>().WithMany(e => e.NovelTags).HasForeignKey(e => e.TagId),
                    j => { j.Property(e => e.VotesFor).HasDefaultValue(0); j.Property(e => e.VotesAgainst).HasDefaultValue(0); }
                ).HasMany(e => e.Editors).WithMany(e => e.EditedNovels);
        }
    }
}
