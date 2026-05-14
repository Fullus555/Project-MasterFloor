using MasterFloor.Models;
using MasterFloor.Services;
using System.Collections.ObjectModel;

namespace MasterFloor.Views;

[QueryProperty(nameof(PartnerId), "partnerId")]
public partial class PartnerHistoryPage : ContentPage
{
    private readonly ApiService _api = new();

    public ObservableCollection<PartnerHistoryItem>
        History
    { get; set; } = new();

    private int partnerId;

    public int PartnerId
    {
        get => partnerId;
        set
        {
            partnerId = value;

            LoadHistory();
        }
    }

    public PartnerHistoryPage()
    {
        InitializeComponent();

        BindingContext = this;
    }

    private async void LoadHistory()
    {
        try
        {
            var items =
                await _api.GetPartnerHistory(
                    PartnerId);

            History.Clear();

            foreach (var item in items)
            {
                History.Add(item);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ошибка",
                ex.Message,
                "OK");
        }
    }
}