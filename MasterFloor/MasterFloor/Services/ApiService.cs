using System.Net.Http.Json;
using MasterFloor.Models;

namespace MasterFloor.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService()
    {
        _http = new HttpClient();

        _http.BaseAddress =
            new Uri("http://localhost:5274/");
    }

    public async Task<List<PartnerDisplay>> GetPartners()
    {
        return await _http.GetFromJsonAsync<List<PartnerDisplay>>(
            "api/partners");
    }
    public async Task AddPartner(Partner partner)
    {
        var response =
            await _http.PostAsJsonAsync(
                "api/partners",
                partner);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(error);
        }
    }
    public async Task UpdatePartner(
    Partner partner)
    {
        var response =
            await _http.PutAsJsonAsync(
                $"api/partners/{partner.IdPartner}",
                partner);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(error);
        }
    }
    public async Task<Partner> GetPartner(int id)
    {
        return await _http.GetFromJsonAsync<Partner>(
            $"api/partners/{id}");
    }

    public async Task<List<PartnerHistoryItem>>
    GetPartnerHistory(int partnerId)
    {
        return await _http.GetFromJsonAsync
            <List<PartnerHistoryItem>>(
                $"api/partners/{partnerId}/history");
    }
}   
