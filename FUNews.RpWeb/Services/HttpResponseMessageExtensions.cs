using System.Text.Json;

namespace FUNews.RpWeb.Services
{
    public static class HttpResponseMessageExtensions
    {
        public static async Task<T?> ReadAsAsync<T>(this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                return default(T);
            }

            var content = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrEmpty(content))
            {
                return default(T);
            }

            try
            {
                return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (JsonException)
            {
                return default(T);
            }
        }
    }
}
