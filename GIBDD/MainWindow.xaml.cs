using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GIBDD
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
          
        }

        private void WUButton_Click(object sender, RoutedEventArgs e)
        {
            var licensesWindow = new LicensesWindow();
            licensesWindow.Show();
            this.Close();
        }

        private void VehicleEditButton_Click(object sender, RoutedEventArgs e)
        {
            var carsWindow = new CarsWindow();
            carsWindow.Show();
            this.Close();
        }

        private void DriverButton_Click(object sender, RoutedEventArgs e)
        {
            var driverWindow = new DriverWindow();
            driverWindow.Show();
            this.Close();
        }
    }
}
