using System.ComponentModel.DataAnnotations;

namespace Device_Management_Software.Models
{
    public class Device
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Device Name is required")]
        [Display(Name = "Device Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Device Code is required")]
        [Display(Name = "Device Code")]
        public string Code { get; set; }

        [Display(Name = "Status")]
        public DeviceStatus Status { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Entry")]
        public DateTime DateOfEntry { get; set; } = DateTime.Now;

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Category")]
        public string? CategoryName { get; set; }

    }

    public enum DeviceStatus
    {
        [Display(Name = "In Use")]
        InUse,

        [Display(Name = "Broken")]
        Broken,

        [Display(Name = "Under Maintenance")]
        UnderMaintenance
    }
}