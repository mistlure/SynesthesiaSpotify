using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Synesthesia.Core.Models;
using Synesthesia.Core.Interfaces;

namespace Synesthesia.Infrastructure.Services.Mocks
{
    /// <summary>
    /// Mock implementation of the IMusicService for testing purposes.
    /// </summary>
    public class MockMusicService : IMusicService
    {
        public async Task<List<Track>> GetTracksByTagsAsync(List<string> tags)
        {
            // Simulate processing delay (Spotify API call)
            await Task.Delay(500);

            // Return mock data
            return new List<Track>
            {
                new Track
                {
                    Title = "Yellow",
                    Artist = "Coldplay",
                    AlbumName = "Parachutes",
                    ImageUrl = "https://i.scdn.co/image/ab67616d0000b27341e4659b862e31502f6a6229",
                    ExternalUrl = "https://open.spotify.com/track/3AJwUDP919kvQ9QcozQPxg"
                },
                new Track
                {
                    Title = "Sunset Lover",
                    Artist = "Petit Biscuit",
                    AlbumName = "Presence",
                    ImageUrl = "https://i.scdn.co/image/ab67616d0000b2733d92b2ad50046fc20b666da8",
                    ExternalUrl = "https://open.spotify.com/track/0hNduWmlWmEmuwEFcYvRu1"
                }
            };
        }
    }
}
