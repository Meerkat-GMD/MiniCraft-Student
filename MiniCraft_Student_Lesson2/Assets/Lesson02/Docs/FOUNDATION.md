# Lesson 2 Flow: 카메라 조준부터 블록 채굴까지 함께 만들기

**기초편 예상: 100~150분. 기존 30분 배정은 폐기합니다.** 강사가 코드를 짧게 입력하고 설명하면 학생도 같은 코드를 입력합니다. 오늘은 TODO 두 개뿐 아니라 블록 데이터, 조준, 강조 표시, 입력 연결까지 함께 만듭니다.

## 준비와 입력 규칙

Unity `6000.3.23f1`에서 이 Lesson의 `Assets/Lesson02/Scenes/MiniCraft.unity`를 엽니다. 이하 파일 위치는 `Assets/Lesson02/Scripts/` 기준입니다. Student 프로젝트에서는 이동만 먼저 동작하며 채굴은 아직 동작하지 않습니다.

이미 들어 있는 메서드도 수업 순서에 맞춰 **그 메서드 하나를 선택하고 아래 코드로 교체**합니다. 같은 이름의 메서드를 추가하지 않습니다. 필드 선언은 중복 입력하지 않습니다. 다른 메서드와 다음 차시의 안전한 뼈대는 남겨 둡니다. 코드 블록에는 메서드 선언과 중괄호가 포함됩니다. 파일 전체라고 표시한 블록만 파일 전체를 교체합니다.

기존 각 구간은 사용자 피드백에 따라 약 10~15분으로 다시 잡습니다. 실측값은 아닙니다. 설명과 입력, 동시 확인을 포함합니다.

## 기초편 순서 — 구간당 약 10~15분

| 구간 | 분 | 함께 만드는 내용 |
|---|---:|---|
| 순서대로 진행 | 10~15 | 블록 종류와 파괴 가능 데이터 |
| 순서대로 진행 | 10~15 | 카메라 참조와 Ray의 출발점 |
| 순서대로 진행 | 10~15 | 사거리·Layer를 적용한 Raycast |
| 순서대로 진행 | 10~15 | Collider에서 Block을 찾아 반환 |
| 순서대로 진행 | 10~15 | 강조 오브젝트와 숨기기 메서드 |
| 순서대로 진행 | 10~15 | 조준 대상에 따라 강조 표시 갱신 |
| 순서대로 진행 | 10~15 | 파괴 가능한 블록만 제거 |
| 순서대로 진행 | 10~15 | Update와 마우스 입력 연결 |
| 순서대로 진행 | 10~15 | Layer·거리·참조 오류를 함께 고치기 |
| 순서대로 진행 | 10~15 | 채굴 후 상태 정리와 최종 코드 완성 |

## 1. 블록을 데이터로 표현하기 — 약 10~15분

**함께 열 파일:** `Blocks/BlockType.cs`, `Blocks/Block.cs`.

먼저 enum은 블록에 붙이는 이름표라고 설명합니다. `None`은 아이템이 없다는 값, Dirt와 Stone은 재료, Bedrock은 파괴 불가 바닥입니다. enum 값과 Inspector의 Is Breakable은 서로 다른 정보입니다. 종류만 보고 부술 수 있다고 판단하지 않습니다.

`BlockType.cs` 전체를 함께 입력합니다.

```csharp
namespace MiniCraft
{
    public enum BlockType
    {
        None = 0,
        Dirt = 1,
        Stone = 2,
        Bedrock = 3
    }
}
```

이어서 `Block.cs` 전체를 함께 입력합니다.

```csharp
using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    public sealed class Block : MonoBehaviour
    {
        [SerializeField] private BlockType type = BlockType.Dirt;
        [SerializeField] private bool isBreakable = true;

        public BlockType Type => type;

        public bool IsBreakable => isBreakable;

#if UNITY_EDITOR
        public void Configure(BlockType blockType, bool canBreak)
        {
            type = blockType;
            isBreakable = canBreak;
        }
#endif
    }
}
```

강사는 `[SerializeField]`부터 `IsBreakable`까지 입력하고 잠시 멈춥니다. private 필드는 Inspector에서 설정하고, public 프로퍼티는 다른 코드가 읽는 통로임을 설명합니다. `Configure`는 에디터에서 월드를 준비하는 코드이므로 `#if UNITY_EDITOR`를 그대로 둡니다.

**동시 확인:** 씬의 Dirt와 Bedrock을 차례로 선택합니다. 두 오브젝트의 Type과 Is Breakable을 확인하고, Bedrock은 체크 해제된 상태를 유지합니다. Play를 눌러 아직 이동만 되는 시작 상태를 봅니다.

## 2. 화면 중앙에서 Ray 만들기 — 약 10~15분

**함께 열 파일:** `Interaction/BlockInteractor.cs`.

필드 `viewCamera`, `interactionDistance`, `blockMask`의 위치를 찾습니다. Inspector의 View Camera에 플레이어 카메라가 연결되어 있는지 함께 확인합니다. 화면 픽셀 좌표와 0~1의 Viewport 좌표를 비교하고, `(0.5, 0.5)`가 화면 가운데라는 것을 그림으로 설명합니다.

`TryGetTarget` 메서드를 다음 **중간 코드**로 교체합니다. 이 단계에서는 아직 false를 반환하므로 강조와 채굴이 작동하지 않는 것이 정상입니다.

```csharp
public bool TryGetTarget(out RaycastHit hit, out Block block)
{
    hit = default;
    block = null;

    if (viewCamera == null)
    {
        return false;
    }

    var ray = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
    Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.yellow);
    return false;
}
```

`out`은 성공 여부와 별도로 충돌 정보와 Block을 호출자에게 전달하는 통로입니다. 모든 반환 경로에서 값을 채워야 하므로 맨 위에서 기본값을 넣습니다. `return false`는 실패한 검색이며 오류를 던지는 동작이 아닙니다.

**동시 확인:** Play 상태에서 Scene 뷰의 Gizmos를 켜고 노란 선을 확인합니다. Game 뷰에서 시점을 바꾸면 선 방향이 바뀝니다. 선이 안 보이면 카메라 참조와 Gizmos부터 같이 확인합니다.

## 3. Raycast에 거리와 Layer 넣기 — 약 10~15분

같은 메서드를 아래 중간 코드로 교체합니다. 광선을 그리는 코드는 유지하고, 충돌을 검사하는 조건을 추가합니다.

```csharp
public bool TryGetTarget(out RaycastHit hit, out Block block)
{
    hit = default;
    block = null;

    if (viewCamera == null)
    {
        return false;
    }

    var ray = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
    Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.yellow);
    if (!Physics.Raycast(ray, out hit, interactionDistance,
            blockMask, QueryTriggerInteraction.Ignore))
    {
        return false;
    }

    return false;
}
```

강사는 인자를 하나씩 추가합니다. `ray`는 출발점과 방향, `hit`는 맞은 결과, `interactionDistance`는 최대 거리, `blockMask`는 검사할 Layer 집합입니다. `!`는 맞지 않았을 때 조기 반환하도록 조건을 뒤집습니다. Trigger를 무시하는 이유도 짚습니다.

**동시 확인:** 저장 후 Console의 컴파일 오류가 없는지 확인합니다. 강사는 Inspector에서 Block Mask에 실제 블록의 Layer가 선택되어 있는지 보여줍니다. 아직 Block을 반환하지 않아 강조가 나오지 않는 단계입니다.

## 4. 충돌체에서 Block 꺼내기 — 약 10~15분

중간 코드 전체를 아래 **최종 TryGetTarget**으로 교체합니다. 임시 `Debug.DrawRay`는 이번 교체에서 제거합니다.

```csharp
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
```

`hit.collider`는 충돌을 제공한 컴포넌트입니다. 그 오브젝트에서 `GetComponent<Block>()`으로 게임 규칙을 찾습니다. Collider가 있어도 Block이 없으면 채굴 대상이 아닙니다. 현재 프로젝트의 블록은 같은 GameObject에 두 컴포넌트가 붙어 있다는 전제를 보여줍니다.

**동시 확인:** 이제 기존 강조 코드가 실행되므로 가까운 블록 위에 강조가 보일 수 있습니다. 하늘을 보면 사라집니다. 강조가 안 보이면 Block 컴포넌트, Collider, Block Mask를 이 순서로 같이 확인합니다. 다음 시간에는 이 제공된 강조 코드도 직접 작성합니다.

## 5. 강조 오브젝트와 숨기기 — 약 10~15분

씬의 `Target Highlight`를 선택합니다. 큐브 크기는 `(1.03, 1.03, 1.03)`이고 Collider가 없는 것을 확인합니다. 블록보다 조금 크게 만들어 겹친 표면이 깜박이는 현상을 줄입니다. 제공된 강조 Material을 유지합니다. 완성 오브젝트가 있으므로 같은 이름으로 하나 더 만들지 않습니다.

`BlockInteractor`의 Target Highlight 필드에 이 오브젝트가 연결되어 있는지 확인하고 `HideHighlight`를 함께 교체합니다.

```csharp
private void HideHighlight()
{
    if (targetHighlight != null)
    {
        targetHighlight.SetActive(false);
    }
}
```

`SetActive(false)`는 오브젝트를 숨기는 것이고 `Destroy`는 제거하는 것입니다. 강조 오브젝트는 다음 블록에도 재사용하므로 삭제하지 않습니다. null 검사는 참조가 빠졌을 때 다른 게임 동작이 예외로 중단되는 것을 막습니다.

**동시 확인:** Play를 종료한 상태에서 강조 오브젝트를 비활성화한 뒤 저장합니다. 다시 Play하고 하늘을 봅니다. 시작부터 강조 큐브가 공중에 남아 있지 않은지 같이 확인합니다.

## 6. 대상이 바뀌면 강조도 옮기기 — 약 10~15분

같은 파일에서 `CurrentTarget` 프로퍼티 위치를 찾고, 아래 `UpdateTargetHighlight`를 함께 교체합니다.

```csharp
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
```

강사는 성공 분기를 먼저 입력합니다. `CurrentTarget = block`으로 기억한 뒤 강조의 위치를 맞추고 활성화합니다. 그다음 else를 입력해 이전 대상 참조와 표시를 모두 지웁니다. `_`는 이번 메서드에서 충돌 상세 정보가 필요 없다는 의미입니다.

**동시 확인:** 왼쪽 블록→오른쪽 블록→하늘 순서로 시점을 움직입니다. 강조가 한 곳에만 나타나고 하늘에서 숨겨지는 모습을 같이 확인합니다. 대상 저장과 화면 표시를 각각 어디서 처리했는지 강사가 코드를 가리킵니다.

## 7. 블록 하나를 제거하기 — 약 10~15분

`TryMineTarget`을 먼저 다음 중간 코드로 교체합니다. 채굴 후 강조 정리는 마지막 시간에 추가합니다.

```csharp
public bool TryMineTarget()
{
    if (!TryGetTarget(out _, out var block) || !block.IsBreakable)
    {
        return false;
    }

    Destroy(block.gameObject);
    return true;
}
```

`||`는 왼쪽이 true면 오른쪽을 평가하지 않습니다. 검색 실패 시 null인 block의 프로퍼티를 읽지 않게 되는 과정을 강사가 칠판에 두 경우로 나눠 설명합니다. `Destroy(block)`과 `Destroy(block.gameObject)`의 차이도 짚습니다. 전자는 컴포넌트만 없애므로 오늘은 오브젝트 전체를 제거합니다.

**동시 확인:** Dirt는 좌클릭으로 사라지고 Bedrock은 남습니다. 하늘 클릭에도 Console 오류가 없습니다. 이 차시에서는 수집을 하지 않으므로 핫바 수량이 늘지 않는 것이 정상입니다.

## 8. 입력과 기능 메서드 연결하기 — 약 10~15분

먼저 `Initialize`, 이어서 `Update`를 함께 교체합니다.

```csharp
public void Initialize(InventoryModel model)
{
    inventory = model;
}
```

```csharp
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
```

`MiniCraftGame`이 전달한 inventory를 저장합니다. 이 차시에서 수량을 사용하지 않아도 초기화된 게임인지 확인하는 데 참조가 쓰입니다. `GetMouseButtonDown(0)`은 누르기 시작한 프레임에만 true입니다. `UpdateTargetHighlight`는 매 프레임 실행되어야 하므로 클릭 조건 밖에 있습니다.

오른쪽 클릭은 다음 차시의 안전한 `TryPlaceSelected`를 호출하고 현재는 false만 반환합니다. 그 메서드는 완성하지 않습니다. Esc로 커서를 풀면 입력 처리가 어디에서 반환되는지 강사가 보여줍니다.

**동시 확인:** 클릭 한 번에 조준 블록 하나를 파괴합니다. Esc로 커서를 풀고 Inspector로 이동합니다. 다시 Game 뷰를 클릭하면 커서 잠금이 복원됩니다. 잠금 복원 클릭과 채굴의 실행 순서는 별도 제어하지 않으므로 그 클릭에서 블록이 사라질 수도 있음을 안내합니다.

## 9. 조준 문제를 강사와 함께 고치기 — 약 10~15분

새 과제를 내지 않고 강사가 아래 상황을 하나씩 만들고 전원이 같은 순서로 복구합니다. **Play Mode 안에서만** 값을 바꾸어 종료하면 원래 설정으로 돌아오게 합니다.

1. Block Mask를 Nothing으로 바꿉니다. 강조와 채굴이 함께 사라집니다. `Physics.Raycast`의 mask 인자를 가리키고 원래 선택으로 복구합니다.
2. Interaction Distance를 1로 바꿉니다. 먼 블록은 검색되지 않습니다. 블록에 다가갔다가 원래 값 5로 복구합니다.
3. View Camera 참조를 잠시 비웁니다. 오류 없이 검색이 실패합니다. 원래 카메라를 다시 연결합니다.

함께 다음 임시 한 줄을 `TryGetTarget`의 `var ray = ...` 바로 아래 넣어 선 길이와 사거리가 같은 값임을 확인합니다.

```csharp
Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.yellow);
```

확인 후 그 한 줄을 삭제하고 저장합니다. **동시 확인:** Play를 종료하고 다시 시작해 원래 사거리와 Layer로 채굴이 되는지 확인합니다.

## 10. 채굴 이후의 상태까지 마무리하기 — 약 10~15분

`TryMineTarget`을 아래 최종 코드로 함께 교체합니다.

```csharp
public bool TryMineTarget()
{
    if (!TryGetTarget(out _, out var block) || !block.IsBreakable)
    {
        return false;
    }

    Destroy(block.gameObject);
    CurrentTarget = null;
    HideHighlight();
    return true;
}
```

`Destroy` 호출 뒤에 `CurrentTarget = null`과 `HideHighlight()`를 넣습니다. 강사는 월드에서 제거하는 일, 코드가 기억한 대상을 비우는 일, 화면 표시를 숨기는 일이 서로 다른 처리임을 설명합니다. 다음 프레임의 갱신에만 맡기지 않고 채굴 성공 직후에도 정리합니다.

함께 코드에서 호출 순서를 따라갑니다. `Update → TryMineTarget → TryGetTarget → IsBreakable → Destroy → HideHighlight`입니다. 반환값 true는 이번 요청이 성공했다는 결과입니다.

**동시 확인:** 가까운 Dirt 채굴→Stone 채굴→Bedrock 클릭→하늘 클릭 순서로 강사와 같이 조작합니다. 사라진 블록 위에 강조가 남지 않고 Console 오류가 없는지 확인합니다. Play 종료 후 씬과 코드를 저장합니다. 런타임에 파괴한 블록은 Play 종료 시 복구됩니다.

## 수업 종료 상태

이동·시점·점프를 유지하면서 가까운 블록을 강조하고 파괴 가능한 블록만 제거합니다. 오늘 입력한 최종 메서드는 Teacher Lesson02 구현과 대응합니다. 다음 수업은 별도 Lesson03 프로젝트를 열어 수집과 인벤토리를 함께 만듭니다.


다음으로 [확장편](EXPANSION.md)을 강사와 함께 작성합니다. 기초편만으로 5시간 분량이라고 계산하지 않습니다.
