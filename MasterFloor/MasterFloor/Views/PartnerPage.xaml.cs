using MasterFloor.Models;
using MasterFloor.Services;

namespace MasterFloor.Views;

[QueryProperty(nameof(Partner), "partner")]
public partial class PartnerPage : ContentPage
{
    private Partner partner;
    public Partner Partner
    {
        get => partner;
        set
        {
            partner = value;

            OnPropertyChanged(nameof(Partner));
            OnPropertyChanged(nameof(PageTitle));

            RatingText =
                Partner.Rating.ToString();

            SelectedType =
                Partner.TypeOfPartner;

            OnPropertyChanged(nameof(RatingText));
            OnPropertyChanged(nameof(SelectedType));
        }
    }

    private async void LoadPartner(int id)
    {
        var api = new ApiService();

        Partner = await api.GetPartner(id);

        RatingText = Partner.Rating.ToString();
        SelectedType = Partner.TypeOfPartner;

        OnPropertyChanged(nameof(Partner));
        OnPropertyChanged(nameof(RatingText));
        OnPropertyChanged(nameof(SelectedType));
    }

    public string SelectedType { get; set; }
    public string RatingText { get; set; }
    public string PageTitle =>
           Partner.IdPartner == 0
           ? "Добавление партнёра"
           : "Редактирование партнёра";

    public PartnerPage()
    {
        InitializeComponent();

        Partner = new Partner();

        BindingContext = this;

        Loaded += PartnerPage_Loaded;
    }
    private bool isLoaded = false;

    private async void PartnerPage_Loaded(object sender, EventArgs e)
    {
        if (isLoaded) // предотвращает повторную загрузку данных!!!!!!!!!!!!!!!!!!!
            return;

        isLoaded = true;

        if (Partner != null &&
            Partner.IdPartner != 0)
        {
            var api = new ApiService();

            Partner = await api.GetPartner( // получение актуальных данных партнера для редактирования
                Partner.IdPartner);
        }
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (Partner != null)
            SelectedType = Partner.TypeOfPartner;
        RatingText = Partner.Rating?.ToString();

        BindingContext = null;
        BindingContext = this;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(
                Partner.NameOfPartner))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите наименование партнёра",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                SelectedType))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Выберите тип партнёра",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                RatingText))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите рейтинг",
                    "OK");

                return;
            }

            if (!long.TryParse(
                RatingText,
                out long ratingValue))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Рейтинг должен содержать только цифры",
                    "OK");

                return;
            }

            if (ratingValue < 0)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Рейтинг не может быть отрицательным",
                    "OK");

                return;
            }

            if (ratingValue > 10)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Рейтинг не может быть больше 10",
                    "OK");

                return;
            }

            Partner.Rating = (int)ratingValue;

            if (string.IsNullOrWhiteSpace(
                Partner.Region))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите регион",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                Partner.City))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите город",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                Partner.Street))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите улицу",
                    "OK");

                return;
            }

            if (Partner.HouseNumber == null)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите номер дома",
                    "OK");

                return;
            }

            if (Partner.Index == null)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите индекс",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                Partner.Tin))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите ИНН",
                    "OK");

                return;
            }

            if (!Partner.Tin.All(char.IsDigit))
            {
                await DisplayAlert(
                    "Ошибка",
                    "ИНН должен содержать только цифры",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                Partner.Director))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите ФИО директора",
                    "OK");

                return;
            }

            if (Partner.Director.Any(char.IsDigit))
            {
                await DisplayAlert(
                    "Ошибка",
                    "ФИО директора не должно содержать цифры",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                Partner.Telephone))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите телефон",
                    "OK");

                return;
            }

            if (Partner.Telephone.StartsWith("+"))
            {
                await DisplayAlert(
                "Ошибка",
                "Телефон не должен содержать знак +",
                "OK");

                return;
            }

            if (!Partner.Telephone.All(char.IsDigit)) // телефон содержит только цифры
            {
                await DisplayAlert(
                    "Ошибка",
                    "Телефон должен содержать только цифры",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                Partner.Email))
            {
                await DisplayAlert(
                    "Ошибка",
                    "Введите email",
                    "OK");

                return;
            }

            Partner.TypeOfPartner = SelectedType;

            var api = new ApiService();

            if (Partner.IdPartner == 0)
            {
                await api.AddPartner(Partner);

                await DisplayAlert(
                    "Успех",
                    "Партнёр успешно добавлен",
                    "OK");
            }
            else
            {
                await api.UpdatePartner(Partner);

                await DisplayAlert(
                    "Успех",
                    "Партнёр успешно изменён",
                    "OK");
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ошибка",
                ex.InnerException?.Message
                ?? ex.Message,
                "OK");
        }
    }
}