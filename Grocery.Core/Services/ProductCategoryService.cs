using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;

namespace Grocery.Core.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productcategoryRepository;

        public ProductCategoryService(IProductCategoryRepository productcategoryRepository)
        {
            _productcategoryRepository = productcategoryRepository;
        }

        public List<ProductCategory> GetAll()
        {
            return _productcategoryRepository.GetAll();
        }

        public ProductCategory Add(ProductCategory item)
        {
            throw new NotImplementedException();
        }

        public ProductCategory? Delete(ProductCategory item)
        {
            throw new NotImplementedException();
        }

        public ProductCategory? Get(int id)
        {
            throw new NotImplementedException();
        }

        public ProductCategory? Update(ProductCategory item)
        {
            return _productcategoryRepository.Update(item);
        }
    }
}
