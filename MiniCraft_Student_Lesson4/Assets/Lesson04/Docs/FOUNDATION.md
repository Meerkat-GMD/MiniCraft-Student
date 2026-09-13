# Lesson 4 Flow: 격자 좌표부터 블록 설치까지 함께 만들기

**기초편 예상: 100~150분. 기존 30분 배정은 폐기합니다.** 강사가 좌표 계산을 설명하고 학생과 같은 코드를 입력합니다. 기존 설치 TODO뿐 아니라 격자 변환, 프리팹 검색, 충돌 판정, 수량 소비까지 함께 연결합니다.

## 준비와 입력 규칙

Unity `6000.3.23f1`에서 `Assets/Lesson04/Scenes/MiniCraft.unity`를 엽니다. 이하 파일 위치는 `Assets/Lesson04/Scripts/` 기준입니다. 이동·채굴·수집·숫자 선택은 완성되어 있고, 설치는 아직 동작하지 않습니다.

코드 블록은 **동일한 이름의 메서드 전체를 교체**하는 단위입니다. 이미 완성된 보조 메서드도 이 순서로 다시 입력합니다. 클래스를 지우거나 같은 메서드를 추가하지 않습니다. Play Mode에서 수정한 오브젝트 값은 종료하면 복구되므로, 최종 Inspector 연결은 Play를 종료한 상태에서 확인하고 저장합니다.

기존 각 구간은 사용자 피드백에 따라 약 10~15분으로 다시 잡습니다. 실측값은 아닙니다. 설명과 입력, 동시 확인을 포함합니다.

## 기초편 순서 — 구간당 약 10~15분

| 구간 | 분 | 함께 만드는 내용 |
|---|---:|---|
| 순서대로 진행 | 10~15 | 정수 격자와 월드 좌표 변환 |
| 순서대로 진행 | 10~15 | 표면 법선에서 여섯 방향 찾기 |
| 순서대로 진행 | 10~15 | 현재 블록 옆의 셀 계산 |
| 순서대로 진행 | 10~15 | Raycast 결과를 설치 좌표로 연결 |
| 순서대로 진행 | 10~15 | 선택한 종류로 프리팹 검색 |
| 순서대로 진행 | 10~15 | 이미 차 있는 공간 검사 |
| 순서대로 진행 | 10~15 | 플레이어와 겹치는 설치 방지 |
| 순서대로 진행 | 10~15 | 블록 생성과 수량 소비 연결 |
| 순서대로 진행 | 10~15 | 우클릭 입력과 Inspector 연결 |
| 순서대로 진행 | 10~15 | 성공·실패 흐름을 함께 완성 확인 |

## 1. 정수 격자와 월드 좌표 — 약 10~15분

**파일:** `Interaction/PlacementGrid.cs`.

이 프로젝트의 블록 크기는 1이고 중심은 정수 좌표입니다. 강사는 `(0, 0, 0)`의 블록 옆에 `(1, 0, 0)`의 블록을 그립니다. `Vector3Int`는 셀 번호, `Vector3`는 월드 위치를 표현합니다. 단위가 같아도 용도를 구분해 메서드를 둡니다.

기존 `ToWorld`를 함께 교체합니다.

```csharp
public static Vector3 ToWorld(Vector3Int cell)
{
    return cell;
}
```

`static`이므로 PlacementGrid를 씬에 붙이거나 new로 만들지 않고 클래스 이름으로 호출합니다. 현재 규칙에서는 cell을 바로 반환해도 자동으로 Vector3로 변환됩니다. 블록 크기가 달라지면 이 규칙부터 바꿔야 하므로 이번 수업에서는 크기 1을 유지합니다.

**동시 확인:** Play 종료 상태에서 제공된 블록 프리팹의 Scale이 `(1, 1, 1)`인지 확인합니다. 씬의 블록 몇 개를 선택하고 중심 좌표가 정수인지 같이 확인합니다. 위치는 바꾸지 않습니다.

## 2. 맞은 면의 방향 찾기 — 약 10~15분

`GetFaceDirection`을 아래 코드로 함께 교체합니다.

```csharp
private static Vector3Int GetFaceDirection(Vector3 normal)
{
    var absolute = new Vector3(
        Mathf.Abs(normal.x),
        Mathf.Abs(normal.y),
        Mathf.Abs(normal.z));

    if (absolute.x >= absolute.y && absolute.x >= absolute.z)
    {
        return new Vector3Int(normal.x >= 0f ? 1 : -1, 0, 0);
    }

    if (absolute.y >= absolute.z)
    {
        return new Vector3Int(0, normal.y >= 0f ? 1 : -1, 0);
    }

    return new Vector3Int(0, 0, normal.z >= 0f ? 1 : -1);
}
```

강사는 먼저 절댓값 세 개를 입력합니다. 가장 큰 성분을 찾으면 어느 축의 면인지 알 수 있고, 원래 부호를 보면 그 축의 양쪽 중 어느 방향인지 알 수 있습니다. 결과는 오른쪽 `(1,0,0)`, 왼쪽 `(-1,0,0)`, 위 `(0,1,0)`, 아래 `(0,-1,0)`, 앞 `(0,0,1)`, 뒤 `(0,0,-1)` 중 하나입니다.

비교 순서가 x→y→z이므로 성분 크기가 같은 경우에도 방향을 하나로 결정합니다. 블록은 축에 정렬된 큐브라는 전제를 확인합니다. 경사 블록이나 회전 건축 기능은 만들지 않습니다.

**동시 확인:** 저장 후 강사가 법선 `(0,1,0)`과 `(-1,0,0)`을 코드에 대입해 분기를 따라갑니다. 전원이 같은 반환 지점을 확인합니다. 아직 설치 입력은 완성하지 않았습니다.

## 3. 블록 중심에 방향 더하기 — 약 10~15분

같은 파일의 `GetAdjacentCell`을 교체합니다.

```csharp
public static Vector3Int GetAdjacentCell(Vector3 blockCenter, Vector3 hitNormal)
{
    return Vector3Int.RoundToInt(blockCenter) + GetFaceDirection(hitNormal);
}
```

`RoundToInt(blockCenter)`로 중심을 정수 셀로 바꾸고 방금 만든 방향을 더합니다. 강사는 중심 `(2,3,4)`에서 윗면이면 `(2,4,4)`, 왼쪽이면 `(1,3,4)`가 되는 계산을 보여줍니다.

충돌 지점 `hit.point`가 아니라 `block.transform.position`을 기준으로 하는 이유를 설명합니다. 표면 가장자리에서도 블록 중심에 한 칸을 더하면 결과가 안정적입니다. 화면상 가까워 보이는 위치에 대충 더하는 방식과 실제 격자 계산을 그림으로 비교합니다.

**동시 확인:** 전원이 같은 세 메서드 `GetAdjacentCell`, `GetFaceDirection`, `ToWorld`가 있는지 확인하고 저장합니다. `PlacementGrid`의 클래스 이름과 파일 이름을 다시 확인합니다.

## 4. 조준 결과를 설치 셀로 바꾸기 — 약 10~15분

**파일:** `Interaction/BlockInteractor.cs`.

`TryGetPlacementCell`을 함께 교체합니다.

```csharp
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
```

검색 실패 시 cell은 기본값이지만, 호출자는 false를 보고 설치를 중단해야 합니다. 기본 좌표 `(0,0,0)`을 유효한 검색 결과로 취급하지 않습니다. 검색 성공 시 block의 중심과 hit.normal을 앞에서 만든 함수로 전달합니다.

강사는 Lesson02의 `TryGetTarget`을 열어 hit와 block이 어떻게 채워졌는지 짧게 연결합니다. 같은 Raycast 결과를 채굴과 설치가 공유하지만, 채굴은 대상 자체를 제거하고 설치는 대상의 옆 칸을 구합니다.

**동시 확인:** 저장합니다. 기존 강조가 조준한 블록을 따라 움직이는지 Play에서 확인합니다. 강조된 블록 자체가 설치 위치는 아니며, 클릭한 면 바깥이 설치 위치라는 것을 강사가 보여줍니다.

## 5. 선택 슬롯에서 프리팹 찾기 — 약 10~15분

같은 파일 맨 위의 `BlockPrefabEntry`를 확인합니다. type과 prefab 두 필드가 한 쌍입니다. Inspector의 Block Prefabs에는 Dirt와 Stone이 각각 대응합니다. 씬 안의 블록이 아니라 Project 창의 프리팹 에셋을 연결합니다.

`FindPrefab`을 함께 교체합니다.

```csharp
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
```

`foreach`는 배열의 항목을 차례로 읽습니다. 일치하는 type을 찾으면 반환하며, 끝까지 없으면 null입니다. None이나 Bedrock은 설치용 프리팹을 등록하지 않습니다.

강사는 Inspector에서 배열 크기 2, Element 0의 Dirt와 프리팹, Element 1의 Stone과 프리팹을 함께 확인합니다. 기존 값을 그대로 사용하되 빠진 참조가 있으면 같은 이름의 프리팹 에셋을 연결합니다. `Block Prefabs` 배열을 비우지 않습니다.

**동시 확인:** Play에서 숫자 1과 2로 선택된 재료가 달라지는지 확인합니다. 아직 설치가 안 되는 것은 다음 생성 코드가 남아 있기 때문입니다.

## 6. 이미 차 있는 공간 검사 — 약 10~15분

`IsPlacementBlocked`를 우선 다음 **중간 코드**로 교체합니다.

```csharp
private bool IsPlacementBlocked(Vector3 position)
{
    return Physics.CheckBox(
        position,
        Vector3.one * 0.45f,
        Quaternion.identity,
        occupiedMask,
        QueryTriggerInteraction.Ignore);
}
```

`CheckBox`의 두 번째 인자는 전체 크기가 아니라 절반 크기입니다. 0.45면 검사 상자의 전체 폭은 0.9입니다. 블록 한 칸 크기보다 조금 작게 하여 옆 블록과 표면이 닿는 것만으로 막히는 일을 줄입니다. Quaternion.identity는 회전 없는 검사입니다.

강사는 Block Mask와 Occupied Mask를 구분합니다. 전자는 조준 후보를 고르고 후자는 설치 공간을 막는 충돌체를 고릅니다. 이름이 비슷하더라도 용도가 다르므로 이 메서드에서는 occupiedMask를 씁니다.

**동시 확인:** Play 종료 상태에서 Occupied Mask에 실제 월드 블록 Layer가 포함되어 있는지 확인합니다. Collider가 없는 강조 오브젝트는 공간을 막지 않습니다. 이 단계에서는 플레이어 겹침을 아직 명시적으로 검사하지 않습니다.

## 7. 플레이어가 끼이지 않게 하기 — 약 10~15분

`IsPlacementBlocked` 전체를 아래 **최종 코드**로 교체합니다.

```csharp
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
```

공간에 충돌체가 있으면 먼저 true를 반환하고, 비어 있을 때도 플레이어 Bounds와 겹치는지 추가 확인합니다. `new Bounds(position, Vector3.one * 0.9f)`의 크기는 전체 크기입니다. CheckBox의 절반 크기 0.45와 혼동하지 않도록 두 값을 나란히 설명합니다.

Bounds는 축에 정렬된 상자 범위이므로 플레이어의 실제 캡슐보다 보수적으로 막을 수 있습니다. 오늘은 플레이어 몸속에 블록이 생기지 않는 안전한 규칙을 우선합니다. Player Collider에는 플레이어의 CharacterController를 연결합니다.

**동시 확인:** Player Collider 참조가 비어 있지 않은지 함께 확인합니다. 강사는 `playerCollider != null`의 의미를 설명하면서, null 검사가 있어도 참조를 일부러 비운 채 수업을 끝내지 않도록 안내합니다.

## 8. 생성하고 수량 소비하기 — 약 10~15분

기존 `TryPlaceSelected`를 아래 완성 코드로 교체합니다. 강사는 조건 검사, 프리팹 생성, 소비 순서로 세 번 나누어 입력합니다.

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
    return true;
}
```

선택 슬롯의 Amount가 0이거나 프리팹이 없거나 공간이 막혀 있으면 아무것도 만들지 않습니다. `Instantiate`는 프리팹 에셋을 수정하는 것이 아니라 월드에 새 인스턴스를 만듭니다.

생성 후 소비에 실패한 경우에는 방금 만든 오브젝트를 Destroy합니다. 성공한 설치 한 번당 수량이 한 개 줄어야 합니다. `TryConsumeSelected(out _)`는 이번에는 소비 종류를 다시 사용할 필요가 없어서 out 결과를 버립니다.

**동시 확인:** Play에서 숫자 1로 Dirt를 선택하고 앞 블록의 옆면을 우클릭합니다. Dirt 하나가 생기고 수량이 한 개 감소합니다. 숫자 2로 Stone을 선택해 다른 면에 설치합니다. 색과 수량이 각각 맞는지 확인합니다.

## 9. 입력과 참조를 끝까지 연결하기 — 약 10~15분

제공된 `Update`도 함께 다시 입력합니다.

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
}
```

왼쪽 클릭은 수집, 오른쪽 클릭은 설치입니다. 두 기능이 같은 인벤토리를 사용하기 때문에 설치한 뒤 채굴하면 해당 재료를 다시 얻습니다. `Cursor.lockState`가 해제되어 있으면 입력 처리를 중단하는 지점을 함께 찾습니다.

Play를 종료하고 강사와 같은 순서로 View Camera→Block Mask→Occupied Mask→Player Collider→Block Prefabs 두 항목을 확인합니다. 씬을 저장한 다음 다시 실행합니다.

**동시 확인:** Dirt 설치→설치한 Dirt 채굴을 한 번씩 합니다. 시작 수량과 같은 값으로 돌아옵니다. Play를 종료하고 새로 시작하면 월드가 원래 상태로 돌아옵니다. 저장 기능과 설치 기능을 혼동하지 않게 설명합니다.

## 10. 성공과 실패 경로를 같이 따라가기 — 약 10~15분

강사와 전원이 같은 동작을 합니다. 새 문제를 내거나 개인 건축 시간을 주지 않습니다.

1. 빈 5번 슬롯을 선택하고 우클릭합니다. `slot.Amount <= 0`에서 중단되고 블록이 생기지 않습니다.
2. 재료 슬롯을 선택하고 하늘을 우클릭합니다. `TryGetPlacementCell`이 false이므로 중단됩니다.
3. 가까운 바닥을 조준하되 설치될 공간 안에 플레이어가 들어가도록 위치를 잡고 우클릭합니다. 겹침 검사 때문에 수량이 그대로입니다. 몸을 옮기면 같은 면에 설치할 수 있습니다.
4. 블록의 위·옆면에 각각 설치하며 한 칸씩 붙는 것을 봅니다. 바닥 아래쪽 면은 지형 때문에 보이지 않을 수 있으므로 강사가 공중에 설치한 블록의 아랫면을 사용합니다.

강사는 매 실패 직후 `TryPlaceSelected`의 해당 return을 가리킵니다. 마지막으로 아래 두 줄을 **TryPlaceSelected 안의 기존 두 줄과 대조하며 다시 입력**해 생성 실패 정리의 위치를 확인합니다. 아래는 별도 추가 코드가 아닙니다.

```csharp
Destroy(placed);
return false;
```

**동시 확인:** 최종 메서드에 이 두 줄이 소비 실패 if 안에만 있는지 확인합니다. 성공 분기 끝은 `return true;`입니다. Play를 종료하고 코드·씬을 저장합니다.

## 수업 종료 상태

선택 재료가 조준 면의 옆 칸에 설치됩니다. 빈 슬롯·조준 실패·점유 공간·플레이어 겹침은 설치를 막습니다. 성공한 설치만 한 개 소비합니다. 다음 Lesson05에서는 이 성공 지점에 소리와 파티클을 함께 연결합니다.


다음으로 [확장편](EXPANSION.md)을 강사와 함께 작성합니다. 기초편만으로 5시간 분량이라고 계산하지 않습니다.
