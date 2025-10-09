using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly List<ProductCategory> _productCategories;

        public ProductCategoryRepository()
        {
        _productCategories = new List<ProductCategory>
        {
            new ProductCategory(1, "Zuivel", 1, 1),
            new ProductCategory(2, "Vlees", 2, 1),
            new ProductCategory(3, "Tarwe Producten", 3, 3)
        };

        }

        public List<ProductCategory> GetAll()
        {
            return _productCategories;
        }

        public ProductCategory? Get(int id)
        {
            return _productCategories.FirstOrDefault(pc => pc.Id == id);
        }

        public ProductCategory Add(ProductCategory item)
        {
            item.Id = _productCategories.Count + 1;
            _productCategories.Add(item);
            return item;
        }

        public ProductCategory? Delete(ProductCategory item)
        {
            _productCategories.Remove(item);
            return item;
        }

        public ProductCategory? Update(ProductCategory item)
        {
            var existing = _productCategories.FirstOrDefault(pc => pc.Id == item.Id);
            if (existing != null)
            {
                existing.ProductId = item.ProductId;
                existing.CategoryId = item.CategoryId;
            }
            return existing;
        }

        public List<ProductCategory> GetAllOnGroceryListId(int groceryListId)
        {
            return _productCategories.Where(pc => pc.CategoryId == groceryListId).ToList();
        }
    }
}
