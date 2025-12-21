using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Synesthesia.Core.Models
{
    /// <summary>
    /// Contains the structured results of the image analysis performed by the Vision Service.
    /// </summary>
    public class ImageAnalysis
    {
        public List<string> Tags { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public string AccentColor { get; set; } = string.Empty;
        public MoodAnalysisResult Mood { get; set; } = new();
    }
}
