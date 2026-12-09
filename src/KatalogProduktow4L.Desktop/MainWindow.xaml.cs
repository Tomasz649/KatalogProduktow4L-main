
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using KatalogProduktow4L.Core;

namespace KatalogProduktow4L.Desktop
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Produkt> produkty;

        public MainWindow()
        {
            
            InitializeComponent();
            produkty = new ObservableCollection<Produkt>
            {
                new Podzespol
                {
                    Nazwa = "Procesor Intel Core i9",
                    Producent = "Intel",
                    Cena = 1500,
                    Kategoria = "Podzespoły",
                    Ilosc = 10
                },
                new Accessory
                {
                    Nazwa = "Myszka Logitech",
                    Cena = 100,
                    Kategoria = "Akcesoria",
                    Ilosc = 50,
                    Kolor = "Czarny"
                },
                new Usluga
                {
                    Nazwa = "Instalacja systemu Windows",
                    Cena = 200,
                    Kategoria = "Usługi",
                    Ilosc = 1,
                    Producent = "Serwis"
                }
            };


            ProductsListBox.ItemsSource = produkty;
            NewCategoryComboBox.ItemsSource = new[] { "Elektronika", "Odzież", "Jedzenie" };
        }

        private void ProductsListBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Produkt produkt)
            {
                DetailsTextBlock.Text = produkt.Opis();
            }
            else
            {
                DetailsTextBlock.Text = "";
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(NewCategoryComboBox.Text) ||
                !double.TryParse(NewPriceTextBox.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var cena) || cena < 0 ||
                !int.TryParse(NewQuantityTextBox.Text, out var ilosc) || ilosc < 0)
            {
                MessageBox.Show("Wprowadź poprawną nazwę, kategorię, cenę i ilość.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Produkt nowyProdukt = ProduktRadioButton.IsChecked == true
                ? new Produkt()
                : PodzespolRadioButton.IsChecked == true
                    ? new Podzespol()
                    : AkcesoriumRadioButton.IsChecked == true
                        ? new Accessory()
                        : new Usluga();

            nowyProdukt.Nazwa = NewNameTextBox.Text.Trim();
            nowyProdukt.Cena = cena;
            nowyProdukt.Kategoria = NewCategoryComboBox.Text;
            nowyProdukt.Ilosc = ilosc;

            produkty.Add(nowyProdukt);
            ProductsListBox.Items.Refresh();
            NewNameTextBox.Clear();
            NewPriceTextBox.Clear();
            NewQuantityTextBox.Clear();
        }

        private void UsunButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is not Produkt wybrany)
            {
                MessageBox.Show(
                    "Najpierw zaznacz produkt na liście.",
                    "Usuń",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var odpowiedz = MessageBox.Show(
                $"Usunąć „{wybrany.Nazwa}”?",
                "Potwierdź",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (odpowiedz == MessageBoxResult.Yes)
            {
                produkty.Remove(wybrany);
                ProductsListBox.SelectedItem = null;
            }
        }
    }
}
