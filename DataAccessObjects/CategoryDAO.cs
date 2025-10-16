using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class CategoryDAO
    {
        public static List<Category> GetAllCategories(bool includeInactive = false)
        {
            using var context = new FunewsManagementContext();
            
            if (!includeInactive)
            {
                return context.Categories
                    .Where(c => c.IsActive == true)
                    .Include(c => c.ParentCategory)
                    .Include(c => c.InverseParentCategory)
                    .ToList();
            }
            else
            {
                return context.Categories
                    .Include(c => c.ParentCategory)
                    .Include(c => c.InverseParentCategory)
                    .ToList();
            }
        }

        public static Category? GetCategoryById(short id)
        {
            using var context = new FunewsManagementContext();
            return context.Categories
                .Include(c => c.NewsArticles)
                .Include(c => c.InverseParentCategory)
                .FirstOrDefault(c => c.CategoryId == id);
        }

        public static void AddCategory(Category category)
        {
            using var context = new FunewsManagementContext();
            context.Categories.Add(category);
            context.SaveChanges();
        }

        public static void UpdateCategory(Category category)
        {
            using var context = new FunewsManagementContext();
            context.Categories.Update(category);
            context.SaveChanges();
        }

        public static void DeleteCategory(short categoryId)
        {
            using var context = new FunewsManagementContext();
            var category = context.Categories
                .Include(c => c.NewsArticles)
                .FirstOrDefault(c => c.CategoryId == categoryId);

            if (category == null)
            {
                throw new Exception("Category not found.");
            }

            if (category.NewsArticles != null && category.NewsArticles.Any())
            {
                throw new Exception("Cannot delete this category because it is assigned to existing news articles.");
            }

            context.Categories.Remove(category);
            context.SaveChanges();
        }

        public static List<Category> SearchCategoryByName(string keyword)
        {
            using var context = new FunewsManagementContext();
            return context.Categories
                .Where(c => c.CategoryName.Contains(keyword))
                .Include(c => c.ParentCategory)
                .ToList();
        }

        public static List<Category> GetChildCategories(short parentId)
        {
            using var context = new FunewsManagementContext();
            return context.Categories
                .Where(c => c.ParentCategoryId == parentId)
                .ToList();
        }
    }
}
