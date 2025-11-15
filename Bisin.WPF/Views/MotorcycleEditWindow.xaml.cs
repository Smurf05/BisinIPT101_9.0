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
    public partial class MotorcycleEditWindow : Window
    {
        public MotorcycleEditWindow(MotorcycleEditViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;

            vm.CloseRequested += () => this.Close();
        }
    }
}