using System.Text;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ariketa1_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int i = 0;
        string uno;
        string dos;
        string tres;
        string cuatro;
        string cinco;
        public MainWindow()
        {
            InitializeComponent();
        }
        public void union(object sender, RoutedEventArgs e)
        {
            switch (i) {
            case 0:
                    uno = text.Text;
                    frase1.IsEnabled = false; 
                    frase2.IsEnabled = true;
                    text.Text = "";
                    i++;
                    break;
                case 1:
                    dos = text.Text;
                    frase2.IsEnabled = false;
                    frase3.IsEnabled = true;
                    text.Text = "";
                    i++;
                    break;
                case 2:
                    tres = text.Text;
                    frase3.IsEnabled = false;
                    frase4.IsEnabled = true;
                    text.Text = "";
                    i++;
                    break;
                case 3:
                    cuatro = text.Text;
                    frase4.IsEnabled = false;
                    frase5.IsEnabled = true;
                    text.Text = "";
                    i++;
                    break;
                case 4:
                    cinco = text.Text;
                    frase5.IsEnabled = false;
                    unir.IsEnabled = true;
                    text.Text = "";
                    i++;
                    break;
                case 5:
                    text.Text = uno + dos + tres + cuatro + cinco;
                    unir.IsEnabled = false;
                    i++;
                    break;
            }
            
        }
        public void limpia(object sender, RoutedEventArgs e)
        {
            text.Text = "";
            frase1.IsEnabled = true;
            i = 0;
            
        }
        public void sal(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    }
}