using System.Configuration;
using System.Data;
using System.Windows;
using System.Globalization;
using System.Threading;

namespace Sistema_Inventario
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            var cultura = new CultureInfo("en-US");

            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;
        }
    }

}
