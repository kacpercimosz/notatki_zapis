
using System.Windows;

namespace Notatki
{
    public partial class OknoDodawania : Window
    {
        public string TrescNotatki = "";

        public OknoDodawania()
        {
            InitializeComponent();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PoleTresci.Text))
            {
                MessageBox.Show("Wpisz treść notatki!");
                return;
            }

            TrescNotatki = PoleTresci.Text;

            DialogResult = true;
            Close();
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
