using GYMSystem_Part07.Services.Classes;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Member;
using GYMSystem_Part07.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GYMSystem_Part07.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        #region Get All Trainers

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);

            return View(trainers);
        }

        #endregion

        #region Get Trainer Details

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";

                return RedirectToAction("Index");
            }

            return View(trainer);
        }

        #endregion

        #region Create Trainer

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isAdded = await trainerService.AddTrainerAsync(model, ct);

            if (!isAdded)
            {
                ModelState.AddModelError(string.Empty, "Failed to add trainer.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "Trainer added successfully.";

            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Edit Trainer

        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(Id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {Id} not found.";
                return RedirectToAction("Index");
            }

            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isUpdated = await trainerService.UpdateTrainerAsync(Id, model, ct);

            if (!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "Trainer updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Trainer

        [HttpGet]
        public async Task<IActionResult> Delete(int Id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(Id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {Id } not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int Id, CancellationToken ct = default)
        {
            var isDeleted = await trainerService.DeleteTrainerAsync(Id, ct);

            if (isDeleted)
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
            else
                TempData["ErrorMessage"] = "Failed to delete trainer.";

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
