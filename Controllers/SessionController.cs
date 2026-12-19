using GYMSystem_Part07.Services.Classes;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GYMSystem_Part07.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;
        private readonly ITrainerService trainerService;

        public SessionController(ISessionService sessionService , ITrainerService trainerService)
        {
            this.sessionService = sessionService;
            this.trainerService = trainerService;
        }


        #region Get All Sessions

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionsAsync(ct);

            return View(sessions);
        }

        #endregion

        #region Session Details

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var SessionDetails = await sessionService.GetSessionDetailsAsync(id, ct);

            if (SessionDetails is null)
            {
                TempData["ErrorMessage"] = $"Session with ID {id} not found.";
                
                return RedirectToAction(nameof(Index));
            }

            return View(SessionDetails);
        }

        #endregion

        #region Add Session

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isAdded = await sessionService.AddSessionAsync(model, ct);

            if (!isAdded)
            {
                ModelState.AddModelError(string.Empty, "Failed to add session.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "session added successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Edit Session

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");

            var updateSession = await sessionService.GetSessionToUpdateAsync(id, ct);

            if (updateSession is null)
            {
                TempData["ErrorMessage"] = $"Session with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(updateSession);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isUpdated = await sessionService.UpdateSessionAsync(id, model, ct);

            if (!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Failed to update session.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "Session updated successfully.";

            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Delete Session

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionDetailsAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = $"Session with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteSession(int Id, CancellationToken ct = default)
        {
            var isDeleted = await sessionService.DeleteSessionAsync(Id, ct);

            if (!isDeleted)
                TempData["ErrorMessage"] = $"Failed to delete session with ID {Id}.";
            else
                TempData["SuccessMessage"] = "Session deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
