using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Synesthesia.Core.Models;

namespace Synesthesia.Core.Interfaces
{
    public interface IMusicService
    {
        /// <summary>
        /// Searches for music tracks that match the provided descriptive tags (keywords).
        /// Acts as a provider-agnostic abstraction layer, completely decoupling the music retrieval logic from the image analysis source.
        /// </summary>
        Task<List<Track>> GetTracksByTagsAsync(List<string> tags);
    }
}
