using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models.DTOS
{
    public class UpdateStoreDTO
    {
        [Required]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "The field should contain between 5 and 30 characters.")]
        public string StoreName { get; set; }

        [Required(ErrorMessage = "Store email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string StoreEmail { get; set; }

        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(12, MinimumLength = 8, ErrorMessage = "The password should contain between 8 and 12 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
          ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character")]
        public string NewPassword { get; set; }

    }
}
