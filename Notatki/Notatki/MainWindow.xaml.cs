using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;

namespace Notatki
{
    public partial class MainWindow : Window
    {
        ObservableCollection<ModelNotatki> Notatki =
            new ObservableCollection<ModelNotatki>();

        string SciezkaPliku = "notatki.json";

        public MainWindow()
        {
            InitializeComponent();

            ListaNotatek.ItemsSource = Notatki;

            WczytajNotatki();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            OknoDodawania Okno = new OknoDodawania();

            Okno.Owner = this;

            if (Okno.ShowDialog() == true)
            {
                ModelNotatki NowaNotatka = new ModelNotatki();

                NowaNotatka.Tresc = Okno.TrescNotatki;
                NowaNotatka.DataUtworzenia = DateTime.Now;

                Notatki.Add(NowaNotatka);
            }
        }

        private void Usun_Click(object sender, RoutedEventArgs e)
        {
            var Przycisk = sender as System.Windows.Controls.Button;

            ModelNotatki Notatka = Przycisk.Tag as ModelNotatki;

            if (Notatka != null)
            {
                Notatki.Remove(Notatka);
            }
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog OknoZapisu = new SaveFileDialog();

            OknoZapisu.Filter = "Pliki JSON (*.json)|*.json";
            OknoZapisu.FileName = "notatki.json";
            OknoZapisu.Title = "Zapisz notatki";

            if (OknoZapisu.ShowDialog() == true)
            {
                try
                {
                    string Json = JsonSerializer.Serialize(
                        Notatki,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }
                    );

                    File.WriteAllText(OknoZapisu.FileName, Json);

                    File.WriteAllText(SciezkaPliku, Json);

                    MessageBox.Show("Zapisano notatki!");
                }
                catch
                {
                    MessageBox.Show("Błąd zapisu!");
                }
            }
        }

        private void WczytajNotatki()
        {
            if (File.Exists(SciezkaPliku))
            {
                try
                {
                    string Json = File.ReadAllText(SciezkaPliku);

                    var Wczytane = JsonSerializer.Deserialize<
                        ObservableCollection<ModelNotatki>
                    >(Json);

                    if (Wczytane != null)
                    {
                        foreach (var Notatka in Wczytane)
                        {
                            Notatki.Add(Notatka);
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Błąd wczytywania notatek!");
                }
            }
        }
    }
}
