using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MiniCraftGame))]
    public sealed class InventoryPanel : MonoBehaviour
    {
        private MiniCraftGame game;
        private bool visible;

        private void Awake()
        {
            game = GetComponent<MiniCraftGame>();
        }

        private void Update()
        {
            if (game.Inventory == null || Time.timeScale == 0f
                || Cursor.lockState != CursorLockMode.Locked) return;

            var wheel = Input.mouseScrollDelta.y;
            if (wheel != 0f) game.Inventory.SelectRelative(wheel > 0f ? -1 : 1);
            if (Input.GetKeyDown(KeyCode.Tab)) visible = !visible;
            if (Input.GetKeyDown(KeyCode.G)) game.Inventory.SortSlots();
        }

        private void OnGUI()
        {
            if (!visible || game.Inventory == null) return;
            var inventory = game.Inventory;
            GUILayout.BeginArea(new Rect(15f, 100f, 250f, 245f), GUI.skin.box);
            GUILayout.Label("INVENTORY | Tab: panel | G: sort");
            for (var index = 0; index < inventory.Slots.Count; index++)
            {
                var slot = inventory.Slots[index];
                var marker = index == inventory.SelectedIndex ? "> " : "  ";
                GUILayout.Label(marker + (index + 1) + ": " + slot.Type + " "
                    + slot.Amount + "/" + InventoryModel.StackLimit);
            }
            GUILayout.Label("Dirt total: " + inventory.Count(BlockType.Dirt));
            GUILayout.Label("Stone total: " + inventory.Count(BlockType.Stone));
            GUILayout.Label(inventory.CanAdd(BlockType.Dirt) ? "Dirt: space available" : "Dirt: full");
            GUILayout.EndArea();
        }
    }
}
