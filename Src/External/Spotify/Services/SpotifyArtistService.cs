using APISpotify.Src.External.Spotify.Client;
using APISpotify.Src.External.Spotify.Models;
using RestSharp;

namespace APISpotify.Src.External.Spotify.Services
{
    public interface ISpotifyService
    {
        Task<Artist> GetArtist(string id);
    }

    public class SpotifyArtistService : ISpotifyService
    {
        private readonly ISpotifyClient _client;

        public SpotifyArtistService(ISpotifyClient client)
        {
            _client = client;
        }

        public async Task<Artist> GetArtist(string id)
        {
            var request = new RestRequest($"artists/{id}", Method.Get);
            return await _client.Request<Artist>(request);

        }
    }
}
