using System;

namespace Gameplay
{
    public enum Phase { Waiting, Playing, Finished }
    public sealed class Round
    {
        public Phase Current { get; private set; }
        public event Action<Phase> Changed;
        public bool Advance(Phase next)
        {
            if ((Current, next) != (Phase.Waiting, Phase.Playing)
                && (Current, next) != (Phase.Playing, Phase.Finished)
                && (Current, next) != (Phase.Finished, Phase.Waiting)) return false;
            Current = next;
            Changed?.Invoke(next);
            return true;
        }
    }
}
