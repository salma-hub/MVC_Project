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
    internal class CategoryReporsitory : ICategoryReporsitory
    {
       private readonly GymDbContext _context;
        public CategoryReporsitory(GymDbContext dbContext) {
            _context = dbContext;
        }


        public int addCategory(Category category)
        {
            _context.Add(category);
            return _context.SaveChanges();
        
        }

        public int deleteCategory(int Id)
        {
            var category = getById(Id);
            if (category != null)
            {
                _context.Remove(category);
                return _context.SaveChanges();
            }
            return 0;

        }

        public Category? getById(int Id)=> _context.Categories.Find(Id);
        

        public IEnumerable<Category> getCategorys()=> _context.Categories.ToList();

     

        public int updateCategory(Category category)
        {
           
           _context.Update(category);
                return _context.SaveChanges();
           

        }
    }
}
