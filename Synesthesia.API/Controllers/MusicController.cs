using Microsoft.AspNetCore.Mvc;
using Synesthesia.Core.Interfaces;

namespace Synesthesia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    /// <summary>
    /// Handles HTTP requests for music generation based on visual input.
    /// Acts as an orchestrator between the Vision Service and the Music Service.
    /// </summary>
    public class MusicController : ControllerBase
    {
        private readonly IVisionService _visionService;
        private readonly IMusicService _musicService;
        private readonly ILogger<MusicController> _logger;

        public MusicController(
            IVisionService visionService,
            IMusicService musicService,
            ILogger<MusicController> logger)
        {
            _visionService = visionService;
            _musicService = musicService;
            _logger = logger;
        }

        /// <summary>
        /// Analyzes an uploaded image and generates a corresponding Spotify playlist.
        /// </summary>
        [HttpPost("generate")]
        public async Task<IActionResult> GeneratePlaylist(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("File upload failed: No file provided.");
                return BadRequest("Please upload a valid image file.");
            }

            if (!file.ContentType.StartsWith("image/"))
            {
                _logger.LogWarning("Invalid file type: {ContentType}", file.ContentType);
                return BadRequest("The uploaded file is not an image.");
            }

            try
            {
                _logger.LogInformation("Starting processing for file: {FileName}", file.FileName);

                using var stream = file.OpenReadStream();

                // Vision Service.
                var analysisResult = await _visionService.AnalyzeImageAsync(stream);

                // Music Service.
                var tracks = await _musicService.GetTracksByTagsAsync(analysisResult.Tags);

                _logger.LogInformation("Successfully generated playlist with {Count} tracks.", tracks.Count);

                // Return the combined result as JSON.
                return Ok(new
                {
                    Analysis = analysisResult,
                    Playlist = tracks
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while generating the playlist.");
                return StatusCode(500, "An internal error occurred. Please try again later.");
            }
        }
    }
}