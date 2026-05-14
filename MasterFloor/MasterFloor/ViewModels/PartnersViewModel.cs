using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MasterFloor.Models;
using MasterFloor.Services;

namespace MasterFloor.ViewModels;

public class PartnersViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;

    public ObservableCollection<PartnerDisplay> Partners
    {
        get;
        set;
    }

    public PartnersViewModel()
    {
        _api = new ApiService();

        Partners = new ObservableCollection<PartnerDisplay>();

        LoadPartners();
    }

    private async void LoadPartners()
    {
        var items = await _api.GetPartners();

        Partners.Clear();

        foreach (var item in items)
            Partners.Add(item);

        OnPropertyChanged(nameof(Partners));
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string name = "")
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(name));
    }
}