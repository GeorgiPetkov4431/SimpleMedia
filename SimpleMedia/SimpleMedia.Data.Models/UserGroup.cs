using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static SimpleMedia.Common.EntityValidation.UserGroup;

namespace SimpleMedia.Data.Models
{
    public class UserGroup
    {
        [Required]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = null!;

        public virtual IdentityUser User { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Group))]
        public Guid GroupId { get; set; }

        public virtual Group Group { get; set; } = null!;

        [Column(TypeName = JoinedOnColumnType)]
        public DateTime JoinedOn { get; set; }
    }
}
