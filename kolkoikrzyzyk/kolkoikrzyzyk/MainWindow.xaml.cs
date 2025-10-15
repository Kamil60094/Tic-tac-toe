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

namespace kolkoikrzyzyk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        Random losowa1 = new Random();
        int ruchgracza = 0;
        int liczbaruchow = 0;
        bool sprawdzeniewygranej;

        string zasady = "Gracze stawiają na przemian kółko i krzyżyk. Gdy któryś z graczy stworzy linię trzech krzyżyków lub trzech kółek, przekreśla ją i zostaje zwycięzcą.";
        char[,] tablica = new char[3, 3];

        public void wygrana()
        {
            int wx = int.Parse(wynikx.Content.ToString());
            int wo = int.Parse(wyniko.Content.ToString());

            if (tablica[0, 0] == 'X' && tablica[0, 1] == 'X' && tablica[0, 2] == 'X' ||
               tablica[1, 0] == 'X' && tablica[1, 1] == 'X' && tablica[1, 2] == 'X' ||
               tablica[2, 0] == 'X' && tablica[2, 1] == 'X' && tablica[2, 2] == 'X' ||
               tablica[0, 0] == 'X' && tablica[1, 0] == 'X' && tablica[2, 0] == 'X' ||
               tablica[0, 1] == 'X' && tablica[1, 1] == 'X' && tablica[2, 1] == 'X' ||
               tablica[0, 2] == 'X' && tablica[1, 2] == 'X' && tablica[2, 2] == 'X' ||
               tablica[0, 0] == 'X' && tablica[1, 1] == 'X' && tablica[2, 2] == 'X' ||
               tablica[0, 2] == 'X' && tablica[1, 1] == 'X' && tablica[2, 0] == 'X')
            {
                wx++;
                sprawdzeniewygranej = true;
                wynikx.Content = wx;
                wtoku.Visibility = Visibility.Hidden;
                wygranie.Visibility = Visibility.Visible;
                MessageBox.Show("Wygrywa X:", "Wynik gry");
                p1.IsEnabled = false;
                p2.IsEnabled = false;
                p3.IsEnabled = false;
                p4.IsEnabled = false;
                p5.IsEnabled = false;
                p6.IsEnabled = false;
                p7.IsEnabled = false;
                p8.IsEnabled = false;
                p9.IsEnabled = false;
            }
            else if (tablica[0, 0] == 'O' && tablica[0, 1] == 'O' && tablica[0, 2] == 'O' ||
                tablica[1, 0] == 'O' && tablica[1, 1] == 'O' && tablica[1, 2] == 'O' ||
                tablica[2, 0] == 'O' && tablica[2, 1] == 'O' && tablica[2, 2] == 'O' ||
                tablica[0, 0] == 'O' && tablica[1, 0] == 'O' && tablica[2, 0] == 'O' ||
                tablica[0, 1] == 'O' && tablica[1, 1] == 'O' && tablica[2, 1] == 'O' ||
                tablica[0, 2] == 'O' && tablica[1, 2] == 'O' && tablica[2, 2] == 'O' ||
                tablica[0, 0] == 'O' && tablica[1, 1] == 'O' && tablica[2, 2] == 'O' ||
                tablica[0, 2] == 'O' && tablica[1, 1] == 'O' && tablica[2, 0] == 'O')
            {
                wo++;
                sprawdzeniewygranej = true;
                wyniko.Content = wo;
                wtoku.Visibility = Visibility.Hidden;
                wygranie.Visibility = Visibility.Visible;
                MessageBox.Show("Wygrywa O:", "Wynik gry");
                p1.IsEnabled = false;
                p2.IsEnabled = false;
                p3.IsEnabled = false;
                p4.IsEnabled = false;
                p5.IsEnabled = false;
                p6.IsEnabled = false;
                p7.IsEnabled = false;
                p8.IsEnabled = false;
                p9.IsEnabled = false;
            }
            if (liczbaruchow == 9 && sprawdzeniewygranej == false) 
            {
                MessageBox.Show("Remis!", "Wynik gry");

                wtoku.Visibility = Visibility.Hidden;
                wygranie.Visibility = Visibility.Visible;

                p1.IsEnabled = false;
                p2.IsEnabled = false;
                p3.IsEnabled = false;
                p4.IsEnabled = false;
                p5.IsEnabled = false;
                p6.IsEnabled = false;
                p7.IsEnabled = false;
                p8.IsEnabled = false;
                p9.IsEnabled = false;
            }
        }

        private void Zasady(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(zasady, "Zasady gry", MessageBoxButton.OK, MessageBoxImage.Question);
        }

        private void Nowa(object sender, RoutedEventArgs e)
        {
            int liczba = losowa1.Next(2);
            if (liczba == 0)
            {
                ruchgracza = 0;
            }
            else
            {
                ruchgracza = 1;
            }
            p1.Content = "";
            p2.Content = "";
            p3.Content = "";
            p4.Content = "";
            p5.Content = "";
            p6.Content = "";
            p7.Content = "";
            p8.Content = "";
            p9.Content = "";
            tablica[0, 0] = ' ';
            tablica[0, 1] = ' ';
            tablica[0, 2] = ' ';
            tablica[1, 0] = ' ';
            tablica[1, 1] = ' ';
            tablica[1, 2] = ' ';
            tablica[2, 0] = ' ';
            tablica[2, 1] = ' ';
            tablica[2, 2] = ' ';
            p1.IsEnabled = true;
            p2.IsEnabled = true;
            p3.IsEnabled = true;
            p4.IsEnabled = true;
            p5.IsEnabled = true;
            p6.IsEnabled = true;
            p7.IsEnabled = true;
            p8.IsEnabled = true;
            p9.IsEnabled = true;
            wtoku.Visibility = Visibility.Visible;
            wygranie.Visibility = Visibility.Hidden;
            liczbaruchow = 0;
        }


        private void pole1(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p1.Content = "X";
                ruchgracza = 1;
                tablica[0, 0] = 'X';
            }
            else
            {
                p1.Content = "O";
                ruchgracza = 0;
                tablica[0, 0] = 'O';
            }
            liczbaruchow += 1;
            p1.IsEnabled = false;
            wygrana();
        }

        private void pole2(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p2.Content = "X";
                ruchgracza = 1;
                tablica[0, 1] = 'X';
            }
            else
            {
                p2.Content = "O";
                ruchgracza = 0;
                tablica[0, 1] = 'O';
            }
            liczbaruchow += 1;
            p2.IsEnabled = false;
            wygrana();
        }

        private void pole3(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p3.Content = "X";
                ruchgracza = 1;
                tablica[0, 2] = 'X';
            }
            else
            {
                p3.Content = "O";
                ruchgracza = 0;
                tablica[0, 2] = 'O';
            }
            liczbaruchow += 1;
            p3.IsEnabled = false;
            wygrana();
        }

        private void pole4(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p4.Content = "X";
                ruchgracza = 1;
                tablica[1, 0] = 'X';
            }
            else
            {
                p4.Content = "O";
                ruchgracza = 0;
                tablica[1, 0] = 'O';
            }
            liczbaruchow += 1;
            p4.IsEnabled = false;
            wygrana();
        }

        private void pole5(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p5.Content = "X";
                ruchgracza = 1;
                tablica[1, 1] = 'X';
            }
            else
            {
                p5.Content = "O";
                ruchgracza = 0;
                tablica[1, 1] = 'O';
            }
            liczbaruchow += 1;
            p5.IsEnabled = false;
            wygrana();
        }

        private void pole6(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p6.Content = "X";
                ruchgracza = 1;
                tablica[1, 2] = 'X';
            }
            else
            {
                p6.Content = "O";
                ruchgracza = 0;
                tablica[1, 2] = 'O';
            }
            liczbaruchow += 1;
            p6.IsEnabled = false;
            wygrana();
        }

        private void pole7(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p7.Content = "X";
                ruchgracza = 1;
                tablica[2, 0] = 'X';
            }
            else
            {
                p7.Content = "O";
                ruchgracza = 0;
                tablica[2, 0] = 'O';
            }
            liczbaruchow += 1;
            p7.IsEnabled = false;
            wygrana();
        }

        private void pole8(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p8.Content = "X";
                ruchgracza = 1;
                tablica[2, 1] = 'X'; 
            }
            else
            {
                p8.Content = "O";
                ruchgracza = 0;
                tablica[2, 1] = 'O';
            }
            liczbaruchow += 1;
            p8.IsEnabled = false;
            wygrana();
        }

        private void pole9(object sender, RoutedEventArgs e)
        {
            if (ruchgracza == 0)
            {
                p9.Content = "X";
                ruchgracza = 1;
                tablica[2, 2] = 'X';
            }
            else
            {
                p9.Content = "O";
                ruchgracza = 0;
                tablica[2, 2] = 'O';
            }
            liczbaruchow += 1;
            p9.IsEnabled = false;
            wygrana();
        }
    }
}
