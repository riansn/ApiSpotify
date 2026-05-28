using APISpotify.Src.Dtos;
using APISpotify.Src.Extensions;
using APISpotify.Src.External.Spotify.Services;

namespace APISpotify.Src.Commands
{
    public interface IGetArtist
    {
        Task<ArtistResponse> Execute(string id);
    }

    public class GetArtist : IGetArtist
    {
        private readonly ISpotifyService _spotifyService;

        public GetArtist(ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService;
        }

        public async Task<ArtistResponse> Execute(string id)
        {
            var convertUrl = id.ExtractSpotifyArtistId();
            var artist = await _spotifyService.GetArtist(convertUrl);
            var artistResponse = new ArtistResponse
            {
                Followers = artist.Followers?.Total,
                Genres = artist?.Genres,
                Name = artist?.Name,
            };

            return artistResponse;
        }

    }
}
