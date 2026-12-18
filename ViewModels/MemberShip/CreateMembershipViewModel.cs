using System.ComponentModel.DataAnnotations;

namespace GYMSystem_Part07.ViewModels.MemberShip
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a plan.")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a member.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;
    }
}
