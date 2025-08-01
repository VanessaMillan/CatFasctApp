namespace CatFactsApp.Gif.Entities
{
    public class History
    {
        public int Id { get; set; }
        public DateTime SearchDate { get; set; } = DateTime.UtcNow;
        public string FactText { get; set; } = string.Empty;
        public string QueryWords { get; set; } = string.Empty;
        public string GifUrl { get; set; } = string.Empty;

    }
}
