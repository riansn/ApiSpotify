using APISpotify.Src.Extensions;
using APISpotify.Src.External.Spotify.Auth;
using RestSharp;

namespace APISpotify.Src.External.Spotify.Client
{
    public interface ISpotifyClient
    {
        Task<T> Request<T>(RestRequest restRequest) where T : class;
    }

    public class SpotifyApiClient : ISpotifyClient
    {

        private readonly ISpotifyAuthClient _spotifyAuthClient;

        public SpotifyApiClient(ISpotifyAuthClient spotifyAuthClient)
        {
            _spotifyAuthClient = spotifyAuthClient;
        }

        public async Task<T> Request<T>(RestRequest restRequest) where T : class
        {
            var restClient = await _spotifyAuthClient.GetToken();
            var restResponse = await restClient.ExecuteAsync(restRequest);
            var response = restResponse.Content?.FromJsonTo<T>();
            return response ?? throw new Exception("Failed to deserialize Spotify response");
        }

       
    }
}
