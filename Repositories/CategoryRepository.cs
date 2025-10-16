using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        public void Add(Category category) => CategoryDAO.AddCategory(category);
        public void Delete(short id) => CategoryDAO.DeleteCategory(id);
        public List<Category> GetAll() => CategoryDAO.GetAllCategories();
        public Category? GetById(short id) => CategoryDAO.GetCategoryById(id);
        public List<Category> GetChildren(short parentId) => CategoryDAO.GetChildCategories(parentId);
        public List<Category> SearchByName(string keyword) => CategoryDAO.SearchCategoryByName(keyword);
        public void Update(Category category) => CategoryDAO.UpdateCategory(category);
    }
}
