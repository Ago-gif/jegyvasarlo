using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace jegyvasarlo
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

        private void szamitas_Click(object sender, RoutedEventArgs e)
        {
            int osszeg = 0;
            
            string jegyekStr = jegyekbox.Text;
            if (!Regex.IsMatch(jegyekStr, @"^\d+$"))
            {
                MessageBox.Show("Csak számot adhatsz meg!",
                    "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            int jegyek = int.Parse(jegyekbox.Text);
            if (jegyek < 1)
            {
                MessageBox.Show("Érvénytelen jegyszám!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (eloadasbox.SelectedIndex == -1)
            {
                MessageBox.Show("Válassz előadást!", "Hiba",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            osszeg = jegyek * 4000;
            osszegtext.Text = osszeg.ToString() + " Ft";
        }

        private void vasarlas_Click(object sender, RoutedEventArgs e)
        {
            string nev = nevbox.Text.Trim();
            string email = emailbox.Text.Trim();
            string jegyekStr = jegyekbox.Text.Trim();
            string eloadas = eloadasbox.Text;
            int jegyek = int.Parse(jegyekbox.Text);

            if (!Regex.IsMatch(nev, @"^[A-Za-zÁÉÍÓÖŐÚÜŰáéíóöőúüű\s]{3,}$"))
            {
                MessageBox.Show("A név legalább 3 karakter legyen és csak betűket tartalmazhat!",
                    "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Érvénytelen email cím!", "Hiba",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            szamitas_Click(sender, e);

            if (eloadasbox.SelectedIndex == -1)
            {
                MessageBox.Show("Válassz előadást!", "Hiba",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int oszzeg = jegyek * 4000;

            Userhelper.SaveUser(nev, email, eloadas, jegyek, oszzeg);

            MessageBox.Show("Sikeres vásárlás!");
            vasarlas ujvasarlas = new vasarlas();
            ujvasarlas.ShowDialog();
            this.Close();



        }
    }
}