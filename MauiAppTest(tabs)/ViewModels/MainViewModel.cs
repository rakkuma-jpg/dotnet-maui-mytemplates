using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace MauiAppTest.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private bool _isSyncing = false;
        public bool IsTabTapped { get; set; } = false;
        public int PreviousTabIndex { get; set; } = 0;

        [ObservableProperty]
        private int selectedTabIndex;

        [ObservableProperty]
        private int selectedViewIndex;

        partial void OnSelectedTabIndexChanged(int value)
        {
            IsTabTapped = true;
            if (_isSyncing) return;
            _isSyncing = true;
            PreviousTabIndex = SelectedViewIndex;
            SelectedViewIndex = value;
            _isSyncing = false;
        }
        partial void OnSelectedViewIndexChanged(int value)
        {
            if (_isSyncing) return;
            _isSyncing = true;
            SelectedTabIndex = value;
            _isSyncing = false;
            IsTabTapped = false;
        }

        // Just data, no UI objects here!
        public ObservableCollection<string> TabNames { get; } = new()
        {
            "Home", "Recipes", "Chatbot", "Notifications", "Profile"
        };
    }
}
