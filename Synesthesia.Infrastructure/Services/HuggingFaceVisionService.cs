using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Synesthesia.Core.Interfaces;
using Synesthesia.Core.Models;

namespace Synesthesia.Infrastructure.Services
{
    /// <summary>
    /// Implementation of the Vision Service using Hugging Face's Inference API.
    /// Uses an Image Classification model to detect objects.
    /// </summary>
    public class HuggingFaceVisionService : IVisionService
    {
        // Configuration to access User Secrets.
        private readonly IConfiguration _configuration;
        // HTTP client for making requests.
        private readonly HttpClient _httpClient;

        // Model URL for image classification.
        private const string ModelUrl = "https://api-inference.huggingface.co/models/microsoft/resnet-50";

        public HuggingFaceVisionService(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Sends the image to Hugging Face API and parses the classification labels.
        /// </summary>
        public async Task<ImageAnalysis> AnalyzeImageAsync(Stream imageStream)
        {
            /////////////////////////////////////////////////////////////
            // Get the API Token from configuration.
            /////////////////////////////////////////////////////////////
            
            var token = _configuration["HuggingFace:Token"];

            if (string.IsNullOrEmpty(token))
                throw new Exception("Hugging Face token is missing!");

            /////////////////////////////////////////////////////////////
            // Prepare the Image Data.
            // Convert the incoming Stream into a Byte Array because HttpClient requires a fixed payload.
            /////////////////////////////////////////////////////////////
            
            using var memoryStream = new MemoryStream();
            await imageStream.CopyToAsync(memoryStream);
            var imageBytes = memoryStream.ToArray();

            /////////////////////////////////////////////////////////////
            // Configure the HTTP Request.
            // Set Authorization Header (Bearer Token) and Content.
            /////////////////////////////////////////////////////////////
            
            using var request = new HttpRequestMessage(HttpMethod.Post, ModelUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new ByteArrayContent(imageBytes);

            /////////////////////////////////////////////////////////////
            // Send Request & Receive Response.
            /////////////////////////////////////////////////////////////
            
            var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Check if API returned an HTML error page.
            if (responseBody.TrimStart().StartsWith("<"))
            {
                throw new Exception($"Hugging Face returned HTML error. Status: {response.StatusCode}. Model is likely overloaded or down.");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API Error: {response.StatusCode} - {responseBody}");
            }

            /////////////////////////////////////////////////////////////
            // Parse JSON Response.
            /////////////////////////////////////////////////////////////
            
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                var results = JsonSerializer.Deserialize<List<GoogleVisionResult>>(responseBody, options);

                // Use LINQ to process data: Sort by confidence -> Extract Label -> Take Top 5.
                var tags = results?
                    .OrderByDescending(x => x.Score)
                    .Select(x => x.Label)
                    .Take(5)
                    .ToList() ?? new List<string>();

                var description = tags.Count > 0
                    ? $"Image contains: {string.Join(", ", tags)}"
                    : "Unknown image content";

                return new ImageAnalysis
                {
                    Description = description,
                    Tags = tags,
                    AccentColor = "#808080" // This model doesn't support color detection, default to Gray.
                };
            }
            catch (JsonException)
            {
                throw new Exception($"Failed to parse JSON: {responseBody}");
            }
        }

        /// <summary>
        /// Class representing the structure of the Hugging Face API response.
        /// </summary>
        private class GoogleVisionResult
        {
            [JsonPropertyName("label")]
            public string Label { get; set; } = string.Empty;

            [JsonPropertyName("score")]
            public double Score { get; set; }
        }
    }
}