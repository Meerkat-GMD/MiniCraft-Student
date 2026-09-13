using UnityEngine;
using UnityEngine.UI;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    public sealed class HotbarView : MonoBehaviour
    {
        [SerializeField] private Image[] backgrounds;
        [SerializeField] private Image[] icons;
        [SerializeField] private Text[] amountLabels;
        [SerializeField] private Sprite dirtIcon;
        [SerializeField] private Sprite stoneIcon;
        [SerializeField] private Color selectedColor = new Color(1f, 0.75f, 0.2f, 0.95f);
        [SerializeField] private Color normalColor = new Color(0.08f, 0.08f, 0.08f, 0.75f);

        private InventoryModel inventory;

        private void Update()
        {
            if (inventory != null)
            {
                HandleSlotSelection();
            }
        }

        public void Initialize(InventoryModel model)
        {
            inventory = model;
            Render(model);
        }

        public void Render(InventoryModel model)
        {
            if (model == null)
            {
                return;
            }

            var count = Mathf.Min(model.Slots.Count, backgrounds.Length, icons.Length, amountLabels.Length);
            for (var index = 0; index < count; index++)
            {
                RenderSlot(index, model.Slots[index], index == model.SelectedIndex);
            }
        }

        // TODO Day 3: 숫자 키 1~5로 인벤토리 슬롯을 선택하세요.
        // Hint 1: index 0은 KeyCode.Alpha1에 대응합니다.
        // Hint 2: Input.GetKeyDown이 true이면 inventory.Select(index)를 호출합니다.
        // Hint 3: 0부터 4까지 반복 → 키 계산 → 입력 검사 → Select 호출 순서입니다.
        private void HandleSlotSelection()
        {
        }

        // TODO Day 3: 한 슬롯의 배경, 아이콘, 수량 텍스트를 갱신하세요.
        // Hint 1: 선택 여부에 따라 selectedColor 또는 normalColor를 배경에 적용합니다.
        // Hint 2: GetIcon으로 Sprite를 찾고 빈 슬롯이면 Image를 비활성화합니다.
        // Hint 3: 배경색 설정 → Sprite 설정 → 아이콘 표시 여부 → 수량 문자열 설정 순서입니다.
        private void RenderSlot(int index, InventorySlot slot, bool selected)
        {
        }

        private Sprite GetIcon(BlockType type)
        {
            return type switch
            {
                BlockType.Dirt => dirtIcon,
                BlockType.Stone => stoneIcon,
                _ => null
            };
        }
    }
}
