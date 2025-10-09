using Grocery.Core.Models;
using System.Collections.Generic;

namespace Grocery.Core.Interfaces.Services
{
    public interface ICategoryService
    {
        public List<Category> GetAll();

        public Category Add(Category item);

        public Category? Delete(Category item);

        public Category? Get(int id);

        public Category? Update(Category item);
    }
}

