using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static SimpleMedia.Common.EntityValidation.Group;

namespace SimpleMedia.Data.Models
{
    public class Group
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MinLength(NameMinLength)]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        [Required]
        [MinLength(DescriptionMinLength)]
        [MaxLength(DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        [Column(TypeName = CreatedOnColumnType)]
        public DateTime CreatedOn { get; set; }

        [Required]
        [ForeignKey(nameof(GroupOwner))]
        public string GroupOwnerId { get; set; } = null!;

        public virtual IdentityUser GroupOwner { get; set; } = null!;

        public virtual ICollection<UserGroup> Members { get; set; }
            = new List<UserGroup>();

        public virtual ICollection<Post> Posts { get; set; }
            = new List<Post>();
    }
}
