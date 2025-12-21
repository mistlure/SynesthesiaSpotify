using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Synesthesia.Core.Models
{
    public class MoodAnalysisResult
    {
        public float Valence { get; set; }
        public float Energy { get; set; }
        public float Danceability { get; set; }
        public float Acousticness { get; set; }
        public float Instrumentalness { get; set; }
        public int Popularity { get; set; }
        public float? Tempo { get; set; }
        public List<string> SeedGenres { get; set; } = new();
    }
}
