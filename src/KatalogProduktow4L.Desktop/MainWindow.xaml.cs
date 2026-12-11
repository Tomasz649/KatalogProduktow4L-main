
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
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
            FiltrKategoriiComboBox.ItemsSource = new[] { "Wszystkie" }
                .Concat(produkty.Select(p => p.Kategoria).Where(k => !string.IsNullOrWhiteSpace(k)).Distinct())
                .ToList();
            FiltrKategoriiComboBox.SelectedIndex = 0;
            OdswiezListe();
            OdswiezPodsumowanie();
        }

        private void ProductsListBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Produkt produkt)
            {
                DetailsTextBlock.Text = produkt.Opis();
                NameTextBox.Text = produkt.Nazwa;
                CategoryComboBox.Text = produkt.Kategoria;
                QuantityTextBox.Text = produkt.Ilosc.ToString();
                PriceTextBox.Text = produkt.Cena.ToString("N2");
                AdditionalTextBlock.Text = produkt switch
                {
                    Accessory akcesorium => $"Kolor: {akcesorium.Kolor}",
                    Podzespol podzespol => $"Producent: {podzespol.Producent}",
                    _ => string.Empty
                };
            }
            else
            {
                DetailsTextBlock.Text = "";
                NameTextBox.Clear();
                CategoryComboBox.Text = "";
                QuantityTextBox.Clear();
                PriceTextBox.Clear();
                AdditionalTextBlock.Text = "";
            }
        }

        private void FiltrKategoriiComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (produkty != null)
                OdswiezListe();
        }

        private void OdswiezListe()
        {
            string? kategoria = FiltrKategoriiComboBox.SelectedItem as string;
            ProductsListBox.ItemsSource = FiltrKatalogu.PoKategorii(produkty, kategoria);
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            string nazwa = NewNameTextBox.Text.Trim();
            string kategoria = NewCategoryComboBox.Text.Trim();
            string? blad = WalidatorProduktu.Sprawdz(
                nazwa,
                NewPriceTextBox.Text,
                NewQuantityTextBox.Text,
                kategoria);

            if (blad != null)
            {
                MessageBox.Show(blad, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            double.TryParse(NewPriceTextBox.Text, out double cena);
            int.TryParse(NewQuantityTextBox.Text, out int ilosc);

            Produkt nowyProdukt = ProduktRadioButton.IsChecked == true
                ? new Produkt()
                : PodzespolRadioButton.IsChecked == true
                    ? new Podzespol()
                    : AkcesoriumRadioButton.IsChecked == true
                        ? new Accessory()
                        : new Usluga();

            nowyProdukt.Nazwa = nazwa;
            nowyProdukt.Cena = cena;
            nowyProdukt.Kategoria = kategoria;
            nowyProdukt.Ilosc = ilosc;

            if (nowyProdukt is Accessory akcesorium)
                akcesorium.Kolor = NewColorTextBox.Text.Trim();
            else if (nowyProdukt is Podzespol podzespol)
                podzespol.Producent = NewProducerTextBox.Text.Trim();
            else if (nowyProdukt is Usluga usluga)
                usluga.Producent = NewProducerTextBox.Text.Trim();

            produkty.Add(nowyProdukt);
            OdswiezListe();
            OdswiezPodsumowanie();
            NewNameTextBox.Clear();
            NewPriceTextBox.Clear();
            NewQuantityTextBox.Clear();
            NewColorTextBox.Clear();
            NewProducerTextBox.Clear();
            NewCategoryComboBox.SelectedIndex = -1;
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
                OdswiezListe();
                OdswiezPodsumowanie();
                ProductsListBox.SelectedItem = null;
            }
        }

        private void OdswiezPodsumowanie()
        {
            ProductCountTextBlock.Text = produkty.Count.ToString();
            WarehouseValueTextBlock.Text = Magazyn.ObliczWartoscMagazynu(produkty.ToList()).ToString("N2") + " zł";
        }
    }
}
