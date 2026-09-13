using System;

namespace MiniCraft
{
    public sealed class MiningProgress
    {
        private int targetId;
        private float elapsed;
        public float Fraction { get; private set; }

        public bool Advance(int nextTargetId, float duration, float deltaTime)
        {
            if (duration <= 0f || deltaTime < 0f)
                throw new ArgumentOutOfRangeException();

            if (targetId != nextTargetId)
            {
                Cancel();
                targetId = nextTargetId;
            }

            elapsed += deltaTime;
            Fraction = Math.Min(1f, elapsed / duration);
            return elapsed >= duration;
        }

        public void Cancel()
        {
            targetId = 0;
            elapsed = 0f;
            Fraction = 0f;
        }
    }
}
