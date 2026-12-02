using KatalogProduktow4L.Core;

namespace SzczegolyPage;

public partial class MainPage : ContentPage
{
    public MainPage()
        : this(new Produkt { Nazwa = "Produkt przykładowy", Kategoria = "Brak kategorii" })
    {
    }

    // strona dostaje produkt z zewnątrz - to jest "przekazanie danych"
    public MainPage(Produkt produkt)
    {
        InitializeComponent();
        BindingContext = produkt;          // etykiety z {Binding ...} czytają z tego obiektu
        opisLabel.Text = produkt.Opis();   // Opis() wywołany na konkretnym obiekcie
    }

    private async void OnCounterClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Produkt", (BindingContext as Produkt)?.Opis() ?? "Brak produktu", "OK");
    }
}