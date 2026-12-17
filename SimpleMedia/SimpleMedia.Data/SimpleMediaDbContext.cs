using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Models;

namespace SimpleMedia.Data
{
    public class SimpleMediaDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public SimpleMediaDbContext(DbContextOptions<SimpleMediaDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Post> Posts { get; set; } = null!;

        public virtual DbSet<Comment> Comments { get; set; } = null!;

        public virtual DbSet<PostLike> PostLikes { get; set; } = null!;

        public virtual DbSet<Tag> Tags { get; set; } = null!;

        public virtual DbSet<Group> Groups { get; set; } = null!;

        public virtual DbSet<UserGroup> UserGroups { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Post>()
                .HasOne(post => post.Group)
                .WithMany(group => group.Posts)
                .HasForeignKey(post => post.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Group>()
                .HasOne(group => group.GroupOwner)
                .WithMany()
                .HasForeignKey(group => group.GroupOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SimpleMediaDbContext).Assembly);
        }
    }
}
