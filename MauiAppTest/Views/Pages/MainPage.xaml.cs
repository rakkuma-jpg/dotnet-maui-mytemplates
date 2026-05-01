
using MauiAppTest.ViewModels;

namespace MauiAppTest.Views.Pages
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel();
        }
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is MainPageViewModel vm)
            {
                vm.PropertyChanged += async (s, e) =>
                {
                    if (e.PropertyName == nameof(vm.SelectedViewIndex) && vm.IsTabTapped)
                    {
                        vm.IsTabTapped = false;
                        TabCarousel.Opacity = 0;
                        await TabCarousel.FadeToAsync(1, 200);
                    }
                };
            }
        }

        private void OnTabTapped(object sender, SelectedPositionChangedEventArgs e)
        {
            if (BindingContext is MainPageViewModel vm)
                vm.IsTabTapped = true;
        }
    }
}
