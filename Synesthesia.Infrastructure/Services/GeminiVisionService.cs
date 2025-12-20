using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Synesthesia.Core.Interfaces;
using Synesthesia.Core.Models;

namespace Synesthesia.Infrastructure.Services
{
    /// <summary>
    /// Implementation of the Vision Service using Google's Gemini API (Gemini 2.5 Flash).
    /// Generates image descriptions and mood tags for music generation.
    /// </summary>
    public class GeminiVisionService : IVisionService
    {
        // Configuration to access User Secrets.
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        // Model URL for Gemini 2.5 Flash.
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public GeminiVisionService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"];
        }

        /// <summary>
        /// Sends the image to Google Gemini API and parses the generated description and tags.
        /// </summary>
        public async Task<ImageAnalysis> AnalyzeImageAsync(Stream imageStream)
        {
            /////////////////////////////////////////////////////////////
            // Validate API Key.
            /////////////////////////////////////////////////////////////

            if (string.IsNullOrEmpty(_apiKey))
                throw new Exception("Gemini API Key is missing! Please check secrets.json.");

            /////////////////////////////////////////////////////////////
            // Prepare the Image Data.
            // Convert the incoming Stream into a Base64 string required by Gemini API.
            /////////////////////////////////////////////////////////////

            using var memoryStream = new MemoryStream();
            await imageStream.CopyToAsync(memoryStream);

            var imageBytes = memoryStream.ToArray();

            var base64Image = Convert.ToBase64String(imageBytes);

            /////////////////////////////////////////////////////////////
            // Configure the JSON Request.
            // Construct the payload with the prompt and inline image data.
            /////////////////////////////////////////////////////////////

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            // Instruction for the AI
                            new { text = "Analyze this image for music generation. Provide a short description and 5 mood keywords (tags) separated by commas." },
                            // Image Data
                            new { inline_data = new { mime_type = "image/jpeg", data = base64Image } }
                        }
                    }
                }
            };

            var jsonContent = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            /////////////////////////////////////////////////////////////
            // Send Request & Receive Response.
            // Note: Gemini passes the API Key in the URL parameters.
            /////////////////////////////////////////////////////////////

            var response = await _httpClient.PostAsync($"{ApiUrl}?key={_apiKey}", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails = await response.Content.ReadAsStringAsync();
                throw new Exception($"Gemini API Error: {response.StatusCode}. Details: {errorDetails}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();

            /////////////////////////////////////////////////////////////
            // Parse JSON Response.
            /////////////////////////////////////////////////////////////

            return ParseGeminiResponse(responseBody);
        }

        /// <summary>
        /// Parses the complex JSON structure returned by Google Gemini.
        /// </summary>
        private ImageAnalysis ParseGeminiResponse(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);

                // Check if the response contains candidates (it might be empty if safety filters are triggered).
                if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                {
                    return new ImageAnalysis
                    {
                        Description = "Safety filter triggered or no content generated.",
                        Tags = new List<string> { "neutral", "ambient" }
                    };
                }

                // Extract the text from the nested JSON structure: candidates[0] -> content -> parts[0] -> text
                var text = candidates[0]
                           .GetProperty("content")
                           .GetProperty("parts")[0]
                           .GetProperty("text").GetString();

                if (string.IsNullOrEmpty(text))
                    return new ImageAnalysis { Description = "No text returned", Tags = new List<string>() };

                // Clean the text and extract tags by splitting.
                var cleanText = text.Replace("*", "").Replace("\n", " ");
                var tags = cleanText.Split(new[] { ',', '.' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Where(w => w.Length > 3 && !w.Contains("Description", StringComparison.OrdinalIgnoreCase) && !w.Contains("Tags", StringComparison.OrdinalIgnoreCase))
                                    .Select(w => w.Trim())
                                    .Take(5)
                                    .ToList();

                return new ImageAnalysis
                {
                    Description = text,
                    Tags = tags,
                    AccentColor = "#4285F4"
                };
            }
            catch (Exception ex)
            {
                // Fallback in case of parsing errors
                return new ImageAnalysis
                {
                    Tags = new List<string> { "error" },
                    Description = $"Parsing Error: {ex.Message}"
                };
            }
        }
    }
}