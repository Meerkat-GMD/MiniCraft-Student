using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    public sealed class MiniCraftGame : MonoBehaviour
    {
        [SerializeField] private BlockInteractor blockInteractor;
        [SerializeField] private HotbarView hotbarView;
        [SerializeField] private bool giveStarterBlocks = true;

        public InventoryModel Inventory { get; private set; }

        private void Awake()
        {
            Inventory = new InventoryModel(5);

            if (blockInteractor != null)
            {
                blockInteractor.Initialize(Inventory);
            }

            if (hotbarView != null)
            {
                hotbarView.Initialize(Inventory);
                Inventory.Changed += HandleInventoryChanged;
            }

            if (giveStarterBlocks)
            {
                Inventory.Add(BlockType.Dirt, 8);
                Inventory.Add(BlockType.Stone, 8);
            }

            // Course extension setup.
            if (blockInteractor != null && blockInteractor.GetComponent<MiningController>() == null)
                blockInteractor.gameObject.AddComponent<MiningController>();
            if (GetComponent<InventoryPanel>() == null)
                gameObject.AddComponent<InventoryPanel>();
            if (blockInteractor != null && blockInteractor.GetComponent<PlacementPreview>() == null)
                blockInteractor.gameObject.AddComponent<PlacementPreview>();
        }

        private void OnDestroy()
        {
            if (Inventory != null && hotbarView != null)
            {
                Inventory.Changed -= HandleInventoryChanged;
            }
        }

        private void HandleInventoryChanged()
        {
            hotbarView.Render(Inventory);
        }
    }
}
