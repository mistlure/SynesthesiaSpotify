using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Synesthesia.Core.Models;

namespace Synesthesia.Core.Interfaces
{
    public interface IVisionService
    {
        /// <summary>
        /// Analyzes the provided image stream to extract semantic information (tags, description, colors).
        /// Accepts a raw data stream to optimize memory usage (avoiding large byte arrays) and asynchronously delegates processing to an external AI service.
        /// </summary>
        Task<ImageAnalysis> AnalyzeImageAsync(Stream imageStream);
    }
}
