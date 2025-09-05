using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MauiAppCatalog.Models;
using MauiAppCatalog.Services;

namespace MauiAppCatalog.ViewModels
{
   
    public partial class ProductsViewModel : ObservableObject
    {
        private readonly IDatabaseService _databaseService;

        [ObservableProperty]
        private ObservableCollection<Product> _products;

        [ObservableProperty]
        private ObservableCollection<string> _categories;

        [ObservableProperty]
        private string _selectedCategory;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private Product _selectedProduct;
        public bool isLoading = false;

        public ProductsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            _products = new ObservableCollection<Product>();
            _categories = new ObservableCollection<string>();

            LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
            FilterByCategoryCommand = new AsyncRelayCommand<string>(FilterByCategoryAsync);
        }

        public IAsyncRelayCommand LoadDataCommand { get; }
        public IAsyncRelayCommand<string> FilterByCategoryCommand { get; }

        public async Task LoadDataAsync()
        {
            isLoading = true;

            try
            {
                _products.Clear();
                var products = await _databaseService.GetProductsAsync();

                foreach (var product in products)
                {
                    products.Add(product);
                }

                // Загрузка категорий
                var categories = await _databaseService.GetCategoriesAsync();
                Categories.Clear();
                Categories.Add("Все категории");

                foreach (var category in categories)
                {
                    Categories.Add(category.Name);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Ошибка", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }
        [RelayCommand]
        private async Task NavigateToDetailAsync()
        {
            if (SelectedProduct != null)
            {
                var parameters = new Dictionary<string, object>
        {
            { "ProductId", SelectedProduct.Id }
        };

                await Shell.Current.GoToAsync("productdetail", parameters);
                SelectedProduct = null;
            }
        }
        private async Task FilterByCategoryAsync(string category)
        {
            if (string.IsNullOrEmpty(category) || category == "Все категории")
            {
                await LoadDataAsync();
                return;
            }

            IsLoading = true;

            try
            {
                _products.Clear();
                var products = await _databaseService.GetProductsByCategoryAsync(category);

                foreach (var product in products)
                {
                    products.Add(product);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Ошибка", ex.Message, "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
