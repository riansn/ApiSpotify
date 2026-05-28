using APISpotify.Src.Configuration;
using Microsoft.Extensions.Caching.Memory;
using RestSharp;
using APISpotify.Src.Extensions;
using APISpotify.Src.External.Spotify.Response;

namespace APISpotify.Src.External.Spotify.Auth
{
    public interface ISpotifyAuthClient
    {
        Task<RestClient> GetToken();
    }

    public class SpotifyAuthClient : ISpotifyAuthClient
    {
        private readonly SpotifyConfiguration _configuration;
        private readonly IMemoryCache _memoryCache;
        private static readonly TimeSpan TOKEN_EXPIRATION = TimeSpan.FromSeconds(60);


        public SpotifyAuthClient(SpotifyConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _memoryCache = memoryCache;
        }

        public async Task<RestClient> GetToken()
        {
            return await _memoryCache.GetOrCreateAsync(typeof(TokenResponse), async (cacheEntry) =>
            {
                var credentials = $"{_configuration.ClientId}:{_configuration.ClientSecret}".UTF8().ToBase64();
                var authClient = new RestClient("https://accounts.spotify.com");
                var restRequest = new RestRequest("api/token", Method.Post);
                restRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                restRequest.AddParameter("grant_type", "client_credentials");
                restRequest.AddHeader("Authorization", $"Basic {credentials}");

                var requestTime = DateTimeOffset.UtcNow;

                var restResponse = await authClient.ExecuteAsync(restRequest);

                if (restResponse.IsSuccessStatusCode is false) { throw new Exception("Failed to get Spotify token"); }

                var tokenResponse = restResponse.Content!.FromJsonTo<TokenResponse>();
                var restClient = new RestClient(_configuration.BaseUrl);
                restClient.AddDefaultHeader("Authorization", $"Bearer {tokenResponse.AccessToken}");

                cacheEntry.AbsoluteExpiration = requestTime + TimeSpan.FromSeconds(tokenResponse.ExpiresIn) - TOKEN_EXPIRATION;
                return restClient;
            });
        }
    }
}
