using System.ComponentModel.DataAnnotations;
using static SimpleMedia.Common.EntityValidation.Group;

namespace SimpleMedia.Web.ViewModels.Group
{
    public class GroupFormModel
    {
        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = "The Name must be between {2} and {1} characters long.")]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(DescriptionMaxLength, MinimumLength = DescriptionMinLength, ErrorMessage = "The Description must be between {2} and {1} characters long.")]
        public string Description { get; set; } = null!;
    }
}
