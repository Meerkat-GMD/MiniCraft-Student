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

            if (Input.GetMouseButtonDown(0) && GetComponent<MiningController>() == null)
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

        // TODO Day 3: Lesson02 채굴에 인벤토리 수집을 추가하세요.
        // Hint 1: TryGetTarget과 block.IsBreakable 조건은 이미 배운 순서로 검사합니다.
        // Hint 2: 아래 Lesson02 코드는 먼저 그대로 실행해 보고, inventory.Add(block.Type)을 추가합니다.
        // Hint 3: 완성 순서는 대상 검사 → 파괴 가능 검사 → 아이템 추가 성공 → 블록 제거입니다.
        public bool TryMineTarget()
        {
            if (!TryGetTarget(out _, out var block) || !block.IsBreakable)
            {
                return false;
            }

            block.gameObject.SetActive(false);
            Destroy(block.gameObject);
            CurrentTarget = null;
            HideHighlight();
            return true;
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
