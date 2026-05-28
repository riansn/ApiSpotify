using APISpotify.Src.Commands;
using APISpotify.Src.Configuration;
using APISpotify.Src.External.Spotify.Auth;
using APISpotify.Src.External.Spotify.Client;
using APISpotify.Src.External.Spotify.Services;
using DotNetEnv;
using System.Text.Json;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

var spotifyConfig = new SpotifyConfiguration
{
    ClientId = Environment.GetEnvironmentVariable("SPOTIFY_CLIENT_ID") ?? throw new Exception("SPOTIFY_CLIENT_ID is not set"),
    ClientSecret = Environment.GetEnvironmentVariable("SPOTIFY_CLIENT_SECRET") ?? throw new Exception("SPOTIFY_CLIENT_SECRET is not set"),
    BaseUrl = Environment.GetEnvironmentVariable("SPOTIFY_BASE_URL") ?? throw new Exception("SPOTIFY_BASE_URL is not set"),
};

builder.Services.AddSingleton(spotifyConfig);
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers().
    AddJsonOptions(op => { op.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower; });
builder.Services.AddScoped<ISpotifyClient, SpotifyApiClient>();
builder.Services.AddScoped<ISpotifyService, SpotifyArtistService>();
builder.Services.AddScoped<IGetArtist, GetArtist>();
builder.Services.AddScoped<ISpotifyAuthClient, SpotifyAuthClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
