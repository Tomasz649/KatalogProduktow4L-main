using KatalogProduktow4L.Core;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;

namespace KatalogProduktow4L.Mobile
{
    public partial class MainPage : ContentPage
    {
        private readonly List<Produkt> bazaProduktow;
        public ObservableCollection<Produkt> Produkty { get; set; }

        public MainPage()
        {
            bazaProduktow = ProduktStorage.Wczytaj();
            if (bazaProduktow.Count == 0)
            {
                bazaProduktow.Add(new Produkt { Nazwa = "Produkt1", Cena = 10.0, Kategoria = "Kategoria1", Ilosc = 5 });
                bazaProduktow.Add(new Produkt { Nazwa = "Produkt2", Cena = 20.0, Kategoria = "Kategoria2", Ilosc = 3 });
            }
            Produkty = new ObservableCollection<Produkt>();
            InitializeComponent();
            BindingContext = this;
            searchEntry.Text = Preferences.Default.Get("ostatniaFraza", string.Empty);
            OdswiezListe();
        }

        private void SearchEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            Preferences.Default.Set("ostatniaFraza", e.NewTextValue ?? string.Empty);
            OdswiezListe();
        }

        private void DodajProdukt_Clicked(object sender, EventArgs e)
        {
            errorLabel.IsVisible = false;

            string nazwa = nazwaEntry.Text?.Trim() ?? string.Empty;
            string iloscTekst = iloscEntry.Text?.Trim() ?? string.Empty;
            string? blad = WalidatorProduktu.Sprawdz(
                nazwa,
                cenaEntry.Text ?? string.Empty,
                iloscTekst,
                kategoriaPicker.SelectedItem as string);
            if (blad != null)
            {

                PokazBlad(blad);
                return;
            }

            double.TryParse(cenaEntry.Text, out double cena);
            int.TryParse(iloscTekst, out int ilosc);
            string kategoria = (string)kategoriaPicker.SelectedItem;

            //tworzymy nową instancję produktu
            Produkt nowyProdukt = new Produkt
            {
                Nazwa = nazwa,
                Cena = cena,
                Kategoria = kategoria,
                Ilosc = ilosc
            };
            bazaProduktow.Add(nowyProdukt);
            ZapiszProdukty();
            OdswiezListe();
            infoLabel.IsVisible = true;
            infoLabel.Text = $"Dodano produkt: {nowyProdukt.Nazwa}";

            nazwaEntry.Text = string.Empty;
            cenaEntry.Text = string.Empty;
            iloscEntry.Text = string.Empty;
            kategoriaPicker.SelectedItem = null;
        }

        private void PokazBlad(string komunikat)
        {
            errorLabel.Text = komunikat;
            errorLabel.IsVisible = true;
        }
        private async void UsunProdukt_Clicked(object sender, EventArgs e)
        {
            if (productsCollectionView.SelectedItem is not Produkt wybranyProdukt)
            {
                await DisplayAlert("Usuń", "Najpierw zaznacz produkt na liście.", "OK");
                return;
            }

            bool potwierdzenie = await DisplayAlert(
                "Potwierdzenie",
                $"Usunąć produkt „{wybranyProdukt.Nazwa}”?",
                "Tak",
                "Nie");
            if (!potwierdzenie)
                return;

            bazaProduktow.Remove(wybranyProdukt);
            ZapiszProdukty();
            productsCollectionView.SelectedItem = null;
            OdswiezListe();
        }

        private void ZapiszProdukty() => ProduktStorage.Zapisz(bazaProduktow);

        private void OdswiezListe()
        {
            var wyniki = Produkt.Szukaj(bazaProduktow, searchEntry.Text?.Trim() ?? string.Empty);

            Produkty.Clear();
            foreach (var produkt in wyniki)
            {
                Produkty.Add(produkt);
            }
            countLabel.Text = $"Liczba produktów: {wyniki.Count}";
        }
        private async void Szczegoly_Clicked(object sender, EventArgs e)
        {
            if (productsCollectionView.SelectedItem is Produkt wybrany)
            {
                await Navigation.PushAsync(new SzczegolyPage(wybrany,
                    produkt => 
                    {
                        bazaProduktow.Remove(produkt);
                        ZapiszProdukty();
                        OdswiezListe();
                    },
                    produkt =>
                    {
                        ZapiszProdukty();
                        OdswiezListe();
                    }));
            }
            else
            {
                await DisplayAlertAsync("Brak wyboru", "Najpierw zaznacz produkt na liście.", "OK");
            }
        }

        // PushAsync przekazuje produkt bezpośrednio do konstruktora strony.
        // Shell tworzy stronę na podstawie trasy, a produkt przekazuje w słowniku.
        // Przy większej aplikacji wybrałbym Shell, bo centralizuje trasy i upraszcza
        // nawigowanie między wieloma stronami.
        private async void SzczegolyShell_Clicked(object sender, EventArgs e)
        {
            if (productsCollectionView.SelectedItem is Produkt wybrany)
            {
                await Shell.Current.GoToAsync(nameof(SzczegolyPage), new Dictionary<string, object>
                {
                    ["Produkt"] = wybrany
                });
            }
            else
            {
                await DisplayAlertAsync("Brak wyboru", "Najpierw zaznacz produkt na liście.", "OK");
            }
        }

    }
}
