using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? GetById(short id);
        void Add(Category category);
        void Update(Category category);
        void Delete(short id);
        List<Category> SearchByName(string keyword);
        List<Category> GetChildren(short parentId);
    }
}
