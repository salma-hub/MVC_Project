using GYMManagmentBLL.Services.Interfaces;
using GYMManagmentBLL.ViewModels.MemberViewModels;
using GYMManagmentDAL.Data.Reporsitories.Classes;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
 
        private readonly IUnitOfWorking _unitOfWorking;
        public MemberService(IUnitOfWorking unitOfWorking)
        {

            _unitOfWorking = unitOfWorking;

        }

     
        public IEnumerable<MemberViewModel> GetMembers()
        {
            var memebers = _unitOfWorking.getRepository<Member>().getAll() ?? [];
            


            if (memebers.Any() || memebers != null)
            {
                var memberViewModels = memebers.Select(x => new MemberViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Phone = x.Phone,
                    Email = x.Email,
                    Photo = x.Photo,
                    Gender = x.Gender.ToString(),
                    Address=formattedAddress(x.Address),
                    planName = x.MemberPlans?.FirstOrDefault().Plan?.Name,
                    memberShipStartDate = x.MemberPlans?.FirstOrDefault()?.EndDate.ToShortDateString(),
                    memberShipEndDate = x.MemberPlans?.FirstOrDefault()?.createdAt.ToShortDateString()



                });
               
                return memberViewModels;

            }
            return [];


        }

       public  bool CreateMember(AnalyticsViewModel model)
        {
            try
            {
                if(model == null)
                    return false;
                if(isEmailExisit(model.Email))
                        return false;

                if (isPhoneExisit(model.Phone))
                    return false;
                var member = new Member
                {
                    Name = model.Name,
                    Phone = model.Phone,
                    Gender=model.Gender,
                    DateOfBirth=model.DateOfBirth,

                    Email = model.Email,
                    Photo = model.Photo,
                    Address = new Address
                    {
                        BuildingNo = model.BuildingNo,
                        City = model.city,
                        Street = model.street

                    },
                    HealthRecord=new HealthRecord
                    {
                        Height=model.HealthRecordViewModel.Height,
                        Weight = model.HealthRecordViewModel.Weight,
                       BloodType=model.HealthRecordViewModel.BloodType,
                       Note=model.HealthRecordViewModel.Note
                    
                    }
                };
             _unitOfWorking.getRepository<Member>().add(member);
                return true;

            }
            catch {
            return false;
            }
         
        }
        public MemberViewModel? GetMemberDetails(int id)
        {
            var member=_unitOfWorking.getRepository<Member>().getById(id);
            if (member != null)
            { var memberViewModel = new MemberViewModel
            { Id = member.Id,
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = member.Address.ToString()
            };
                var activeMemberShip = _unitOfWorking.getRepository<MemberShip>().getAll(x => x.Id == id &&
                x.status == "Active").FirstOrDefault();
                if (activeMemberShip != null)
                {
                    var plan= _unitOfWorking.getRepository<Plan>().getById(activeMemberShip.PlanId);
                    if (plan != null)
                        memberViewModel.planName=plan.Name;
                    memberViewModel.memberShipEndDate = activeMemberShip.EndDate.
                        ToShortDateString();
                    memberViewModel.memberShipStartDate = activeMemberShip.createdAt.
                        ToShortDateString();

                }
                return memberViewModel; }
            return null;
        }
        public HealthRecord? GetMemberHealthRecordDetails(int memberId)
        {
            var healthRecordDetails= _unitOfWorking.getRepository<HealthRecord>().getById(memberId);
            if (healthRecordDetails != null)
                return new HealthRecord
                {
                Height = healthRecordDetails.Height,
                Weight = healthRecordDetails.Weight,
                    BloodType = healthRecordDetails.BloodType,
                    Note = healthRecordDetails.Note
                };
            return null;
        }

        public bool UpdateMember(int memberId, Member2Update model)
        {
            var member = _unitOfWorking.getRepository<Member>().getById(memberId);
            if (member != null) {
                try
                {
                 
                    if (isEmailExisit(model.Email))
                        return false;

                    if (isPhoneExisit(model.Phone))
                        return false;
                    var updateMember = new Member
                    {
                  
                        Phone = model.Phone,
                        Email = model.Email,
                         updatedAt =DateTime.Now,
                        Address = new Address
                        {
                            BuildingNo = model.BuildingNo,
                            City = model.city,
                            Street = model.street

                        }
                    };
                    _unitOfWorking.getRepository<Member>().update(updateMember);
                    return true;
                }
                catch { return false; }
            }
            return false; }
        public Member2Update GetMember2Update(int memberId)
        {
            var member = _unitOfWorking.getRepository<Member>().getById(memberId);
            if (member != null)
            {
                var memberpdateViewModel = new Member2Update
                {
                    Phone = member.Phone,
                    Email = member.Email,
                    Photo = member.Photo,
                    Name = member.Name,
                    BuildingNo = member.Address.BuildingNo,
                    city = member.Address.City,
                    street = member.Address.Street
                };
                return memberpdateViewModel;
            }
            return null;
        }
        public bool DeleteMember(int memberId)
        {
            var member=_unitOfWorking.getRepository<Member>().getById(memberId);
            if(member == null)
                return false;
            try
            {
                var isBooking = _unitOfWorking.getRepository<Booking>().getAll(x => x.Id == memberId && x.Session.StartDate > DateTime.Now);
                if (isBooking.Any())
                    return false;

                    var memberShips=_unitOfWorking.getRepository<MemberShip>().getAll(x=>x.Id==memberId);
                if (memberShips.Any())


                {
                    foreach(var ship in memberShips)
                    {
                        _unitOfWorking.getRepository<MemberShip>().delete(ship);
                    }
                    _unitOfWorking.getRepository<Member>().delete(member);
                    return true;
                }
                return false;
            }
               
            
            catch { return false; }
        }
        #region Helpers Method
        string formattedAddress(Address address)
        {
            if (address != null)
            {
                return $"{address.BuildingNo}, {address.Street},  {address.City}";
            }
            return "N/A";
        }

        IEnumerable<MemberViewModel> IMemberService.GetMembers()
        {
            throw new NotImplementedException();
        }

        bool isEmailExisit(string email)
        {
            var isExisitMember=_unitOfWorking.getRepository<Member>().getAll(x => x.Email == email);
                
            return isExisitMember is not null;
        }
        bool isPhoneExisit(string phone)
        {
            var isExisitMember = _unitOfWorking.getRepository<Member>().getAll(x => x.Phone == phone);

            return isExisitMember is not null;
        }

      


        #endregion
    }


}
