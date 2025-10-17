using GYMManagmentBLL.ViewModels.AnalyticsViewModels;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.Services.Interfaces
{
    public interface IAnaylticsService
    {
        AnalyticsViewModel GetAnalytics();
    }
}