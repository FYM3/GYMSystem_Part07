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
    }
}
