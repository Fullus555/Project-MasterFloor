using MasterFloor.Models;
using MasterFloor.ViewModels;
using MasterFloor.Views;

namespace MasterFloor;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        BindingContext =
            new PartnersViewModel();
    }

    private async void OnAddClicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new PartnerPage());
    }

    private async void OnPartnerTapped(
        object sender,
        TappedEventArgs e)
    {
        var partner =
            e.Parameter as PartnerDisplay;

        if (partner == null)
            return;

        var editPartner = new Partner
        {
            IdPartner = partner.IdPartner,
            NameOfPartner = partner.NameOfPartner,
            Director = partner.Director,
            Telephone = partner.Telephone,
            Rating = partner.Rating,
            TypeOfPartner = partner.TypeOfPartner
        };

        await Shell.Current.GoToAsync(
            nameof(PartnerPage),
            new Dictionary<string, object>
            {
                ["partner"] = editPartner
            });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        BindingContext =
            new PartnersViewModel();
    }

 
    private async void OnHistoryClicked(
    object sender,
    EventArgs e)
    {
        var button = sender as Button;

        var partner =
            button.CommandParameter as PartnerDisplay;

        if (partner == null)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(PartnerHistoryPage)}?partnerId={partner.IdPartner}");
    }
}