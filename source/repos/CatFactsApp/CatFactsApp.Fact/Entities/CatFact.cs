using System.Text.Json.Serialization;

namespace CatFactsApp.Fact.Entities
{
    public class CatFact
    {
        [JsonPropertyName("fact")]
        public string Fact { get; set; }

        [JsonPropertyName("length")]
        public int Length { get; set; } // Aunque no lo usemos, puede venir en el JSON
    }
}
