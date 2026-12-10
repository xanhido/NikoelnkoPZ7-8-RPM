using Avalonia.Controls;
using Avalonia.Interactivity;
using RestaurantAuth.Views;

namespace RestaurantAuth
{
    public partial class MainWindow : Window
    {
        // таймер в памяти чтобы не сьросилось при выходе входе
        private readonly AuthoView _authoView;

        public MainWindow()
        {
            InitializeComponent();
            _authoView = new AuthoView(this);
            MainContent.Content = _authoView;
        }

        public void NavigateTo(UserControl page, bool showBackButton = true)
        {
            MainContent.Content = page;
            btnBack.IsVisible = showBackButton;
        }

//8
        public void ReturnToAuthWithNotice(string notice)
        {
            _authoView.ShowExternalNotification(notice);
            NavigateTo(_authoView, false);
        }

        private void btnBack_Click(object? sender, RoutedEventArgs e)
        {

            if (MainContent.Content is MenuView menuView)
            {
                menuView.StopShiftTimer();
            }


            NavigateTo(_authoView, false);
        }
    }
}
