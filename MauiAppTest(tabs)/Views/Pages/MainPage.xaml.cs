
using MauiAppTest.ViewModels;

namespace MauiAppTest.Views.Pages
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is MainViewModel vm)
            {
                vm.PropertyChanged += async (s, e) =>
                {
                    if (e.PropertyName == nameof(vm.SelectedViewIndex) && vm.IsTabTapped)
                    {
                        vm.IsTabTapped = false;

                        bool goingRight = vm.SelectedViewIndex > vm.PreviousTabIndex;
                        double startX = goingRight ? Width : -Width;

                        TabCarousel.TranslationX = startX;
                        TabCarousel.Opacity = 0.75;

                        await Task.WhenAll(
                            TabCarousel.TranslateToAsync(0, 0, 200, Easing.CubicOut),
                            TabCarousel.FadeToAsync(1, 200)
                        );
                    }
                };
            }
        }

        private void OnTabTapped(object sender, SelectedPositionChangedEventArgs e)
        {
            if (BindingContext is MainViewModel vm)
                vm.IsTabTapped = true;
        }

    }
}
