using System.Windows;
using JournalWPF.ViewModels;
namespace JournalWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel mainVM)
        {
            InitializeComponent();
            this.DataContext = mainVM;
        }
    }
}