using System;
using System.Collections.Generic;

namespace MiniCraft
{
    public sealed class InventoryModel
    {
        private readonly InventorySlot[] slots;

        public InventoryModel(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            slots = new InventorySlot[capacity];
        }

        public event Action Changed;

        public int SelectedIndex { get; private set; }

        public IReadOnlyList<InventorySlot> Slots => slots;

        public bool Add(BlockType type, int amount = 1)
        {
            return false;
        }

        public bool Select(int index)
        {
            return false;
        }

        public bool TryConsumeSelected(out BlockType type)
        {
            type = BlockType.None;
            return false;
        }

        public int Count(BlockType type)
        {
            return 0;
        }
    }
}
