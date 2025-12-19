using Synesthesia.Core.Interfaces;
using Synesthesia.Core.Models;

namespace Synesthesia.Infrastructure.Services.Mocks
{
    /// <summary>
    /// Actor class that simulates a Vision Service by randomly selecting from predefined scenarios.
    /// </summary>
    public class RandomVisionService : IVisionService
    {
        /// <summary>
        /// Predefined scenarios for random selection.
        /// </summary>
        private readonly List<ImageAnalysis> _scenarios = new()
        {
            new ImageAnalysis {
                Description = "Cyberpunk city at night",
                Tags = new List<string> { "cyberpunk", "neon", "night", "synthwave" },
                AccentColor = "#FF00FF"
            },
            new ImageAnalysis {
                Description = "Sunny beach party",
                Tags = new List<string> { "summer", "beach", "party", "dance" },
                AccentColor = "#FFD700"
            },
            new ImageAnalysis {
                Description = "Dark forest in rain",
                Tags = new List<string> { "forest", "rain", "melancholy", "piano" },
                AccentColor = "#2F4F4F"
            },
            new ImageAnalysis {
                Description = "Morning coffee shop",
                Tags = new List<string> { "coffee", "jazz", "morning", "lofi" },
                AccentColor = "#8B4513"
            },
            new ImageAnalysis {
                Description = "Gym workout hard",
                Tags = new List<string> { "workout", "gym", "rock", "energy" },
                AccentColor = "#FF0000"
            }
        };

        public async Task<ImageAnalysis> AnalyzeImageAsync(Stream imageStream)
        {
            // Simulate processing delay
            await Task.Delay(500);

            // Select a random scenario
            var random = new Random();
            // Pick a random scenario from the list
            var result = _scenarios[random.Next(_scenarios.Count)];

            return result;
        }
    }
}