using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    public class ProductCategoryViewModel : BaseViewModel
    {
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductService _productService;

        public ObservableCollection<Product> Products { get; set; } = new();

        public ProductCategoryViewModel(IProductCategoryService productCategoryService, IProductService productService)
        {
            _productCategoryService = productCategoryService;
            _productService = productService;

            LoadProducts();
        }

        private void LoadProducts()
        {
            Products.Clear();

            var productCategories = _productCategoryService.GetAll();

            foreach (var pc in productCategories)
            {
                var product = _productService.Get(pc.ProductId);
                if (product != null)
                    Products.Add(product);
            }
        }
    }
}
