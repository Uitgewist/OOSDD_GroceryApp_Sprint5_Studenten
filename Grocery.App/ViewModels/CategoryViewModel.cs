using System.Collections.ObjectModel;
using System.Windows.Input;
using Grocery.App.Views;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using Microsoft.Maui.Controls;

namespace Grocery.App.ViewModels
{
    public class CategoriesViewModel : BaseViewModel
    {
        private readonly ICategoryService _categoryService;
        public ObservableCollection<Category> Categories { get; } = new();

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value) && value != null)
                {
                    // Navigate when a category is selected
                    NavigateToProductsCommand.Execute(null);
                }
            }
        }

        public ICommand LoadCategoriesCommand { get; }
        public ICommand NavigateToProductsCommand { get; }

        public CategoriesViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;

            LoadCategoriesCommand = new Command(LoadCategories);
            NavigateToProductsCommand = new Command(async () => await NavigateToProducts());

            // Load categories on initialization
            LoadCategories();
        }

        private void LoadCategories()
        {
            Categories.Clear();
            var items = _categoryService.GetAll();
            foreach (var item in items)
            {
                Categories.Add(item);
            }
        }

        private async System.Threading.Tasks.Task NavigateToProducts()
        {
            if (SelectedCategory == null)
                return;

            // Navigate and pass the selected category as a parameter
            await Shell.Current.GoToAsync(nameof(ProductCategoriesView), true, new Dictionary<string, object>
            {
                { "Category", SelectedCategory }
            });
        }
    }
}
