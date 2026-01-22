using System.ComponentModel.DataAnnotations;

namespace Device_Management_Software.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [Display(Name = "Category Name")]
        public string Name { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }
    }
}