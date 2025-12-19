using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Synesthesia.Core.Interfaces;
using Synesthesia.Core.Models;

namespace Synesthesia.Infrastructure.Services.Mocks
{
    /// <summary>
    /// Mock implementation of the IVisionService for testing purposes.
    /// </summary>
    public class MockVisionService : IVisionService
    {
        public async Task<ImageAnalysis> AnalyzeImageAsync(Stream imageStream)
        {
            // Simulate processing delay
            await Task.Delay(1000);

            // Return mock data
            return new ImageAnalysis
            {
                Description = "A beautiful sunset over the ocean",
                Tags = new List<string> { "sunset", "ocean", "calm", "orange" },
                AccentColor = "#FF4500"
            };
        }
    }
}
