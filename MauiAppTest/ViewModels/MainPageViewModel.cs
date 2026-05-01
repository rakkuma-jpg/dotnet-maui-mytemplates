using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace MauiAppTest.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        private bool _isSyncing = false;
        public bool IsTabTapped { get; set; } = false;

        [ObservableProperty]
        private int selectedTabIndex;

        [ObservableProperty]
        private int selectedViewIndex;
        /*
        partial void OnSelectedTabIndexChanged(int value)
        {
            if (_isSyncing) return;
            _isSyncing = true;
            SelectedViewIndex = value;
            _isSyncing = false;
        }
        */
        partial void OnSelectedTabIndexChanged(int value)
        {
            // Tab was tapped — this fires first on tap
            IsTabTapped = true;
            if (_isSyncing) return;
            _isSyncing = true;
            SelectedViewIndex = value;
            _isSyncing = false;
        }
        /*
        partial void OnSelectedViewIndexChanged(int value)
        {
            if (_isSyncing) return;
            _isSyncing = true;
            SelectedTabIndex = value;
            _isSyncing = false;
        }
        */
        partial void OnSelectedViewIndexChanged(int value)
        {
            // Carousel was swiped — this fires first on swipe
            // IsTabTapped is still false here since tab wasn't tapped
            if (_isSyncing) return;
            _isSyncing = true;
            SelectedTabIndex = value;
            _isSyncing = false;
            IsTabTapped = false;
        }

        [RelayCommand]
        private void OnTabTapped()
        {

        }

        // Just data, no UI objects here!
        public ObservableCollection<string> TabNames { get; } = new()
        {
            "Home", "Recipes", "Chatbot", "Notifications", "Profile"
        };
    }
}
