using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels
{
    public class UpdatePlanViewModel
    {
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Display(Name = "Duration (days)")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
