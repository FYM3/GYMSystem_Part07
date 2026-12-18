using AutoMapper;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Classes;
using GYMSystem_Part07.Repositories.Interfaces;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Member;
using GYMSystem_Part07.ViewModels.Trainers;

namespace GYMSystem_Part07.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepository;
        private readonly IMemberShipRepository memberShipRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            this.trainerRepository = trainerRepository;
            this.memberShipRepository = memberShipRepository;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepository.GetAllAsync(ct);

            var TrainerVM = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return TrainerVM;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetByIdAsync(id, ct);

            if (trainer == null)
                return null;

            var trainerDetailsVM = _mapper.Map<TrainerViewModel>(trainer);

            return trainerDetailsVM;
        }

        public async Task<bool> AddTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await trainerRepository.AnyAsync(t => t.Email == model.Email && t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);

            return await trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int Id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetFirstOrDefault(exp => exp.Id == Id, ct);

            if (trainer == null)
                return null!;

            var trainerVM = _mapper.Map<TrainerToUpdateViewModel>(trainer);

            return trainerVM;
        }

        public async Task<bool> UpdateTrainerAsync(int Id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetFirstOrDefault(t => t.Id == Id, ct);

            if (trainer == null)
                return false;

            var isEmailPhoneTaken = await trainerRepository.AnyAsync(m => (m.Email == model.Email && m.Phone == model.Phone) && m.Id != Id, ct);

            if (isEmailPhoneTaken)
                return false;

            _mapper.Map(model, trainer);

            return await trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int Id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetFirstOrDefault(t => t.Id == Id, ct);

            if (trainer == null)
                return false;

            var Flag = await memberShipRepository.AnyAsync(exp => exp.MemberId == Id && exp.EndDate > DateTime.Now, ct);

            if (Flag)
                return false;

            return await trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
