using System.ComponentModel.DataAnnotations;

namespace GYMSystem_Part07.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = default!;

        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }
    }
}
