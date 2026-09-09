using System;
using System.Collections.Generic;

namespace MiniCraft
{
    public sealed class InventoryModel
    {
        private readonly InventorySlot[] slots;
        public const int StackLimit = 16;

        public InventoryModel(int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            slots = new InventorySlot[capacity];
        }

        public event Action Changed;
        public int SelectedIndex { get; private set; }
        public IReadOnlyList<InventorySlot> Slots => slots;

        public bool CanAdd(BlockType type, int amount = 1)
        {
            if ((type != BlockType.Dirt && type != BlockType.Stone) || amount <= 0)
                return false;

            long space = 0;
            foreach (var slot in slots)
            {
                if (slot.Type == BlockType.None) space += StackLimit;
                else if (slot.Type == type) space += StackLimit - slot.Amount;
            }
            return space >= amount;
        }

        public bool Add(BlockType type, int amount = 1)
        {
            if (!CanAdd(type, amount)) return false;
            var remaining = amount;
            for (var pass = 0; pass < 2 && remaining > 0; pass++)
            {
                for (var index = 0; index < slots.Length && remaining > 0; index++)
                {
                    var slot = slots[index];
                    var matches = pass == 0 ? slot.Type == type : slot.Type == BlockType.None;
                    if (!matches) continue;
                    var added = Math.Min(StackLimit - slot.Amount, remaining);
                    slots[index] = new InventorySlot(type, slot.Amount + added);
                    remaining -= added;
                }
            }
            Changed?.Invoke();
            return true;
        }

        public int Count(BlockType type)
        {
            var total = 0;
            foreach (var slot in slots)
                if (slot.Type == type) total += slot.Amount;
            return total;
        }

        public bool Select(int index)
        {
            if (index < 0 || index >= slots.Length) return false;
            if (SelectedIndex != index)
            {
                SelectedIndex = index;
                Changed?.Invoke();
            }
            return true;
        }

        public void SelectRelative(int direction)
        {
            var next = (SelectedIndex + direction % slots.Length + slots.Length) % slots.Length;
            Select(next);
        }

        public void SortSlots()
        {
            Array.Sort(slots, (left, right) =>
            {
                var leftType = left.Type == BlockType.None ? int.MaxValue : (int)left.Type;
                var rightType = right.Type == BlockType.None ? int.MaxValue : (int)right.Type;
                var byType = leftType.CompareTo(rightType);
                return byType != 0 ? byType : right.Amount.CompareTo(left.Amount);
            });
            SelectedIndex = 0;
            Changed?.Invoke();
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
            slots[SelectedIndex] = slot.Amount == 1
                ? new InventorySlot(BlockType.None, 0)
                : new InventorySlot(slot.Type, slot.Amount - 1);
            Changed?.Invoke();
            return true;
        }
    }
}
