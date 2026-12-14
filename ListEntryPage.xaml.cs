using AndritchiAnaLab7.Data;
using AndritchiAnaLab7.Models;

namespace AndritchiAnaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync(searchBar.Text);
    }

    async Task LoadListsAsync(string? text)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }
        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    async void OnSearchButtonPressed(object? sender, EventArgs e)
    {
        await LoadListsAsync(searchBar.Text);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync(e.NewTextValue);
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadListsAsync(searchBar.Text);
        refreshView.IsRefreshing = false;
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
}