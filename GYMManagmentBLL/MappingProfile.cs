using AutoMapper;
using GymManagementBLL.ViewModels.SessionViewModels;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MappingSession(); }
        private void MappingSession() {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());
            CreateMap<CreateSessionViewModel, Session>();
          CreateMap<UpdateSessionViewModel, Session>().ReverseMap();
        }
    }
    }

