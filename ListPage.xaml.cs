using IgnatTeodoraLab7.Data;
using IgnatTeodoraLab7.Models;
using SQLite;

namespace IgnatTeodoraLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Primește parametrii transmiși prin GoToAsync
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        if (!decimal.TryParse(budgetEntry.Text, out var budget) || budget <= 0)
        {
            await DisplayAlertAsync("Date incorecte",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }
        slist.Budget = budget;

        slist.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            // descrierea trebuie să fie unică (atributul [Unique])
            await DisplayAlertAsync("Eroare",
                "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o listă nouă, nesalvată (ID = 0), nu există încă în baza de date
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}