using System.Collections.Generic;
using System.Threading.Tasks;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;

namespace Kiwi.Providers;

public class CurseForge
{
    private const string Endpoint = "https://api.curse.tools/v1/cf";
    private const string GameId = "432";
    private readonly RestClient _client;

    public CurseForge()
    {
        _client = new RestClient(Endpoint);
        _client.AddDefaultQueryParameter("gameId", GameId);
        _client.UseNewtonsoftJson();
    }

    public async Task<IEnumerable<object>?> GetMods(string query)
    {
        var req = new RestRequest("/");
        req.AddQueryParameter("searchFilter", query);
        var res = await _client.ExecuteGetAsync(req);
        return null;
    }
}