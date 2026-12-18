using AutoMapper;
using AutoMapper.Execution;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.ViewModels.Member;
using GYMSystem_Part07.ViewModels.MemberShip;
using GYMSystem_Part07.ViewModels.Session;
using GYMSystem_Part07.ViewModels.Trainers;
using Member = GYMSystem_Part07.Entites.Member;


namespace GYMSystem_Part07.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            MemberShipMapping();
            SessionMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Entites.Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                }));

            CreateMap<Member, EditMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));


            CreateMap<EditMemberViewModel, Member>()
                .ForMember(N => N.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address = new Entites.Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    };

                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specailty.ToString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address == null
                    ? string.Empty
                    : $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Entites.Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specailty))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address == null ? 0 : src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address == null ? string.Empty : src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address == null ? string.Empty : src.Address.City));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Specailty, opt => opt.MapFrom(src => src.Specialties))
                .AfterMap((src, dest) =>
                {
                    dest.Address = new Entites.Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    };

                    dest.UpdatedAt = DateTime.Now;
                });

        }

        private void MemberShipMapping()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dest => dest.MemberId, opt => opt.MapFrom(src => src.MemberId))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();

            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer != null ? src.Trainer.Name : "Unassigned"));

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Trainer, opt => opt.Ignore());

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Trainer, opt => opt.Ignore());
        }
    }
}
