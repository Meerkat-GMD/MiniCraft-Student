# Lesson 4 확장: 설치 위치 미리보기·가능 판정·마지막 설치 취소

기초편을 마친 뒤 진행합니다. 파일 경로는 현재 Lesson의 `Assets/Lesson0N/Scripts/` 기준입니다. 새 파일은 Project 창에서 Scripts 아래 Extensions 폴더를 만들고 그 안에 생성합니다. 아래 파일 전체 코드는 완성 기준입니다. 강사가 안내된 메서드 묶음 순서로 입력하며, 파일의 호출 대상까지 입력한 뒤 저장합니다. 코드 전체를 붙여 넣고 넘어가지 않습니다.

기존 파일은 지정한 메서드만 교체합니다. InventoryModel처럼 **파일 전체 교체**라고 명시한 경우만 전체를 교체합니다. 같은 메서드나 필드를 중복 선언하지 않습니다. 새 기능 파일 작성이 끝나기 전에 기존 코드에 그 타입을 사용하는 연결 코드를 먼저 넣지 않습니다.

새 UI는 기존 핫바와 별개인 수업용 OnGUI로 만듭니다. Canvas 에셋·폰트를 새로 준비하지 않고 상태와 입력의 연결에 집중합니다. 영어 UI 문구는 기본 폰트로 표시합니다. 별도 개인 과제는 없습니다.

## 1. 설치 상태를 변경하지 않는 미리보기 조회 만들기

**기존 파일 Interaction/BlockInteractor.cs. 새 메서드 추가.** 설치와 같은 TryGetPlacementCell·FindPrefab·IsPlacementBlocked를 재사용합니다. 위치가 없으면 false, 위치는 있지만 막혔으면 true와 allowed=false입니다. 미리보기는 Instantiate나 수량 소비를 하지 않습니다.

```csharp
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
```

**강사와 동시 확인:** 메서드만 저장합니다. 표시 컴포넌트는 다음 단계에서 만듭니다.

## 2. 충돌체 없는 선 상자로 미리보기 만들기

**새 파일 Extensions/PlacementPreview.cs.** 여섯 묶음으로 입력합니다.

1. 참조 필드와 Corners 배열: 12개 모서리를 잇는 경로를 작성합니다. 일부 선분을 되짚어 한 LineRenderer로 연결합니다.
2. Awake: 자식 오브젝트와 LineRenderer를 생성합니다. Collider는 만들지 않습니다.
3. Material과 선 두께: Sprites/Default로 색을 표시하고 처음에는 숨깁니다.
4. Update의 실패 분기: 커서 해제·조준 실패·빈 슬롯이면 선을 숨깁니다.
5. 위치·색: 허용은 초록, 겹침은 빨강으로 표시합니다. Corners에 중심 좌표를 더해 월드 좌표를 채웁니다.
6. OnDisable·OnDestroy: 표시와 런타임 Material을 정리합니다.

useWorldSpace가 true이므로 부모가 플레이어처럼 움직여도 좌표를 직접 월드 기준으로 갱신합니다. 선 오브젝트가 자기 자신을 조준하거나 설치 공간을 막지 않는 이유는 Collider가 없기 때문입니다.

```csharp
using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BlockInteractor))]
    public sealed class PlacementPreview : MonoBehaviour
    {
        private BlockInteractor interactor;
        private LineRenderer outline;
        private Material material;
        private static readonly Vector3[] Corners =
        {
            new Vector3(-1,-1,-1), new Vector3(1,-1,-1), new Vector3(1,-1,1),
            new Vector3(-1,-1,1), new Vector3(-1,-1,-1), new Vector3(-1,1,-1),
            new Vector3(1,1,-1), new Vector3(1,-1,-1), new Vector3(1,1,-1),
            new Vector3(1,1,1), new Vector3(1,-1,1), new Vector3(1,1,1),
            new Vector3(-1,1,1), new Vector3(-1,-1,1), new Vector3(-1,1,1),
            new Vector3(-1,1,-1)
        };

        private void Awake()
        {
            interactor = GetComponent<BlockInteractor>();
            var preview = new GameObject("Placement Preview");
            preview.transform.SetParent(transform, false);
            outline = preview.AddComponent<LineRenderer>();
            outline.useWorldSpace = true;
            outline.positionCount = Corners.Length;
            outline.startWidth = outline.endWidth = 0.035f;
            material = new Material(Shader.Find("Sprites/Default"));
            outline.sharedMaterial = material;
            outline.enabled = false;
        }

        private void Update()
        {
            if (!interactor.enabled || Cursor.lockState != CursorLockMode.Locked
                || !interactor.TryGetPlacementPreview(out var position, out var allowed))
            {
                outline.enabled = false;
                return;
            }

            outline.enabled = true;
            var color = allowed ? Color.green : Color.red;
            outline.startColor = outline.endColor = color;
            for (var index = 0; index < Corners.Length; index++)
                outline.SetPosition(index, position + Corners[index] * 0.51f);
        }

        private void OnDisable()
        {
            if (outline != null) outline.enabled = false;
        }

        private void OnDestroy()
        {
            if (material != null) Destroy(material);
            if (outline != null) Destroy(outline.gameObject);
        }
    }
}
```

**강사와 동시 확인:** 파일 전체를 저장합니다. 아직 자동 연결 전이므로 씬에는 새 선이 안 나옵니다.

## 3. 마지막 설치 기록과 생성 성공 지점 연결

**기존 파일 Interaction/BlockInteractor.cs.** inventory 필드 아래에 `private GameObject lastPlaced;`를 한 번 추가하고 TryPlaceSelected를 아래 코드로 교체합니다. 수량 소비까지 성공한 뒤에만 lastPlaced를 갱신합니다. 실패한 설치는 마지막 성공 기록을 덮어쓰지 않습니다.

```csharp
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
    lastPlaced = placed;
    return true;
}
```

**강사와 동시 확인:** 컴파일 오류가 없고 기존 설치·수량 소비가 계속 작동하는지 확인합니다.

## 4. 환불 가능한 경우에만 설치 취소

**같은 파일에 새 메서드 추가.** 마지막으로 설치한 블록 한 개만 취소합니다. 월드에 처음부터 있던 블록과 이미 채굴한 블록은 취소 대상이 아닙니다. 인벤토리가 가득 차 환불할 수 없으면 블록을 남깁니다. 이 기능은 다단계 Undo 스택이 아닙니다.

```csharp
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
```

**강사와 동시 확인:** Add 성공을 확인한 뒤 비활성화·제거·참조 초기화하는 순서를 같이 읽습니다.

## 5. 채굴과 취소의 중복 환불 막기

**같은 파일 TryMineTarget 교체.** 마지막 설치 블록을 채굴하면 lastPlaced를 비웁니다. 그렇지 않으면 채굴 성공과 Z 입력이 같은 프레임에 들어올 때 두 번 환불될 수 있습니다. SetActive(false)는 Destroy가 처리되기 전에 다시 검색되는 것도 막습니다.

```csharp
public bool TryMineTarget()
{
    if (inventory == null
        || !TryGetTarget(out var hit, out var block)
        || !block.IsBreakable
        || !inventory.Add(block.Type))
    {
        return false;
    }
    if (lastPlaced == block.gameObject) lastPlaced = null;
    block.gameObject.SetActive(false);
    Destroy(block.gameObject);
    CurrentTarget = null;
    HideHighlight();
    return true;
}
```

**강사와 동시 확인:** 같은 블록을 설치→채굴→Z 순서로 조작하고 수량이 추가로 늘지 않는지 함께 확인합니다.

## 6. Z 입력과 초기화 연결

**BlockInteractor.Update 전체 교체.** 기존 시간 기반 채굴 조건을 유지하고 Z 입력을 추가합니다.

```csharp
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
```

**강사와 동시 확인:** Z 입력을 두 번 해도 한 번만 환불되는 호출 경로를 확인합니다.

## 7. 미리보기 컴포넌트 자동 연결

**Game/MiniCraftGame.Awake 전체 교체.** 이전 채굴·인벤토리 확장을 유지하고 PlacementPreview를 추가합니다.

```csharp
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
```

**강사와 동시 확인:** Play를 다시 시작합니다. 빈 칸 초록→플레이어가 들어선 칸 빨강→빈 슬롯에서 숨김→설치→Z 환불을 강사와 함께 수행합니다. 미리보기만 움직일 때 수량이 줄어들지 않습니다.
