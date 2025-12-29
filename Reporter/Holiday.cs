using System.Net.Http.Json;
using Reporter.Models;

namespace Reporter;

internal static class Holiday
{
    private static HttpClient? httpClient;
    public static HttpClient HttpClient
    {
        get
        {
            httpClient ??= new HttpClient()
            {
                BaseAddress = new Uri("https://holiday.dreace.top/"),
            };
            return httpClient;
        }
    }

    public static async Task<DateInfo> IsHoliday(DateOnly date)
    {
        using HttpResponseMessage response = await HttpClient.GetAsync($"?date={date:yyyy-MM-dd}");

        response.EnsureSuccessStatusCode();

        var dateInfo = await response.Content.ReadFromJsonAsync<DateInfo>();

        return dateInfo!;
    }
}
