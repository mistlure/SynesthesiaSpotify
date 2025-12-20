using Microsoft.Extensions.Configuration;
using SpotifyAPI.Web;
using Synesthesia.Core.Interfaces;
using Synesthesia.Core.Models;

namespace Synesthesia.Infrastructure.Services
{
    /// <summary>
    /// Concrete implementation of the music service using the official Spotify Web API.
    /// This service handles the entire lifecycle of interacting with Spotify.
    /// </summary>
    public class SpotifyService : IMusicService
    {
        private readonly IConfiguration _configuration;

        // Constructor: Injecting IConfiguration to access User Secrets safely.
        public SpotifyService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<Track>> GetTracksByTagsAsync(List<string> tags)
        {
            // ---------------------------------------------
            // Retrieve credentials from secure storage (User Secrets).
            // ---------------------------------------------

            var clientId = _configuration["Spotify:ClientId"];
            var clientSecret = _configuration["Spotify:ClientSecret"];

            // Ensure keys exist before attempting connection.
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            {
                throw new Exception("Spotify credentials are missing in User Secrets!");
            }

            // ---------------------------------------------
            // Authenticate using Client Credentials Flow to obtain an Access Token.
            // This token acts as a temporary "key card" for API requests.
            // ---------------------------------------------

            var config = SpotifyClientConfig.CreateDefault();
            var request = new ClientCredentialsRequest(clientId, clientSecret);
            var response = await new OAuthClient(config).RequestToken(request);

            // Initialize the Spotify Client with the received token.
            var spotify = new SpotifyClient(config.WithToken(response.AccessToken));

            // ---------------------------------------------
            // Construct the search query.
            // ---------------------------------------------
            
            var query = tags.FirstOrDefault() ?? "drain";

            var searchRequest = new SearchRequest(SearchRequest.Types.Track, query)
            {
                Limit = 10
            };

            // ---------------------------------------------
            // Execute the search request against Spotify API.
            // ---------------------------------------------
            
            var searchResponse = await spotify.Search.Item(searchRequest);

            // ---------------------------------------------
            // Map the external Spotify response to our internal Track model.
            // ---------------------------------------------
            
            var tracks = new List<Track>();

            if (searchResponse.Tracks?.Items != null)
            {
                foreach (var item in searchResponse.Tracks.Items)
                {
                    tracks.Add(new Track
                    {
                        Title = item.Name,
                        Artist = item.Artists.FirstOrDefault()?.Name ?? "Unknown",
                        AlbumName = item.Album.Name,
                        // Safely try to get the first album cover image.
                        ImageUrl = item.Album.Images.FirstOrDefault()?.Url ?? "",
                        ExternalUrl = item.ExternalUrls.ContainsKey("spotify") ? item.ExternalUrls["spotify"] : "",
                        PreviewUrl = item.PreviewUrl
                    });
                }
            }

            return tracks;
        }
    }
}