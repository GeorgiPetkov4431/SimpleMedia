using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleMedia.Data.Models;

namespace SimpleMedia.Data.Configurations
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder
                .HasOne(g => g.GroupOwner)
                .WithMany()
                .HasForeignKey(g => g.GroupOwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
