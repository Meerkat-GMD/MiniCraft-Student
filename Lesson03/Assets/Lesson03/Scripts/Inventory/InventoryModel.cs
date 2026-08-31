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

        // TODO Day 3: 같은 블록을 누적하거나 빈 슬롯에 추가하세요.
        // Hint 1: 먼저 같은 BlockType을 가진 슬롯을 찾습니다.
        // Hint 2: 같은 종류가 없다면 BlockType.None인 슬롯을 찾습니다.
        // Hint 3: 유효성 검사 → 같은 슬롯 검색 → 빈 슬롯 검색 → 수량 변경 → Changed 호출 순서입니다.
        public bool Add(BlockType type, int amount = 1)
        {
            return false;
        }

        // TODO Day 3: 숫자 키로 선택한 슬롯 번호를 저장하세요.
        // Hint 1: index가 0 이상이고 slots.Length보다 작은지 확인합니다.
        // Hint 2: 유효한 index를 SelectedIndex에 대입합니다.
        // Hint 3: 범위 검사 → 값 대입 → Changed 호출 → true 반환 순서입니다.
        public bool Select(int index)
        {
            return false;
        }

        // TODO Day 3: 선택 슬롯의 아이템 한 개를 사용하세요.
        // Hint 1: slots[SelectedIndex]에서 종류와 수량을 읽습니다.
        // Hint 2: 수량이 1이면 빈 슬롯으로, 2 이상이면 수량을 1 줄인 슬롯으로 교체합니다.
        // Hint 3: 빈 슬롯 검사 → out type 설정 → 슬롯 교체 → Changed 호출 → true 반환 순서입니다.
        public bool TryConsumeSelected(out BlockType type)
        {
            type = BlockType.None;
            return false;
        }

        // TODO Day 3: 지정한 블록 종류의 현재 수량을 반환하세요.
        // Hint 1: slots를 처음부터 끝까지 순회합니다.
        // Hint 2: slot.Type이 type과 같은 슬롯의 Amount를 확인합니다.
        // Hint 3: 일치하면 Amount 반환 → 끝까지 없으면 0 반환 순서입니다.
        public int Count(BlockType type)
        {
            return 0;
        }
    }
}
