using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;

namespace GYMSystem_Part07.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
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
    }
}
