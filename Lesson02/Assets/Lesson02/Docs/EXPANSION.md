# Lesson 2 확장: 시간 기반 채굴·도구·내구도·진행도

기초편을 마친 뒤 진행합니다. 파일 경로는 현재 Lesson의 `Assets/Lesson0N/Scripts/` 기준입니다. 새 파일은 Project 창에서 Scripts 아래 Extensions 폴더를 만들고 그 안에 생성합니다. 아래 파일 전체 코드는 완성 기준입니다. 강사가 안내된 메서드 묶음 순서로 입력하며, 파일의 호출 대상까지 입력한 뒤 저장합니다. 코드 전체를 붙여 넣고 넘어가지 않습니다.

기존 파일은 지정한 메서드만 교체합니다. InventoryModel처럼 **파일 전체 교체**라고 명시한 경우만 전체를 교체합니다. 같은 메서드나 필드를 중복 선언하지 않습니다. 새 기능 파일 작성이 끝나기 전에 기존 코드에 그 타입을 사용하는 연결 코드를 먼저 넣지 않습니다.

새 UI는 기존 핫바와 별개인 수업용 OnGUI로 만듭니다. Canvas 에셋·폰트를 새로 준비하지 않고 상태와 입력의 연결에 집중합니다. 영어 UI 문구는 기본 폰트로 표시합니다. 별도 개인 과제는 없습니다.

## 1. 채굴 진행 상태 모델 만들기

**새 파일: Extensions/MiningProgress.cs.** 입력 묶음은 ① 대상 ID·누적 시간·Fraction, ② Cancel, ③ 대상 변경 검사, ④ 시간 누적·완료 반환입니다.

한 블록을 70% 채굴하다 다른 블록을 보면 새 블록이 70%에서 시작해서는 안 됩니다. 대상 ID가 달라지면 누적값을 지웁니다. Fraction은 화면용 0~1이고, 완료 여부는 bool입니다. 이 클래스는 Unity 컴포넌트가 아니므로 Add Component로 붙이지 않습니다.

```csharp
using System;

namespace MiniCraft
{
    public sealed class MiningProgress
    {
        private int targetId;
        private float elapsed;
        public float Fraction { get; private set; }

        public bool Advance(int nextTargetId, float duration, float deltaTime)
        {
            if (duration <= 0f || deltaTime < 0f)
                throw new ArgumentOutOfRangeException();

            if (targetId != nextTargetId)
            {
                Cancel();
                targetId = nextTargetId;
            }

            elapsed += deltaTime;
            Fraction = Math.Min(1f, elapsed / duration);
            return elapsed >= duration;
        }

        public void Cancel()
        {
            targetId = 0;
            elapsed = 0f;
            Fraction = 0f;
        }
    }
}
```

**강사와 동시 확인:** 이전 대상에서 0.7초 진행한 뒤 새 대상으로 바꾸면 새 대상의 시간부터 계산되는 분기를 코드에서 함께 따라갑니다.

## 2. 맨손·곡괭이와 내구도 만들기

**새 파일: Extensions/MiningTool.cs.** 입력 묶음은 ① 도구 상태·내구도·CanUse, ② 재질별 DurationFor, ③ Toggle, ④ 성공 시 ConsumeUse와 Repair입니다.

곡괭이는 Dirt 0.5초·Stone 1.5초, 맨손은 각각 두 배입니다. 내구도는 채굴 성공 때만 줄고 0이 되면 곡괭이를 못 씁니다. 맨손으로 바꾸면 계속 채굴할 수 있습니다. R 수리는 이번 도구 상태 수업을 위한 무료 수리입니다. 재료를 소비하는 제작 시스템으로 소개하지 않습니다.

```csharp
namespace MiniCraft
{
    public sealed class MiningTool
    {
        public bool UsingPickaxe { get; private set; } = true;
        public int Durability { get; private set; } = 10;
        public bool CanUse => !UsingPickaxe || Durability > 0;

        public float DurationFor(BlockType type)
        {
            var baseDuration = type == BlockType.Stone ? 1.5f : 0.5f;
            return UsingPickaxe ? baseDuration : baseDuration * 2f;
        }

        public void Toggle()
        {
            UsingPickaxe = !UsingPickaxe;
        }

        public void ConsumeUse()
        {
            if (UsingPickaxe && Durability > 0) Durability--;
        }

        public void Repair()
        {
            Durability = 10;
        }
    }
}
```

**강사와 동시 확인:** 내구도 1에서 성공하면 0이 되는 조건과, 실패한 채굴에서 ConsumeUse를 호출하지 않아야 하는 이유를 함께 확인합니다.

## 3. 누르기 입력·취소·완료 연결하기

**새 파일: Extensions/MiningController.cs.** 긴 파일이므로 여섯 묶음으로 입력합니다.

1. 필드 세 개와 Awake: 같은 오브젝트의 BlockInteractor를 가져옵니다.
2. T/R 입력: 도구 변경이나 수리를 하면 진행도도 취소합니다.
3. Update 앞부분: 버튼 해제·커서 해제·일시정지·고장 상태에서 Cancel합니다.
4. 대상 검색과 Advance: 부술 수 있는 대상에만 시간을 누적합니다.
5. 성공 처리와 OnDisable: 실제 채굴 성공일 때만 내구도를 소비합니다.
6. OnGUI: 도구 상태와 진행 막대를 그립니다. GUI.color는 변경 뒤 복구합니다.

GetMouseButtonDown 대신 GetMouseButton을 사용해야 누르는 동안 누적됩니다. Fraction으로 막대 폭만 바꾸고 막대가 찼다고 직접 블록을 지우지 않습니다. 제거·수집 규칙은 기존 TryMineTarget이 담당합니다.

```csharp
using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BlockInteractor))]
    public sealed class MiningController : MonoBehaviour
    {
        private readonly MiningProgress progress = new MiningProgress();
        private readonly MiningTool tool = new MiningTool();
        private BlockInteractor interactor;
        private string targetName = string.Empty;

        private void Awake()
        {
            interactor = GetComponent<BlockInteractor>();
        }

        private void Update()
        {
            if (interactor.enabled && Time.timeScale > 0f && Cursor.lockState == CursorLockMode.Locked)
            {
                if (Input.GetKeyDown(KeyCode.T)) { tool.Toggle(); Cancel(); }
                if (Input.GetKeyDown(KeyCode.R)) { tool.Repair(); Cancel(); }
            }
            if (!interactor.enabled || Time.timeScale == 0f
                || Cursor.lockState != CursorLockMode.Locked
                || Input.GetKeyDown(KeyCode.Escape) || !Input.GetMouseButton(0) || !tool.CanUse)
            {
                Cancel();
                return;
            }

            if (!interactor.TryGetTarget(out _, out var block) || !block.IsBreakable)
            {
                Cancel();
                return;
            }

            targetName = block.Type.ToString();
            var duration = tool.DurationFor(block.Type);
            if (progress.Advance(block.GetInstanceID(), duration, Time.deltaTime))
            {
                if (interactor.TryMineTarget()) tool.ConsumeUse();
                Cancel();
            }
        }

        private void Cancel()
        {
            progress.Cancel();
            targetName = string.Empty;
        }

        private void OnDisable()
        {
            Cancel();
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(Screen.width * 0.5f - 180f, Screen.height - 100f, 450f, 25f),
                (tool.UsingPickaxe ? "Pickaxe " + tool.Durability + "/10" : "Hands")
                + " | T: switch | R: repair" + (tool.CanUse ? "" : " | BROKEN"));
            if (progress.Fraction <= 0f) return;
            var x = Screen.width * 0.5f - 100f;
            var y = Screen.height * 0.5f + 35f;
            GUI.Box(new Rect(x, y, 200f, 24f), string.Empty);
            var previous = GUI.color;
            GUI.color = Color.green;
            GUI.DrawTexture(new Rect(x + 2f, y + 2f, 196f * progress.Fraction, 20f), Texture2D.whiteTexture);
            GUI.color = previous;
            GUI.Label(new Rect(x, y + 25f, 230f, 25f), "Mining " + targetName);
        }
    }
}
```

**강사와 동시 확인:** 파일 전체를 저장합니다. 아직 컴포넌트를 연결하지 않아 기존 즉시 채굴이 동작하는 단계입니다. 연결은 다음 두 단계에서 함께 합니다.

## 4. 즉시 채굴과 중복 실행 막기

**기존 파일: Interaction/BlockInteractor.cs. Update 전체 교체.** MiningController가 붙어 있으면 기존 즉시 클릭 경로를 실행하지 않습니다. 두 코드가 동시에 채굴하면 시간 기반 채굴 규칙이 무효가 되므로 이 조건이 필요합니다.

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

**강사와 동시 확인:** MiningController 타입 파일을 먼저 만들었는지 확인합니다. 아직 붙이지 않았으므로 GetComponent는 null이고 기존 클릭 경로가 남아 있습니다.

## 5. 게임 시작 시 컨트롤러 연결하기

**기존 파일: Game/MiniCraftGame.cs. Awake 전체 교체.** 이전 초기화 뒤에 MiningController를 붙입니다. 이미 붙은 경우에는 추가하지 않습니다. Inspector에 수동으로 중복 추가할 필요가 없습니다.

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

**강사와 동시 확인:** 재생을 다시 시작하고 좌클릭을 길게 누릅니다. Dirt와 Stone의 시간 차이, T 전환, 내구도 표시, R 수리를 강사와 같은 순서로 확인합니다.

## 6. 제거 시점과 상태 초기화 완성하기

**기존 파일: Interaction/BlockInteractor.cs. TryMineTarget 전체 교체.** Destroy는 프레임 끝에 처리됩니다. 제거를 결정한 블록은 먼저 비활성화하여 같은 프레임의 다른 검색에 다시 잡히지 않게 합니다.

동시 확인 순서는 Stone을 반쯤 채굴하다 버튼 해제→다시 누르기→다른 블록 조준→하늘 조준→T 전환→곡괭이 10회 성공→고장 상태→R 수리입니다. 전원이 강사와 같은 조작을 하며 각 취소 분기를 연결합니다.

```csharp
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
```

**강사와 동시 확인:** 도구 전환·버튼 해제·대상 변경 뒤 막대가 이전 진행도를 이어받지 않고, 실패하면 내구도가 줄지 않는지 확인합니다.
