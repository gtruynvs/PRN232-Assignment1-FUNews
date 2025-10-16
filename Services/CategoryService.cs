using BusinessObjects;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public void Add(Category category) => _repo.Add(category);
        public void Delete(short id) => _repo.Delete(id);
        public List<Category> GetAll() => _repo.GetAll();
        public Category? GetById(short id) => _repo.GetById(id);
        public List<Category> GetChildren(short parentId) => _repo.GetChildren(parentId);
        public List<Category> SearchByName(string keyword) => _repo.SearchByName(keyword);
        public void Update(Category category) => _repo.Update(category);
    }
}
