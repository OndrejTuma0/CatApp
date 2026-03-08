using System.Text.Json.Serialization;

namespace CatApp.Models
{
    public class CatApiBreed
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("temperament")]
        public string Temperament { get; set; } = string.Empty;

        [JsonPropertyName("origin")]
        public string Origin { get; set; } = string.Empty;

        [JsonPropertyName("life_span")]
        public string LifeSpan { get; set; } = string.Empty;

        [JsonPropertyName("intelligence")]
        public int Intelligence { get; set; }

        [JsonPropertyName("affection_level")]
        public int AffectionLevel { get; set; }

        [JsonPropertyName("energy_level")]
        public int EnergyLevel { get; set; }

        [JsonPropertyName("weight")]
        public CatWeight? Weight { get; set; }

        [JsonPropertyName("image")]
        public CatImage? Image { get; set; }

        [JsonPropertyName("reference_image_id")]
        public string ReferenceImageId { get; set; } = string.Empty;

        public Cat ToCat()
        {
            string imageUrl = string.Empty;
            if (Image?.Url != null)
                imageUrl = Image.Url;
            else if (!string.IsNullOrEmpty(ReferenceImageId))
                imageUrl = $"https://cdn2.thecatapi.com/images/{ReferenceImageId}.jpg";

            return new Cat
            {
                ApiId = Id,
                Name = Name,
                Description = Description,
                Temperament = Temperament,
                Origin = Origin,
                LifeSpan = LifeSpan,
                Intelligence = Intelligence,
                AffectionLevel = AffectionLevel,
                EnergyLevel = EnergyLevel,
                WeightMetric = Weight?.Metric ?? string.Empty,
                ImageUrl = imageUrl,
                IsCustom = false
            };
        }
    }

    public class CatWeight
    {
        [JsonPropertyName("imperial")]
        public string Imperial { get; set; } = string.Empty;

        [JsonPropertyName("metric")]
        public string Metric { get; set; } = string.Empty;
    }

    public class CatImage
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;
    }
}