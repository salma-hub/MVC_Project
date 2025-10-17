using GYMManagmentDAL.Entity;
using GYMManagmentDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.ViewModels.AnalyticsViewModels
{
    public class AnalyticsViewModel
    {
            public int TotalMembers { get; set; }
            public int ActiveMembers { get; set; }
            public int TotalTrainers { get; set; }
            public int UpcomingSessions { get; set; }
            public int OngoingSessions { get; set; }
            public int CompletedSessions { get; set; }
        public int TotalSessions { get; set; }
        }
    

}