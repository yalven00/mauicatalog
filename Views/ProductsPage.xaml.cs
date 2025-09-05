namespace MauiAppCatalog.Views;
using MauiAppCatalog.ViewModels;


public partial class ProductsPage : ContentPage
{

        public ProductsPage(ProductsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ((ProductsViewModel)BindingContext).LoadDataAsync();
    }
}