namespace Gameplay
{
    // One instance per peer per session. Transport and interpolation are separate.
    public sealed class Snapshot
    {
        public long Tick { get; private set; } = -1;
        public float X { get; private set; }
        public bool Apply(long tick, float x)
        {
            if (tick <= Tick) return false;
            Tick = tick;
            X = x;
            return true;
        }
    }
}
