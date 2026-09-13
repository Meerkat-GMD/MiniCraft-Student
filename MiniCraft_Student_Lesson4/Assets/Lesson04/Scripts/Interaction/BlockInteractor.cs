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

        public bool TryMineTarget()
        {
            if (inventory == null
                || !TryGetTarget(out var hit, out var block)
                || !block.IsBreakable
                || !inventory.Add(block.Type))
            {
                return false;
            }
            block.gameObject.SetActive(false);
            Destroy(block.gameObject);
            CurrentTarget = null;
            HideHighlight();
            return true;
        }

        // TODO Day 4: 선택한 블록을 계산된 빈 그리드 위치에 설치하세요.
        // Hint 1: 선택 슬롯의 Type과 Amount를 읽고 FindPrefab으로 Prefab을 찾습니다.
        // Hint 2: TryGetPlacementCell과 IsPlacementBlocked가 모두 설치 가능해야 합니다.
        // Hint 3: 슬롯 검사 → 좌표 계산 → 충돌 검사 → 생성 → 수량 감소 순서입니다.
        public bool TryPlaceSelected()
        {
            return false;
        }

        // TODO Day 4: 바라본 블록의 인접 면을 설치 셀로 계산하세요.
        // Hint 1: TryGetTarget으로 hit과 block을 얻습니다.
        // Hint 2: PlacementGrid.GetAdjacentCell에 블록 위치와 hit.normal을 전달합니다.
        // Hint 3: 기본값 설정 → 대상 검사 → 인접 셀 계산 → true 반환 순서입니다.
        private bool TryGetPlacementCell(out Vector3Int cell)
        {
            cell = default;
            return false;
        }

        // TODO Day 4: 블록 또는 플레이어와 겹치는 설치 위치를 거부하세요.
        // Hint 1: Physics.CheckBox로 occupiedMask의 블록을 검사합니다.
        // Hint 2: 후보 Bounds와 playerCollider.bounds가 겹치는지도 확인합니다.
        // Hint 3: 블록 충돌 → 후보 Bounds → 플레이어 교차 검사 → 결과 반환 순서입니다.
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
