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
        private GameObject lastPlaced;

        public Block CurrentTarget { get; private set; }

        private void Update()
        {
            UpdateTargetHighlight();

            if (inventory == null || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0) && GetComponent<MiningController>() == null)
            {
                TryMineTarget();
            }

            if (Input.GetMouseButtonDown(1))
            {
                TryPlaceSelected();
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                TryUndoPlacement();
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

            if (viewCamera == null)
            {
                return false;
            }

            var ray = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            if (!Physics.Raycast(ray, out hit, interactionDistance, blockMask, QueryTriggerInteraction.Ignore))
            {
                return false;
            }

            block = hit.collider.GetComponent<Block>();
            return block != null;
        }

        public bool TryMineTarget()
        {
            if (inventory == null
                || !TryGetTarget(out var hit, out var block)
                || !block.IsBreakable
                || !inventory.Add(block.Type))
            {
                return false;
            }

            PlayFeedback(true, hit.point, block.gameObject);
            if (lastPlaced == block.gameObject) lastPlaced = null;
            block.gameObject.SetActive(false);
            Destroy(block.gameObject);
            CurrentTarget = null;
            HideHighlight();
            return true;
        }

        public bool TryPlaceSelected()
        {
            if (inventory == null || !TryGetPlacementCell(out var cell))
            {
                return false;
            }

            var slot = inventory.Slots[inventory.SelectedIndex];
            var prefab = FindPrefab(slot.Type);
            var position = PlacementGrid.ToWorld(cell);
            if (slot.Amount <= 0 || prefab == null || IsPlacementBlocked(position))
            {
                return false;
            }

            var placed = Instantiate(prefab, position, Quaternion.identity);
            if (!inventory.TryConsumeSelected(out _))
            {
                Destroy(placed);
                return false;
            }

            PlayFeedback(false, position, placed);
            lastPlaced = placed;
            return true;
        }

        private bool TryGetPlacementCell(out Vector3Int cell)
        {
            cell = default;
            if (!TryGetTarget(out var hit, out var block))
            {
                return false;
            }

            cell = PlacementGrid.GetAdjacentCell(block.transform.position, hit.normal);
            return true;
        }

        private bool IsPlacementBlocked(Vector3 position)
        {
            if (Physics.CheckBox(
                    position,
                    Vector3.one * 0.45f,
                    Quaternion.identity,
                    occupiedMask,
                    QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            var candidate = new Bounds(position, Vector3.one * 0.9f);
            return playerCollider != null && playerCollider.bounds.Intersects(candidate);
        }

        // TODO Day 5: 성공한 파기와 설치에 시각·음향 피드백을 연결하세요.
        // Hint 1: feedback이 null이 아닌지 먼저 확인합니다.
        // Hint 2: 파기는 PlayMine, 설치는 PlayPlace를 사용합니다.
        // Hint 3: 색상 준비 → 작업 종류 확인 → 알맞은 피드백 호출 순서입니다.
        private void PlayFeedback(bool isMining, Vector3 position, GameObject blockObject)
        {
        }
        public bool TryGetPlacementPreview(out Vector3 position, out bool allowed)
        {
            position = default;
            allowed = false;
            if (inventory == null || !TryGetPlacementCell(out var cell)) return false;
            var slot = inventory.Slots[inventory.SelectedIndex];
            if (slot.Amount <= 0) return false;
            position = PlacementGrid.ToWorld(cell);
            allowed = FindPrefab(slot.Type) != null && !IsPlacementBlocked(position);
            return true;
        }

        public bool TryUndoPlacement()
        {
            if (inventory == null || lastPlaced == null) return false;
            var block = lastPlaced.GetComponent<Block>();
            if (block == null || !inventory.Add(block.Type)) return false;
            lastPlaced.SetActive(false);
            Destroy(lastPlaced);
            lastPlaced = null;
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
