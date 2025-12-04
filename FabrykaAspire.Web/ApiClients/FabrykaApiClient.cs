using FabrykaModels;

namespace WebApp.ApiClients;

public class FabrykaApiClient(HttpClient httpClient)
{
    public async Task<List<Maszyna>> GetMachines()
    {
        var response = await httpClient.GetFromJsonAsync<List<Maszyna>>($"/maszyna");
        return response!;
    }

    public async Task<Maszyna> GetMachineById(int id)
    {
        var response = await httpClient.GetFromJsonAsync<Maszyna>($"/maszyna/{id}");
        return response!;
    }

    public async Task<List<Maszyna>?> SearchMachines(string query, bool aiSearch)
    {
        if (aiSearch)
        {
            return await httpClient.GetFromJsonAsync<List<Maszyna>>($"/maszyna/aisearch/{query}");
        }
        else
        {
            return await httpClient.GetFromJsonAsync<List<Maszyna>>($"/maszyna/search/{query}");
        }
    }
}
