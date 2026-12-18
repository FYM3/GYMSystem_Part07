using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GYMSystem_Part07.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MembershipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }

        #region Get All Memberships

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await memberShipService.GetAllMembershipsAsync(ct);

            return View(memberships);
        }

        #endregion

        #region Create Membership

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.members = new SelectList(await memberShipService.GetMemberForDropDownAsync(ct), "Id", "Name");
            ViewBag.plans = new SelectList(await memberShipService.GetPlanForDropDownAsync(ct), "Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var membership = await memberShipService.CreateMemberShipAsync(model, ct);

                if (membership)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Cannot create membership.");
            }

            return View(model);
        }

        #endregion

        #region Cancel Membership

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var Membership = await memberShipService.CancelMemberShipAsync(id, ct);

            if (Membership)
                TempData["SuccessMessage"] = "Membership Canceld.";
            else
                TempData["ErrorMessage"] = "Cannot create membership.";

            return RedirectToAction(nameof(Index));
        }


        #endregion
    }
}
