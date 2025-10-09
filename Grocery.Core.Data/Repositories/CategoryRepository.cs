using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories;

        public CategoryRepository()
        {
            _categories = new List<Category>
            {
                new Category(1, "Zuivel"),
                new Category(2, "Vlees"),
                new Category(3, "Tarwe Producten"),
            };
        }

        public List<Category> GetAll()
        {
            return _categories;
        }

        public Category? Get(int id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }

        public Category Add(Category item)
        {
            item.Id = _categories.Count + 1;
            _categories.Add(item);
            return item;
        }

        public Category? Delete(Category item)
        {
            _categories.Remove(item);
            return item;
        }

        public Category? Update(Category item)
        {
            var existing = _categories.FirstOrDefault(c => c.Id == item.Id);
            if (existing != null)
            {
                existing.Name = item.Name;
            }
            return existing;
        }

        public List<Category> GetAllOnGroceryListId(int groceryListId)
        {
            return _categories.Where(c => c.Id == groceryListId).ToList();
        }
    }
}
