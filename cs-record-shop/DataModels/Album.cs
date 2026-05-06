using System.Text.Json.Serialization;

namespace cs_record_shop.DataModels
{
    public class Album
    {
        [JsonPropertyName("id")]
        public int Id { get; set; } 
        [JsonPropertyName("title")]
        public string Title { get; set; } 
        [JsonPropertyName("artist")]
        public string Artist { get; set; } 
        [JsonPropertyName("releaseYear")]
        public int ReleaseYear { get; set; } 
        [JsonPropertyName("genre")]
        public string Genre { get; set; } 
    }
}
