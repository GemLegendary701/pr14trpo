using pr12trpo.Services;
using System.Configuration;
using System.Data;
using System.Windows;

namespace pr12trpo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var temp = new RoleService();
        }
    }

}
