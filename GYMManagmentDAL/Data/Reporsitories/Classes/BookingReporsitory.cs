using GYMManagmentDAL.Data.contexts;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Classes
{
    public class BookingReporsitory : IBookingReporsitory
    {
       private readonly GymDbContext _context;
        public BookingReporsitory(GymDbContext dbContext) {
            _context = dbContext;
        }


        public int addBooking(Booking booking)
        {
            _context.Add(booking);
            return _context.SaveChanges();
        
        }

        public int deleteBooking(int Id)
        {
            var booking = getById(Id);
            if (booking != null)
            {
                _context.Remove(booking);
                return _context.SaveChanges();
            }
            return 0;
        }

        public Booking? getById(int Id)=> _context.Bookings.Find(Id);
        

        public IEnumerable<Booking> getBookings()=> _context.Bookings.ToList();

    
        public int updateBooking(Booking booking)
        {
           
           _context.Update(booking);
                return _context.SaveChanges();
           

        }
    }
}
