using System;

namespace MiniCraft
{
    [Serializable]
    public readonly struct InventorySlot
    {
        public InventorySlot(BlockType type, int amount)
        {
            Type = type;
            Amount = amount;
        }

        public BlockType Type { get; }

        public int Amount { get; }
    }
}
