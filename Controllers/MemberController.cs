using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GYMSystem_Part07.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService , IAttachmentService attachmentService)
        {
            this._memberService = memberService;
            this.attachmentService = attachmentService;
        }

        #region Get All Members

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);

            return View(members);
        }

        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id, string? returnUrl = null, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);

            var safeReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : Url.Action(nameof(Index), "Member");

            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";

                return LocalRedirect(safeReturnUrl!);
            }

            ViewBag.ReturnUrl = safeReturnUrl;

            return View(memberDetails);
        }

        #endregion

        #region Add New Member

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isAdded = await _memberService.AddMemberAsync(model, ct);

            if (!isAdded)
            {
                ModelState.AddModelError(string.Empty, "Failed to add member.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "Member added successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Edit Member

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isUpdated = await _memberService.UpdateMemberAsync(Id, model, ct);

            if (!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "Member updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Member

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteMember(int id, CancellationToken ct = default)
        {
            var isDeleted = await _memberService.DeleteMemberAsync(id, ct);

            if (!isDeleted)
                TempData["ErrorMessage"] = $"Failed to delete member with ID {id}.";
            else
                TempData["SuccessMessage"] = "Member deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Get Photo

        [HttpGet]
        public async Task<IActionResult> Picture(int Id, CancellationToken ct = default)
        {
            var photo = await _memberService.GetMemberPhotoAsync(Id, ct);

            if (string.IsNullOrEmpty(photo)) return NotFound();

            var file = attachmentService.GetFile(photo, "MembersPhoto");

            if (file is null)
                return NotFound();

            return File(file.Value.stream, file.Value.contentType);
        }

        #endregion

    }
}
