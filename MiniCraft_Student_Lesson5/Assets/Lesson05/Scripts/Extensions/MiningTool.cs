namespace MiniCraft
{
    public sealed class MiningTool
    {
        public bool UsingPickaxe { get; private set; } = true;
        public int Durability { get; private set; } = 10;
        public bool CanUse => !UsingPickaxe || Durability > 0;

        public float DurationFor(BlockType type)
        {
            var baseDuration = type == BlockType.Stone ? 1.5f : 0.5f;
            return UsingPickaxe ? baseDuration : baseDuration * 2f;
        }

        public void Toggle()
        {
            UsingPickaxe = !UsingPickaxe;
        }

        public void ConsumeUse()
        {
            if (UsingPickaxe && Durability > 0) Durability--;
        }

        public void Repair()
        {
            Durability = 10;
        }
    }
}
