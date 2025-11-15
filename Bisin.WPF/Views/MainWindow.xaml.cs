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
using Bisin.WPF.ViewModels;

namespace Bisin.WPF.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainWindowViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;

            this.AddHandler(System.Windows.Controls.Control.MouseDoubleClickEvent, new MouseButtonEventHandler(OnDoubleClick), true);
        }

        private void OnDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainWindowViewModel vm)
            {
                if (vm.SelectedMotorcycle != null)
                {
                    vm.EditCommand.Execute(null);
                }
            }
        }
    }
}
