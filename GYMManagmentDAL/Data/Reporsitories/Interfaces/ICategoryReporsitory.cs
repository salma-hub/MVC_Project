using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface ICategoryReporsitory
    {
        Category? getById(int Id);

        IEnumerable<Category> getCategorys();
        int addCategory(Category category);
        int deleteCategory(int Id);
        int updateCategory(Category category);
    }
}
