# Lesson 3 Flow: 수집·인벤토리·핫바를 함께 만들기

**기초편 예상: 100~150분. 기존 30분 배정은 폐기합니다.** 강사와 같은 순서로 데이터 모델부터 화면 표시까지 코드를 입력합니다. 오늘의 흐름은 `블록 채굴 → 수량 변경 → Changed 이벤트 → 핫바 갱신`입니다.

## 준비와 입력 규칙

Unity `6000.3.23f1`에서 `Assets/Lesson03/Scenes/MiniCraft.unity`를 엽니다. 이하 파일 위치는 `Assets/Lesson03/Scripts/` 기준입니다. 이전 수업 파일을 복사하지 않습니다. 이동과 조준·강조 표시, Lesson02에서 완성한 채굴은 시작부터 동작합니다. 처음에는 블록만 사라지고 인벤토리 수량은 늘지 않습니다. 오늘은 기존 채굴 메서드에 수집 조건을 덧붙입니다.

기존 메서드는 이름을 찾아 **메서드 전체를 해당 코드로 교체**합니다. 필드는 확인만 하고 중복 선언하지 않습니다. 새 메서드라고 명시한 경우에만 클래스 안에 추가합니다. 이미 제공된 보조 코드도 해당 단계에서 함께 다시 입력합니다. 전체 코드를 미리 지우지 않습니다.

기존 각 구간은 사용자 피드백에 따라 약 10~15분으로 다시 잡습니다. 실측값은 아닙니다. 설명과 입력, 동시 확인을 포함합니다.

## 기초편 순서 — 구간당 약 10~15분

| 구간 | 분 | 함께 만드는 내용 |
|---|---:|---|
| 순서대로 진행 | 10~15 | 슬롯의 종류·수량과 모델 구조 |
| 순서대로 진행 | 10~15 | 저장 가능한 종류와 슬롯 검색 |
| 순서대로 진행 | 10~15 | 같은 종류 누적과 빈 슬롯 추가 |
| 순서대로 진행 | 10~15 | 슬롯 선택과 아이템 한 개 소비 |
| 순서대로 진행 | 10~15 | 한 슬롯의 아이콘·수량·배경 표시 |
| 순서대로 진행 | 10~15 | 전체 핫바 렌더와 초기화 |
| 순서대로 진행 | 10~15 | 숫자 키 입력을 선택 상태로 연결 |
| 순서대로 진행 | 10~15 | 게임 초기화와 Changed 이벤트 연결 |
| 순서대로 진행 | 10~15 | 채굴 성공을 수집으로 연결 |
| 순서대로 진행 | 10~15 | 소비·빈 슬롯 표시를 함께 연결 확인 |

## 1. 슬롯 데이터와 모델 구조 — 약 10~15분

**파일:** `Inventory/InventorySlot.cs`, `Inventory/InventoryModel.cs`.

강사는 슬롯을 두 칸짜리 표로 그립니다. Type에는 Dirt, Amount에는 8을 적습니다. 화면의 첫 번째 칸은 배열 인덱스 0이며, 키보드 숫자 1과 값이 다르다는 점을 먼저 설명합니다.

`InventorySlot.cs` 전체를 함께 입력합니다.

```csharp
using System;

namespace MiniCraft
{
    [Serializable]
    public readonly struct InventorySlot
    {
        public InventorySlot(BlockType type, int amount)
        {
            Type = type;
            Amount = amount;
        }

        public BlockType Type { get; }

        public int Amount { get; }
    }
}
```

`readonly struct`이므로 수량을 바꿀 때 기존 슬롯의 Amount를 직접 대입하지 않고 새 슬롯으로 교체합니다. 이어 `InventoryModel`의 다음 선언을 **기존 코드에서 확인하고 같은 위치에서 다시 입력**합니다. 다른 메서드는 남겨 둡니다.

```csharp
private readonly InventorySlot[] slots;

public event Action Changed;

public int SelectedIndex { get; private set; }

public IReadOnlyList<InventorySlot> Slots => slots;
```

생성자도 교체합니다.

```csharp
public InventoryModel(int capacity)
{
    if (capacity <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(capacity));
    }

    slots = new InventorySlot[capacity];
}
```

파일 위쪽의 `using System;`, `using System.Collections.Generic;`을 유지합니다. 이 클래스는 MonoBehaviour가 아니므로 씬에 붙이지 않습니다. `new InventoryModel(5)`로 다섯 슬롯을 만들고 게임 코드가 보관합니다.

**동시 확인:** 저장 후 Console 오류가 없는지 확인합니다. 아직 Add가 false라서 시작 재료가 화면에 안 보이는 상태를 같이 봅니다. UI 오류라고 단정하지 않고 데이터가 아직 채워지지 않았다고 설명합니다.

## 2. 저장 규칙과 검색 메서드 — 약 10~15분

`InventoryModel` 클래스의 마지막 중괄호 **안쪽**에 `CanStore`와 `FindSlot` 두 메서드를 추가합니다. 학생 뼈대에는 없는 메서드입니다. 교사 프로젝트에서 따라 하는 경우에는 기존 메서드를 교체합니다.

```csharp
private static bool CanStore(BlockType type)
{
    return type == BlockType.Dirt || type == BlockType.Stone;
}
```

```csharp
private int FindSlot(BlockType type)
{
    for (var index = 0; index < slots.Length; index++)
    {
        if (slots[index].Type == type)
        {
            return index;
        }
    }

    return -1;
}
```

`-1`은 찾지 못했다는 약속이고 실제 배열 인덱스로 사용하면 안 됩니다. `FindSlot(BlockType.None)`도 같은 검색을 재사용해서 빈 슬롯을 찾습니다. 현재 수업의 저장 규칙은 Dirt와 Stone만 허용하며, 같은 종류는 하나의 슬롯에 누적합니다. 스택 상한은 두지 않습니다.

이제 기존 `Count`를 교체합니다.

```csharp
public int Count(BlockType type)
{
    var index = FindSlot(type);
    return index < 0 ? 0 : slots[index].Amount;
}
```

강사는 슬롯 배열 `[Dirt 8, Stone 8, None 0, None 0, None 0]`을 그려 반복문을 한 칸씩 따라갑니다. Dirt 검색은 0, Stone은 1, Bedrock은 -1입니다. Count에서 -1을 확인한 다음에만 배열에 접근하는 이유를 설명합니다.

**동시 확인:** 저장하고 Console 오류를 확인합니다. 생성자·검색·조회가 연결됐지만 아직 화면 변화는 없다는 것을 같이 확인합니다.

## 3. Add로 아이템 누적하기 — 약 10~15분

`InventoryModel.Add`를 아래 코드로 교체합니다. 강사는 유효성 검사까지 입력한 후, 같은 종류 검색, 빈 슬롯 검색, 실제 변경 순으로 나눠 입력합니다.

```csharp
public bool Add(BlockType type, int amount = 1)
{
    if (!CanStore(type) || amount <= 0)
    {
        return false;
    }

    var index = FindSlot(type);
    if (index < 0)
    {
        index = FindSlot(BlockType.None);
    }

    if (index < 0)
    {
        return false;
    }

    var currentAmount = slots[index].Amount;
    slots[index] = new InventorySlot(type, currentAmount + amount);
    Changed?.Invoke();
    return true;
}
```

`amount = 1`은 수량을 생략하면 한 개 추가한다는 뜻입니다. `Changed?.Invoke()`는 구독자가 있을 때만 호출합니다. 성공 전에 이벤트를 보내면 화면이 이전 값을 읽을 수 있으므로 슬롯을 교체한 뒤 알립니다.

함께 종이에 호출을 따라갑니다. 첫 `Add(Dirt, 8)`은 빈 슬롯에 8개를 넣고 다음 `Add(Dirt)`는 같은 슬롯을 9개로 만듭니다. `Add(None)`과 `Add(Stone, 0)`은 false이며 변경하지 않습니다. 기본 게임은 두 종류만 저장하므로 다섯 슬롯 전체가 서로 다른 재료로 꽉 차는 상황은 정상 조작으로 만들 수 없습니다. 실패 분기를 설명하기 위해 억지로 그 상황을 시연하지 않습니다.

**동시 확인:** 저장하고 Play합니다. 데이터는 시작 재료를 받을 수 있지만 RenderSlot이 비어 있어 화면은 여전히 비어 있을 수 있습니다. 강사는 다음 단계의 UI 연결 전임을 설명합니다.

## 4. 선택 상태와 한 개 소비 — 약 10~15분

먼저 `Select`를 교체합니다.

```csharp
public bool Select(int index)
{
    if (index < 0 || index >= slots.Length)
    {
        return false;
    }

    if (SelectedIndex != index)
    {
        SelectedIndex = index;
        Changed?.Invoke();
    }

    return true;
}
```

유효 범위는 0 이상, slots.Length 미만입니다. 같은 슬롯을 다시 선택하면 성공은 반환하지만 Changed를 다시 보내지 않습니다. 선택 값이 그대로이기 때문입니다.

이어서 `TryConsumeSelected`를 교체합니다.

```csharp
public bool TryConsumeSelected(out BlockType type)
{
    var slot = slots[SelectedIndex];
    type = slot.Type;

    if (slot.Type == BlockType.None || slot.Amount <= 0)
    {
        type = BlockType.None;
        return false;
    }

    var remaining = slot.Amount - 1;
    slots[SelectedIndex] = remaining == 0
        ? new InventorySlot(BlockType.None, 0)
        : new InventorySlot(slot.Type, remaining);
    Changed?.Invoke();
    return true;
}
```

선택 슬롯을 읽고 빈 슬롯이면 실패합니다. 한 개 남은 슬롯은 `None, 0`으로 교체하며, 그보다 많으면 같은 종류의 수량만 줄입니다. `out type`은 소비한 종류를 호출자에게 알려줍니다.

**동시 확인:** 강사가 Dirt 2→Dirt 1→None 0의 세 상태를 코드 옆에 적고 전원이 같이 확인합니다. 설치는 다음 차시이므로 지금 우클릭으로 수량이 줄지 않습니다. 실제 소비 실행은 마지막 시간에 임시 메뉴로 함께 확인합니다.

## 5. 슬롯 하나를 화면에 그리기 — 약 10~15분

**파일:** `UI/HotbarView.cs`.

씬에서 HotbarView가 붙은 오브젝트를 선택합니다. Backgrounds, Icons, Amount Labels 배열의 Size가 5이며 같은 인덱스끼리 한 슬롯의 구성 요소인지 확인합니다. 이 프로젝트는 `UnityEngine.UI.Text`를 사용하므로 TMP 컴포넌트로 바꾸지 않습니다.

먼저 제공된 `GetIcon`을 함께 다시 입력합니다.

```csharp
private Sprite GetIcon(BlockType type)
{
    return type switch
    {
        BlockType.Dirt => dirtIcon,
        BlockType.Stone => stoneIcon,
        _ => null
    };
}
```

이어서 학생용의 `RenderSlot`을 교체합니다.

```csharp
private void RenderSlot(int index, InventorySlot slot, bool selected)
{
    backgrounds[index].color = selected ? selectedColor : normalColor;
    icons[index].sprite = GetIcon(slot.Type);
    icons[index].enabled = slot.Type != BlockType.None;
    amountLabels[index].text = slot.Amount > 0
        ? slot.Amount.ToString()
        : string.Empty;
}
```

삼항 연산자를 배경색부터 설명한 뒤 같은 형태를 수량 문자열에도 적용합니다. 빈 슬롯은 아이콘을 끄고 글자를 지웁니다. 배경을 꺼 버리면 선택 가능한 빈 칸까지 사라지므로 배경은 유지합니다.

**동시 확인:** Play를 다시 시작해 Dirt·Stone 아이콘과 시작 수량이 보이는지 같이 확인합니다. 재시작이 필요한 이유는 시작 재료를 넣는 Awake가 시작할 때 호출되기 때문입니다.

## 6. 전체 슬롯을 갱신하기 — 약 10~15분

같은 파일에서 `Initialize`와 `Render`를 교체합니다.

```csharp
public void Initialize(InventoryModel model)
{
    inventory = model;
    Render(model);
}
```

```csharp
public void Render(InventoryModel model)
{
    if (model == null)
    {
        return;
    }

    var count = Mathf.Min(model.Slots.Count, backgrounds.Length, icons.Length, amountLabels.Length);
    for (var index = 0; index < count; index++)
    {
        RenderSlot(index, model.Slots[index], index == model.SelectedIndex);
    }
}
```

배열 길이의 최솟값을 쓰면 서로 다른 길이 때문에 범위를 벗어나는 문제를 줄일 수 있습니다. 그러나 배열 원소에 null이 들어 있는 문제까지 해결하지는 않으므로 Inspector 참조를 모두 연결해야 합니다.

`RenderSlot`의 세 번째 인자는 지금 순회하는 인덱스와 선택된 인덱스가 같은지 비교한 bool입니다. 강사는 첫 번째 슬롯일 때 true, 두 번째 슬롯일 때 false가 되는 과정을 보여줍니다.

**동시 확인:** Play를 다시 시작합니다. 첫 칸의 배경만 선택 색이고 마지막 빈 칸은 수량 글자가 없는지 확인합니다. 글자가 안 보이면 Amount Labels 원소와 Text 색을 강사와 같이 확인합니다.

## 7. 숫자 키로 슬롯 선택하기 — 약 10~15분

학생용 `HandleSlotSelection`을 교체합니다.

```csharp
private void HandleSlotSelection()
{
    for (var index = 0; index < 5; index++)
    {
        if (Input.GetKeyDown(KeyCode.Alpha1 + index))
        {
            inventory.Select(index);
        }
    }
}
```

이어서 `Update`도 함께 입력합니다.

```csharp
private void Update()
{
    if (inventory != null)
    {
        HandleSlotSelection();
    }
}
```

배열 0은 숫자 키 1, 배열 4는 숫자 키 5에 대응합니다. 입력 처리에서 배경색을 직접 바꾸지 않고 Select에 요청하면, 선택 상태와 UI가 같은 데이터를 사용합니다. 숫자 키를 누르고 있는 동안이 아니라 누르기 시작한 순간만 처리합니다.

**동시 확인:** 강사와 함께 1→2→5→1을 누릅니다. 빈 5번 슬롯도 선택되며 선택 색은 항상 한 칸만 표시됩니다.

**교사용 구조 차이:** 교사 완성본은 숫자 키 반복문이 Update 안에 있고 슬롯 렌더 코드가 Render 안에 있습니다. 학생용은 학습을 위해 HandleSlotSelection과 RenderSlot으로 분리되어 있습니다. 교사는 수업 진행 시 학생용 프로젝트 복사본을 사용하고, 완성본에서는 대응 코드의 동작을 비교합니다. 교사 완성본에 학생 메서드를 무조건 중복 추가하지 않습니다.

## 8. 모델을 만들고 이벤트 연결하기 — 약 10~15분

**파일:** `Game/MiniCraftGame.cs`.

이 파일은 제공되어 있지만 이번 시간에는 실제로 함께 다시 입력합니다. 먼저 `HandleInventoryChanged`, `OnDestroy`, 마지막에 `Awake` 순서로 교체합니다.

```csharp
private void HandleInventoryChanged()
{
    hotbarView.Render(Inventory);
}
```

```csharp
private void OnDestroy()
{
    if (Inventory != null && hotbarView != null)
    {
        Inventory.Changed -= HandleInventoryChanged;
    }
}
```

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
}
```

하나의 InventoryModel을 BlockInteractor와 HotbarView에 같이 전달합니다. 각자 새 모델을 만들면 채굴이 바꾸는 데이터와 화면이 읽는 데이터가 달라집니다. `+=`는 알림을 받겠다는 연결, `-=`는 연결 해제입니다. 시작 아이템을 넣기 전에 UI를 연결하는 순서도 확인합니다.

**동시 확인:** Give Starter Blocks가 켜져 있는지 확인하고 Play합니다. 첫 두 슬롯에 8개씩 표시됩니다. Play 종료 후 다시 시작하면 다시 8개입니다. 아직 저장 기능은 없으므로 정상입니다.

## 9. 채굴을 수집으로 바꾸기 — 약 10~15분

**파일:** `Interaction/BlockInteractor.cs`.

학생용 `TryMineTarget`을 아래 코드로 교체합니다.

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
    block.gameObject.SetActive(false);
    Destroy(block.gameObject);
    CurrentTarget = null;
    HideHighlight();
    return true;
}
```

강사는 기존 채굴과 달라진 `inventory.Add(block.Type)`을 가리킵니다. 아이템 추가가 성공한 다음 월드의 블록을 제거해야 수집 실패 시 블록을 잃지 않습니다. 조건식의 각 실패 이유를 왼쪽부터 읽습니다.

함께 `Add → Changed → HandleInventoryChanged → Render → RenderSlot` 호출 순서를 찾습니다. 채굴 코드 안에서 Text를 직접 찾아 바꾸지 않아도 화면이 갱신되는 이유가 이 연결입니다.

**동시 확인:** Dirt 한 개와 Stone 한 개를 차례로 채굴합니다. 각각 8→9가 됩니다. Bedrock 클릭과 하늘 클릭에서는 수량이 그대로입니다. Play 중 바뀐 값을 기준으로 비교하고, 다시 시작하면 시작 수량으로 돌아오는 점을 확인합니다.

## 10. 소비와 빈 슬롯 표시를 함께 확인하기 — 약 10~15분

다음 차시의 설치를 미리 구현하지 않고, 강사와 같은 임시 메뉴를 만들어 오늘 작성한 소비를 실제 실행합니다. `Game/MiniCraftGame.cs`의 클래스 안에 아래 메서드를 **잠시 추가**합니다.

```csharp
[ContextMenu("Course/Consume Selected Once")]
private void ConsumeSelectedForLesson()
{
    if (!Application.isPlaying || Inventory == null)
    {
        return;
    }

    Inventory.TryConsumeSelected(out _);
}
```

Play를 시작하고 숫자 1로 Dirt 슬롯을 선택합니다. Esc로 커서를 풀고 MiniCraftGame 컴포넌트의 컨텍스트 메뉴에서 `Course/Consume Selected Once`를 실행합니다. 한 번에 한 개 줄고 UI가 갱신됩니다. 시작 재료 8개를 모두 소비하면 아이콘과 숫자가 사라지고 빈 배경은 남습니다. 한 번 더 실행해도 음수가 되지 않습니다.

강사는 이벤트를 보내는 위치와 None으로 바꾸는 분기를 다시 가리키며 화면 결과와 연결합니다. 마지막으로 **Play를 종료하고 임시 메서드 전체를 삭제**한 뒤 저장합니다. 임시 메뉴가 최종 프로젝트에 남지 않게 합니다.

**동시 확인:** 다시 Play하고 시작 재료·숫자 선택·Dirt 수집을 같이 확인합니다. 소비 로직은 다음 Lesson04의 설치 코드가 호출합니다.

## 수업 종료 상태

수집한 블록이 같은 종류 슬롯에 누적되고 숫자 키로 선택할 수 있습니다. 데이터 변경이 이벤트를 통해 핫바에 반영됩니다. 소비 메서드도 완성되어 있습니다. 다음 수업에서는 별도 Lesson04 프로젝트로 블록 설치를 함께 만듭니다.


다음으로 [확장편](EXPANSION.md)을 강사와 함께 작성합니다. 기초편만으로 5시간 분량이라고 계산하지 않습니다.
