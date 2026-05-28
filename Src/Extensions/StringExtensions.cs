using System.Net;
using System.Text;
using System.Text.Json;

namespace APISpotify.Src.Extensions
{
    public static class StringExtensions
    {
        public static byte[] UTF8(this string value) { 
        
            return Encoding.UTF8.GetBytes(value);
        }

        public static T? FromJsonTo<T>(this string value)
        {
            try
            {
                var optios = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<T>(value, optios);
            }
            catch
            {
                return default;
            }
        }

        public static string ExtractSpotifyArtistId(this string value)
        {
            var urlEnconde = WebUtility.UrlDecode(value);
            var url = new Uri(urlEnconde);
            var id = url.AbsolutePath.Replace("/artist/","");
            return id;

        }


    }
}
