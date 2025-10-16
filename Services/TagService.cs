using BusinessObjects;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _repo;

        public TagService(ITagRepository repo)
        {
            _repo = repo;
        }

        public void Add(Tag tag) => _repo.Add(tag);
        public void Delete(int id) => _repo.Delete(id);
        public List<Tag> GetAll() => _repo.GetAll();
        public Tag? GetById(int id) => _repo.GetById(id);
        public List<Tag> SearchByName(string keyword) => _repo.SearchByName(keyword);
        public void Update(Tag tag) => _repo.Update(tag);
    }
}
