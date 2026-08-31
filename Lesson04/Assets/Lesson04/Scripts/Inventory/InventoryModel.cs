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
            if (!CanStore(type) || amount <= 0)
            {
                return false;
            }

            var index = FindSlot(type);
            if (index < 0)
            {
                index = FindSlot(BlockType.None);
            }

            if (index < 0)
            {
                return false;
            }

            var currentAmount = slots[index].Amount;
            slots[index] = new InventorySlot(type, currentAmount + amount);
            Changed?.Invoke();
            return true;
        }

        public bool Select(int index)
        {
            if (index < 0 || index >= slots.Length)
            {
                return false;
            }

            if (SelectedIndex != index)
            {
                SelectedIndex = index;
                Changed?.Invoke();
            }

            return true;
        }

        public bool TryConsumeSelected(out BlockType type)
        {
            var slot = slots[SelectedIndex];
            type = slot.Type;

            if (slot.Type == BlockType.None || slot.Amount <= 0)
            {
                type = BlockType.None;
                return false;
            }

            var remaining = slot.Amount - 1;
            slots[SelectedIndex] = remaining == 0
                ? new InventorySlot(BlockType.None, 0)
                : new InventorySlot(slot.Type, remaining);
            Changed?.Invoke();
            return true;
        }

        public int Count(BlockType type)
        {
            var index = FindSlot(type);
            return index < 0 ? 0 : slots[index].Amount;
        }

        private static bool CanStore(BlockType type)
        {
            return type == BlockType.Dirt || type == BlockType.Stone;
        }

        private int FindSlot(BlockType type)
        {
            for (var index = 0; index < slots.Length; index++)
            {
                if (slots[index].Type == type)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
