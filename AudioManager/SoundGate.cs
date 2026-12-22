using System.Collections.Generic;

namespace Gameplay
{
    public sealed class SoundGate
    {
        private readonly HashSet<string> played = new HashSet<string>();
        private int frame;
        public bool ShouldPlay(int currentFrame, string cue)
        {
            if (frame != currentFrame)
            {
                played.Clear();
                frame = currentFrame;
            }
            return played.Add(cue);
        }
    }
}
