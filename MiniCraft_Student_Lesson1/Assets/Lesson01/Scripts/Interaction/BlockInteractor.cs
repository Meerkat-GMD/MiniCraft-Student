using System;
using UnityEngine;

namespace MiniCraft
{
    [Serializable]
    public struct BlockPrefabEntry
    {
        public BlockType type;
        public GameObject prefab;
    }

    [DisallowMultipleComponent]
    public sealed class BlockInteractor : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0f)] private float interactionDistance = 5f;
        [SerializeField] private LayerMask blockMask;
        [SerializeField] private LayerMask occupiedMask;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private GameObject targetHighlight;
        [SerializeField] private BlockPrefabEntry[] blockPrefabs;
        [SerializeField] private BlockFeedback feedback;

        private InventoryModel inventory;

        public Block CurrentTarget { get; private set; }

        private void Update()
        {
            UpdateTargetHighlight();

            if (inventory == null || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                TryMineTarget();
            }

            if (Input.GetMouseButtonDown(1))
            {
                TryPlaceSelected();
            }
        }

        public void Initialize(InventoryModel model)
        {
            inventory = model;
        }

        public bool TryGetTarget(out RaycastHit hit, out Block block)
        {
            hit = default;
            block = null;
            return false;
        }

        public bool TryMineTarget()
        {
            return false;
        }

        public bool TryPlaceSelected()
        {
            return false;
        }

        private bool TryGetPlacementCell(out Vector3Int cell)
        {
            cell = default;
            return false;
        }

        private bool IsPlacementBlocked(Vector3 position)
        {
            return true;
        }

        private GameObject FindPrefab(BlockType type)
        {
            foreach (var entry in blockPrefabs)
            {
                if (entry.type == type)
                {
                    return entry.prefab;
                }
            }

            return null;
        }

        private void UpdateTargetHighlight()
        {
            if (TryGetTarget(out _, out var block))
            {
                CurrentTarget = block;
                if (targetHighlight != null)
                {
                    targetHighlight.transform.position = block.transform.position;
                    targetHighlight.SetActive(true);
                }
            }
            else
            {
                CurrentTarget = null;
                HideHighlight();
            }
        }

        private void HideHighlight()
        {
            if (targetHighlight != null)
            {
                targetHighlight.SetActive(false);
            }
        }

        private static Color GetBlockColor(GameObject blockObject)
        {
            var renderer = blockObject.GetComponent<Renderer>();
            return renderer != null && renderer.sharedMaterial != null
                ? renderer.sharedMaterial.color
                : Color.white;
        }
    }
}
