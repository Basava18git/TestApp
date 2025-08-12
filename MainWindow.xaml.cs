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
using TestApp.Model;
using TestApp.ViewModels;

namespace TestApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ViewModel _viewModel;
       // private SumClickEvent sumClickEvent;
        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new ViewModel(this);
           // sumClickEvent = new SumClickEvent(this);
        }
        
        

        private void tglecolor_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.colorTrigger();
        }

        private void geneSum_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.SumGenerator();
        }
    }
}