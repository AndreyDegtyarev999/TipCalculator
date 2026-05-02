using Avalonia.Controls;
using TipCalculator.ViewModels;

namespace TipCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new TipCalculatorViewModel();
        }
    }
}