using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class TagDAO
    {
        public static List<Tag> GetAllTags()
        {
            using var context = new FunewsManagementContext();
            return context.Tags
                .Include(t => t.NewsArticles)
                .ToList();
        }

        public static Tag? GetTagById(int tagId)
        {
            using var context = new FunewsManagementContext();
            return context.Tags
                .Include(t => t.NewsArticles)
                .FirstOrDefault(t => t.TagId == tagId);
        }

        public static void AddTag(Tag tag)
        {
            using var context = new FunewsManagementContext();
            context.Tags.Add(tag);
            context.SaveChanges();
        }

        public static void UpdateTag(Tag tag)
        {
            using var context = new FunewsManagementContext();
            context.Tags.Update(tag);
            context.SaveChanges();
        }

        public static void DeleteTag(int tagId)
        {
            using var context = new FunewsManagementContext();
            var tag = context.Tags
                .Include(t => t.NewsArticles)
                .FirstOrDefault(t => t.TagId == tagId);

            if (tag == null)
                throw new Exception("Tag not found.");

            if (tag.NewsArticles != null && tag.NewsArticles.Any())
                throw new Exception("Cannot delete this tag because it is in use by one or more news articles.");

            context.Tags.Remove(tag);
            context.SaveChanges();
        }

        public static List<Tag> SearchTagsByName(string keyword)
        {
            using var context = new FunewsManagementContext();
            return context.Tags
                .Where(t => t.TagName!.Contains(keyword))
                .Include(t => t.NewsArticles)
                .ToList();
        }
    }
}
