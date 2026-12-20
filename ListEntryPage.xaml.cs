using PrecupanuAlexiaLab7.Data;
using PrecupanuAlexiaLab7.Models;

namespace PrecupanuAlexiaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    int searchVersion;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadShopListsAsync();
    }

    async Task LoadShopListsAsync()
    {
        int version = ++searchVersion;

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            var lists = await service.SearchShopListsAsync(
                searchBar.Text ?? string.Empty);

            if (version == searchVersion)
                collectionView.ItemsSource = lists;
        }
        catch (HttpRequestException ex)
        {
            if (version == searchVersion)
                await DisplayAlertAsync("Eroare",
                    $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync();
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadShopListsAsync();
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}