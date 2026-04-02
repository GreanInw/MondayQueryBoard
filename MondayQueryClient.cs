// MondayQuery.cs
using System.Net.Http.Json;

namespace MondayQuery;

public class MondayQueryClient(string url, string apiKey)
{
    private const string Gql = """
        query {
          boards(ids: [{BoardId}]) {
            items_page(
              query_params: {
                rules: [
                  {
                    column_id: "person"
                    operator: any_of
                    compare_value: ["assigned_to_me"]
                  }
                  {
                    column_id: "date4"
                    operator: between
                    compare_value: ["{FROM}", "{TO}"]
                  }
                ]
              }
            ) {
              items {
                id
                name
                column_values(
                  ids: [
                    "date4"
                    "hour_mm07qa0c"
                    "hour_mm07q1d9"
                    "formula_mm07s5gb"
                    "lookup_mm07zzy3"
                    "lookup_mm07wtne"
                  ]
                ) {
                  id
                  __typename
                  text
                  column { title }
                  ... on FormulaValue {
                    id
                    display_value
                    column { title }
                  }
                  ... on MirrorValue {
                    display_value
                  }
                }
              }
            }
          }
        }
        """;
    private readonly string _url = url;
    private readonly string _apiKey = apiKey;

    public async Task<MondayResponse> GetItemsByDateRangeAsync(string boardId, string dateFrom, string dateTo)
    {
        using var http = new HttpClient { BaseAddress = new Uri(_url) };
        http.DefaultRequestHeaders.Add("Authorization", _apiKey);

        var body = new
        {
            query = Gql.Replace("{BoardId}", boardId).Replace("{FROM}", dateFrom).Replace("{TO}", dateTo),
            variables = new { }
        };

        var response = await http.PostAsJsonAsync(string.Empty, body);

        Console.WriteLine("Response status code : {0}.", response.StatusCode);
        response.EnsureSuccessStatusCode();

        var contentResponse = await response.Content.ReadAsStringAsync();
        return System.Text.Json.JsonSerializer.Deserialize<MondayResponse>(contentResponse);
    }
}
