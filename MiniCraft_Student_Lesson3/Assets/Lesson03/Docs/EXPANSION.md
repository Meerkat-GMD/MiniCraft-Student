# Lesson 3 확장: 스택 제한·분산 저장·휠 선택·정렬·인벤토리 창

기초편을 마친 뒤 진행합니다. 파일 경로는 현재 Lesson의 `Assets/Lesson0N/Scripts/` 기준입니다. 새 파일은 Project 창에서 Scripts 아래 Extensions 폴더를 만들고 그 안에 생성합니다. 아래 파일 전체 코드는 완성 기준입니다. 강사가 안내된 메서드 묶음 순서로 입력하며, 파일의 호출 대상까지 입력한 뒤 저장합니다. 코드 전체를 붙여 넣고 넘어가지 않습니다.

기존 파일은 지정한 메서드만 교체합니다. InventoryModel처럼 **파일 전체 교체**라고 명시한 경우만 전체를 교체합니다. 같은 메서드나 필드를 중복 선언하지 않습니다. 새 기능 파일 작성이 끝나기 전에 기존 코드에 그 타입을 사용하는 연결 코드를 먼저 넣지 않습니다.

새 UI는 기존 핫바와 별개인 수업용 OnGUI로 만듭니다. Canvas 에셋·폰트를 새로 준비하지 않고 상태와 입력의 연결에 집중합니다. 영어 UI 문구는 기본 폰트로 표시합니다. 별도 개인 과제는 없습니다.

## 1. 여러 스택을 다루는 인벤토리로 확장하기

**기존 파일 Inventory/InventoryModel.cs 전체 교체.** 한 번에 전체를 붙여 넣지 않고 아래 여덟 묶음으로 같이 작성합니다. 기존 TODO가 포함된 파일을 이 단계에서 완성 코드로 교체하는 것입니다.

1. StackLimit=16과 기존 배열·생성자·이벤트를 입력합니다.
2. CanAdd에서 같은 종류 스택의 빈자리와 빈 슬롯 용량을 더합니다. 먼저 전체 요청이 들어가는지 확인합니다.
3. Add 첫 번째 pass는 같은 종류 스택을 채웁니다. Math.Min으로 남은 공간과 요청량 중 작은 값만 옮깁니다.
4. 두 번째 pass는 빈 슬롯에 나머지를 넣습니다. 전체 변경 뒤 Changed를 한 번 보냅니다.
5. Count는 이제 첫 슬롯만 읽으면 안 됩니다. 같은 종류의 모든 Amount를 더합니다.
6. Select와 SelectRelative를 입력합니다. 음수 나머지를 보정하여 첫 슬롯의 이전이 마지막 슬롯이 되게 합니다.
7. SortSlots는 None을 마지막으로 보내고 종류·수량 순서로 정렬합니다. 선택은 첫 슬롯으로 초기화합니다.
8. TryConsumeSelected는 선택된 한 스택만 소비하고 0이면 빈 슬롯으로 바꿉니다.

공간 부족 때 일부만 넣고 false를 반환하면 월드 블록은 그대로인데 아이템은 늘어나는 오류가 생깁니다. CanAdd로 먼저 전체 용량을 검사하는 이유입니다. 예를 들어 Dirt 20개는 16+4로 나뉘고 Count는 20이어야 합니다.

```csharp
using System;
using System.Collections.Generic;

namespace MiniCraft
{
    public sealed class InventoryModel
    {
        private readonly InventorySlot[] slots;
        public const int StackLimit = 16;

        public InventoryModel(int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            slots = new InventorySlot[capacity];
        }

        public event Action Changed;
        public int SelectedIndex { get; private set; }
        public IReadOnlyList<InventorySlot> Slots => slots;

        public bool CanAdd(BlockType type, int amount = 1)
        {
            if ((type != BlockType.Dirt && type != BlockType.Stone) || amount <= 0)
                return false;

            long space = 0;
            foreach (var slot in slots)
            {
                if (slot.Type == BlockType.None) space += StackLimit;
                else if (slot.Type == type) space += StackLimit - slot.Amount;
            }
            return space >= amount;
        }

        public bool Add(BlockType type, int amount = 1)
        {
            if (!CanAdd(type, amount)) return false;
            var remaining = amount;
            for (var pass = 0; pass < 2 && remaining > 0; pass++)
            {
                for (var index = 0; index < slots.Length && remaining > 0; index++)
                {
                    var slot = slots[index];
                    var matches = pass == 0 ? slot.Type == type : slot.Type == BlockType.None;
                    if (!matches) continue;
                    var added = Math.Min(StackLimit - slot.Amount, remaining);
                    slots[index] = new InventorySlot(type, slot.Amount + added);
                    remaining -= added;
                }
            }
            Changed?.Invoke();
            return true;
        }

        public int Count(BlockType type)
        {
            var total = 0;
            foreach (var slot in slots)
                if (slot.Type == type) total += slot.Amount;
            return total;
        }

        public bool Select(int index)
        {
            if (index < 0 || index >= slots.Length) return false;
            if (SelectedIndex != index)
            {
                SelectedIndex = index;
                Changed?.Invoke();
            }
            return true;
        }

        public void SelectRelative(int direction)
        {
            var next = (SelectedIndex + direction % slots.Length + slots.Length) % slots.Length;
            Select(next);
        }

        public void SortSlots()
        {
            Array.Sort(slots, (left, right) =>
            {
                var leftType = left.Type == BlockType.None ? int.MaxValue : (int)left.Type;
                var rightType = right.Type == BlockType.None ? int.MaxValue : (int)right.Type;
                var byType = leftType.CompareTo(rightType);
                return byType != 0 ? byType : right.Amount.CompareTo(left.Amount);
            });
            SelectedIndex = 0;
            Changed?.Invoke();
        }

        public bool TryConsumeSelected(out BlockType type)
        {
            var slot = slots[SelectedIndex];
            type = slot.Type;
            if (slot.Type == BlockType.None || slot.Amount <= 0)
            {
                type = BlockType.None;
                return false;
            }
            slots[SelectedIndex] = slot.Amount == 1
                ? new InventorySlot(BlockType.None, 0)
                : new InventorySlot(slot.Type, slot.Amount - 1);
            Changed?.Invoke();
            return true;
        }
    }
}
```

**강사와 동시 확인:** 저장 후 기존 핫바와 숫자 선택이 계속 동작하는지 확인합니다. 아직 새 패널과 휠 코드는 다음 단계입니다.

## 2. 휠 입력과 인벤토리 창 만들기

**새 파일 Extensions/InventoryPanel.cs.** 입력 묶음은 ① 게임 참조와 Awake, ② 입력 가능 조건, ③ 휠 부호와 순환 선택, ④ Tab 열기·G 정렬, ⑤ OnGUI 슬롯 반복문, ⑥ 합계·추가 가능 안내입니다.

휠은 한 프레임 값의 부호만 사용하여 한 칸 이동합니다. 패널을 연다고 커서를 풀지는 않습니다. 마우스 버튼 UI 없이 Tab과 G로 조작하는 조회 창입니다. 기존 핫바도 같은 모델을 읽으므로 정렬 결과가 양쪽 화면에 같이 반영됩니다.

```csharp
using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MiniCraftGame))]
    public sealed class InventoryPanel : MonoBehaviour
    {
        private MiniCraftGame game;
        private bool visible;

        private void Awake()
        {
            game = GetComponent<MiniCraftGame>();
        }

        private void Update()
        {
            if (game.Inventory == null || Time.timeScale == 0f
                || Cursor.lockState != CursorLockMode.Locked) return;

            var wheel = Input.mouseScrollDelta.y;
            if (wheel != 0f) game.Inventory.SelectRelative(wheel > 0f ? -1 : 1);
            if (Input.GetKeyDown(KeyCode.Tab)) visible = !visible;
            if (Input.GetKeyDown(KeyCode.G)) game.Inventory.SortSlots();
        }

        private void OnGUI()
        {
            if (!visible || game.Inventory == null) return;
            var inventory = game.Inventory;
            GUILayout.BeginArea(new Rect(15f, 100f, 250f, 245f), GUI.skin.box);
            GUILayout.Label("INVENTORY | Tab: panel | G: sort");
            for (var index = 0; index < inventory.Slots.Count; index++)
            {
                var slot = inventory.Slots[index];
                var marker = index == inventory.SelectedIndex ? "> " : "  ";
                GUILayout.Label(marker + (index + 1) + ": " + slot.Type + " "
                    + slot.Amount + "/" + InventoryModel.StackLimit);
            }
            GUILayout.Label("Dirt total: " + inventory.Count(BlockType.Dirt));
            GUILayout.Label("Stone total: " + inventory.Count(BlockType.Stone));
            GUILayout.Label(inventory.CanAdd(BlockType.Dirt) ? "Dirt: space available" : "Dirt: full");
            GUILayout.EndArea();
        }
    }
}
```

**강사와 동시 확인:** 파일을 저장합니다. 아직 게임 오브젝트에 붙이지 않았으므로 다음 초기화 연결까지 마칩니다.

## 3. 이전 채굴 확장을 유지하며 새 패널 연결하기

**기존 파일 Game/MiniCraftGame.cs. Awake 전체 교체.** MiningController 연결은 유지하고 InventoryPanel만 추가합니다. 모델 생성 전에 패널을 만들지 않습니다.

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
}
```

**강사와 동시 확인:** Play를 다시 시작해 Tab으로 창을 열고, 휠로 1↔5 경계 순환을 확인합니다. Stone을 선택하고 G로 정렬하면 첫 슬롯으로 선택이 초기화됩니다.

## 4. 수집 실패와 블록 제거 순서 마무리

**기존 파일 Interaction/BlockInteractor.cs. TryMineTarget 전체 교체.** Add가 전체 수량을 넣을 수 있을 때만 성공하므로, 실패하면 블록과 도구 내구도가 그대로 남습니다. 채굴 직후의 비활성화도 유지합니다.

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

**강사와 동시 확인:** Dirt를 계속 채굴해 한 슬롯 16개 다음 슬롯으로 넘어가는 장면을 함께 봅니다. 패널 합계와 핫바 수량을 비교합니다.

## 5. 용량 경계 데이터를 함께 만들고 확인하기

**임시 확인 코드:** Game/MiniCraftGame.cs 클래스 안에 잠시 추가합니다. Play 중 컴포넌트 컨텍스트 메뉴에서 Course/Fill Inventory를 실행합니다. 1000개가 한 번에 추가되는 것은 먼저 실패해야 하고, 이어 남은 공간만 한 개씩 채웁니다.

강사가 Console 결과, 패널의 full 표시, 채굴 시 블록이 남는 결과를 차례로 보여줍니다. 확인 뒤 이 임시 메서드 전체를 삭제합니다. 개인 과제가 아니라 오류 조건까지 같은 코드로 재현하는 단계입니다.

```csharp
[ContextMenu("Course/Fill Inventory")]
private void FillInventoryForLesson()
{
    if (!Application.isPlaying || Inventory == null) return;
    var before = Inventory.Count(BlockType.Dirt);
    Debug.Log("Add 1000: " + Inventory.Add(BlockType.Dirt, 1000));
    Debug.Log("Unchanged: " + (before == Inventory.Count(BlockType.Dirt)));
    while (Inventory.Add(BlockType.Dirt)) { }
}
```

**강사와 동시 확인:** 공간 부족 실패에서 기존 수량이 바뀌지 않습니다. Play 종료·재시작으로 정상 시작 재료를 복원하고 임시 코드를 제거합니다.
