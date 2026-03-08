using System.Text.Json;
using CatApp.Models;

namespace CatApp.Services
{
    public class CatApiService
    {
        private readonly HttpClient _httpClient;

        private const string ApiKey = "live_GstRz2kXTLTpu4j0vRPHSj2ncaMbyBfUTPiumwqfMdjSfN4YsVflA2iblBiq3G1R";

        public CatApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("x-api-key", ApiKey);
        }

        public async Task<List<CatApiBreed>> GetBreedsAsync(int limit = 100)
        {
            try
            {
                var url = $"https://api.thecatapi.com/v1/breeds?limit={limit}";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var breeds = JsonSerializer.Deserialize<List<CatApiBreed>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return breeds ?? new List<CatApiBreed>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API error: {ex.Message}");
                return new List<CatApiBreed>();
            }
        }
    }
}