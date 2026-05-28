namespace APISpotify.Src.External.Spotify.Models
{
    public class Artist
    {
        public ExternalUrls? ExternalUrls { get; set; }
        public Followers? Followers { get; set; }
        //Deprecated by Spotify — monitor future removal
        public List<string>? Genres { get; set; }
        public string? Href { get; set; }
        public string? Id { get; set; }
        public Image[]? Images { get; set; }
        public string? Name { get; set; }
        //Deprecated by Spotify — monitor future removal
        public int? Popularity { get; set; }
        public string? Type { get; set; }
        public string? Uri { get; set; }
    }
}
