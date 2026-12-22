namespace Gameplay
{
    public sealed class Jump
    {
        private double lastGrounded = double.NegativeInfinity;
        public void Grounded(double time) => lastGrounded = time;
        public bool TryJump(double time, double graceSeconds)
        {
            double elapsed = time - lastGrounded;
            if (elapsed < 0 || elapsed > graceSeconds) return false;
            lastGrounded = double.NegativeInfinity;
            return true;
        }
    }
}
