using GYMManagmentDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.ViewModels.TrainerViewModels
{
    public class createTrainerViewModel
    
        {
            [Required(ErrorMessage = "Name is required")]
            public string Name { get; set; } = null!;
            [Required(ErrorMessage = "Email is required")]
            [DataType(DataType.EmailAddress)]
            [EmailAddress(ErrorMessage = "Invalid Email Address")]
            public string Email { get; set; } = null!;
            [Required(ErrorMessage = "Phone is required")]
            [Phone(ErrorMessage = "Invalid Phone Number")]
            [DataType(DataType.PhoneNumber)]
            [RegularExpression(@"^(010|011|012|015)\d{8}")]
            public string Phone { get; set; } = null!;
           
            [Required(ErrorMessage = "Date Of Birth is required")]
            [DataType(DataType.Date)]
            public DateOnly DateOfBirth { get; set; }
            [Required(ErrorMessage = "Gender is required")]
            public Gender Gender { get; set; }
            [Required(ErrorMessage = "Building No is required")]
            [Range(1, int.MaxValue, ErrorMessage = "Building No must be greater than 0")]
            public int BuildingNo { get; set; }
            [Required(ErrorMessage = "City is required")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100")]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City contains only letters and spaces")]
            public string city { get; set; } = null!;
            [Required(ErrorMessage = "Street is required")]
            [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150")]
            [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street contains only letters and numbers and spaces")]

            public string street { get; set; } = null!;
               [Required(ErrorMessage = "Specialties are  required")]
                 public Specialties Specialties { get; set; }
          
        }
    }

