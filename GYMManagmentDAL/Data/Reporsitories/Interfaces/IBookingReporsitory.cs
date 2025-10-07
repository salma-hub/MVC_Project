using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface IBookingReporsitory
    {
        Booking? getById(int Id);

        IEnumerable<Booking> getBookings();
        int addBooking(Booking booking);
        int deleteBooking(int Id);
        int updateBooking(Booking booking);
    }
}
