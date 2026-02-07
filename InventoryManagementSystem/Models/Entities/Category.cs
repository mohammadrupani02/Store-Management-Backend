using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models.Entities
{
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CategoryId")]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "The category name should contain between 3 and 15 characters.")]
        [Column("CategoryName")]
        public string CategoryName { get; set; } = "";

        public List<Product> Products { get; set; }
    }
}
