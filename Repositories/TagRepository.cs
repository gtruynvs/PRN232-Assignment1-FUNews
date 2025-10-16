using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class TagRepository : ITagRepository
    {
        public void Add(Tag tag) => TagDAO.AddTag(tag);
        public void Delete(int id) => TagDAO.DeleteTag(id);
        public List<Tag> GetAll() => TagDAO.GetAllTags();
        public Tag? GetById(int id) => TagDAO.GetTagById(id);
        public List<Tag> SearchByName(string keyword) => TagDAO.SearchTagsByName(keyword);
        public void Update(Tag tag) => TagDAO.UpdateTag(tag);
    }
}
