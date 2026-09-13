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
            if (inventory == null)
            {
                return;
            }

            for (var index = 0; index < 5; index++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + index))
                {
                    inventory.Select(index);
                }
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
                var slot = model.Slots[index];
                backgrounds[index].color = index == model.SelectedIndex ? selectedColor : normalColor;
                icons[index].sprite = GetIcon(slot.Type);
                icons[index].enabled = slot.Type != BlockType.None;
                amountLabels[index].text = slot.Amount > 0 ? slot.Amount.ToString() : string.Empty;
            }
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
