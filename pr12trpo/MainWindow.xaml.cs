using pr12trpo.Pages;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr12trpo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MainPage());
            MainFrame.Navigated += MainFrame_Navigated;
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is MainPage mainPage)
            {
                mainPage.Service.Refresh();
            }
        }

        private void GoToMainPage(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
        }

        private void GoToRolesPage(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RoleListPage());
        }

        private void GoToInterestGroupsPage(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new InterestGroupsPage());
        }
    }
}