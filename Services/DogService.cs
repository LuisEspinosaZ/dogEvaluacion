using EjemploOnlineMVC.Models;
using System.Text.Json;

namespace EjemploOnlineMVC.Services
{
    public class DogService
    {
        private readonly HttpClient _httpClient;

        public DogService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<DogBreed>> GetBreedsAsync()
        {
            var response = await _httpClient.GetAsync("https://dogapi.dog/api/v2/breeds");

            if (!response.IsSuccessStatusCode)
                return new List<DogBreed>();

            var json = await response.Content.ReadAsStringAsync();

            var data = JsonSerializer.Deserialize<DogApiResponse>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return data.Data.Select(x => new DogBreed
            {
                Id = x.Id,
                Name = x.Attributes.Name,
                Description = x.Attributes.Description,

                LifeSpan = $"{x.Attributes.Life.Min} - {x.Attributes.Life.Max} años",

                Temperament = x.Attributes.Temperament
            }).ToList();
        }
    }
}