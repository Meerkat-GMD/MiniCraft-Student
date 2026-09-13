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

        // TODO Day 2: 카메라가 바라보는 블록을 찾으세요.
        // Hint 1: 화면 중앙인 Viewport 좌표 (0.5, 0.5)에서 Ray를 만듭니다.
        // Hint 2: Camera.ViewportPointToRay와 Physics.Raycast를 사용합니다.
        // Hint 3: Ray 생성 → 거리와 Layer 검사 → Collider에서 Block 찾기 순서입니다.
        public bool TryGetTarget(out RaycastHit hit, out Block block)
        {
            hit = default;
            block = null;
            return false;
        }

        // TODO Day 2: 파괴 가능한 블록을 제거하세요.
        // Hint 1: TryGetTarget이 성공했는지 먼저 확인합니다.
        // Hint 2: block.IsBreakable이 true일 때만 Destroy를 호출합니다.
        // Hint 3: 대상 검사 → 파괴 가능 검사 → 블록 제거 → true 반환 순서입니다.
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
