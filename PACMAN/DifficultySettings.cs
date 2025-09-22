using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PACMAN
{
    public class DifficultySettings
    {
        public float GhostSpeed { get; set; } = 80f; 
        public float PathRecalcInterval { get; set; } = 0.5f; 
        public double Randomness { get; set; } = 0.2;
        public int PredictionDepth { get; set; } = 4;
        public bool Coordination { get; set; } = false;
        public float FrightenedDuration { get; set; } = 7f;
    }
}
