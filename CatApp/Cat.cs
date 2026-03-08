using System.ComponentModel.DataAnnotations.Schema;
using SQLite;

namespace CatApp.Models
{
    [SQLite.Table("Cats")]
    public class Cat
    {
        [PrimaryKey, AutoIncrement]
        public int LocalId { get; set; }

        public string ApiId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Temperament { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string LifeSpan { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int Intelligence { get; set; }
        public int AffectionLevel { get; set; }
        public int EnergyLevel { get; set; }
        public string WeightMetric { get; set; } = string.Empty;
        public bool IsCustom { get; set; }
    }
}