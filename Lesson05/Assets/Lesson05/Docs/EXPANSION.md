# Lesson 5 확장: 목표 집계·일시정지·클리어·재시작

기초편을 마친 뒤 진행합니다. 파일 경로는 현재 Lesson의 `Assets/Lesson0N/Scripts/` 기준입니다. 새 파일은 Project 창에서 Scripts 아래 Extensions 폴더를 만들고 그 안에 생성합니다. 아래 파일 전체 코드는 완성 기준입니다. 강사가 안내된 메서드 묶음 순서로 입력하며, 파일의 호출 대상까지 입력한 뒤 저장합니다. 코드 전체를 붙여 넣고 넘어가지 않습니다.

기존 파일은 지정한 메서드만 교체합니다. InventoryModel처럼 **파일 전체 교체**라고 명시한 경우만 전체를 교체합니다. 같은 메서드나 필드를 중복 선언하지 않습니다. 새 기능 파일 작성이 끝나기 전에 기존 코드에 그 타입을 사용하는 연결 코드를 먼저 넣지 않습니다.

새 UI는 기존 핫바와 별개인 수업용 OnGUI로 만듭니다. Canvas 에셋·폰트를 새로 준비하지 않고 상태와 입력의 연결에 집중합니다. 영어 UI 문구는 기본 폰트로 표시합니다. 별도 개인 과제는 없습니다.

## 1. 목표 상태를 게임 화면에서 분리하기

**새 파일 Extensions/MissionProgress.cs.** 입력 묶음은 ① 목표·현재 수량·IsComplete, ② 생성자 검증, ③ RecordMine, ④ RecordPlace, ⑤ Reset입니다.

목표는 채굴 성공 10회와 설치 성공 8회입니다. 현재 보유량이 아니라 성공 행동 횟수입니다. 설치 취소는 이전 성공 기록을 깎지 않고, 설치한 블록을 다시 채굴해도 채굴 성공으로 셉니다. 목표를 채우면 더 이상 증가하지 않습니다.

```csharp
using System;

namespace MiniCraft
{
    public sealed class MissionProgress
    {
        public int MineGoal { get; }
        public int PlaceGoal { get; }
        public int Mined { get; private set; }
        public int Placed { get; private set; }
        public bool IsComplete => Mined >= MineGoal && Placed >= PlaceGoal;

        public MissionProgress(int mineGoal, int placeGoal)
        {
            if (mineGoal <= 0 || placeGoal <= 0) throw new ArgumentOutOfRangeException();
            MineGoal = mineGoal;
            PlaceGoal = placeGoal;
        }

        public void RecordMine()
        {
            if (!IsComplete) Mined = Math.Min(MineGoal, Mined + 1);
        }

        public void RecordPlace()
        {
            if (!IsComplete) Placed = Math.Min(PlaceGoal, Placed + 1);
        }

        public void Reset()
        {
            Mined = 0;
            Placed = 0;
        }
    }
}
```

**강사와 동시 확인:** 채굴만 목표를 채웠을 때는 완료되지 않고 두 조건이 모두 충족되어야 완료되는 식을 확인합니다.

## 2. 성공 이벤트 발행하기

**기존 파일 Interaction/BlockInteractor.cs.** CurrentTarget 위에 아래 두 선언을 추가합니다. 입력 버튼 이벤트가 아니라 실제 성공 이벤트입니다. 선언을 추가한 뒤 다음 단계에서 호출 지점을 넣습니다.

```csharp
public event Action BlockMined;
public event Action BlockPlaced;
```

**강사와 동시 확인:** using System이 파일 상단에 있는지 확인합니다. 이벤트 선언만으로 아직 목표 수가 늘지는 않습니다.

## 3. 채굴 성공 후 한 번 알리기

**같은 파일 TryMineTarget 전체 교체.** 수집·제거·상태 정리 다음에 BlockMined를 발행합니다. Bedrock·수집 실패·조준 실패에서는 이벤트를 보내지 않습니다.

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

    PlayFeedback(true, hit.point, block.gameObject);
    if (lastPlaced == block.gameObject) lastPlaced = null;
    block.gameObject.SetActive(false);
    Destroy(block.gameObject);
    CurrentTarget = null;
    HideHighlight();
    BlockMined?.Invoke();
    return true;
}
```

**강사와 동시 확인:** 성공 반환 직전 이벤트가 한 곳에만 있는지 확인합니다.

## 4. 설치 성공 후 한 번 알리기

**같은 파일 TryPlaceSelected 전체 교체.** lastPlaced 기록을 유지하고 수량 소비까지 성공한 뒤 BlockPlaced를 발행합니다. 미리보기나 취소 메서드에서는 발행하지 않습니다.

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

    PlayFeedback(false, position, placed);
    lastPlaced = placed;
    BlockPlaced?.Invoke();
    return true;
}
```

**강사와 동시 확인:** 빈 슬롯이나 빨간 미리보기에서 클릭해도 이벤트가 호출되지 않는 분기를 확인합니다.

## 5. 목표 화면과 게임 상태 전환 만들기

**새 파일 Extensions/MissionController.cs.** 파일을 여덟 묶음으로 나눠 강사와 함께 입력합니다.

1. 목표 모델과 참조 필드: 데이터와 화면 제어를 구분합니다.
2. Start: 씬의 컴포넌트를 찾고 성공 이벤트 두 개를 구독합니다.
3. HandleMine·HandlePlace: 목표를 갱신하고 완료면 게임을 멈춥니다.
4. Update: P로 일시정지를 전환합니다. Esc는 기존 커서 해제 기능이므로 P를 사용합니다.
5. SetPaused의 시간 처리: 멈추기 전 배율을 저장하고 재개할 때 복원합니다.
6. SetPaused의 입력 처리: 플레이어·상호작용·핫바·인벤토리 입력을 같이 끄고 커서를 풉니다. timeScale=0만으로 입력이 사라지는 것은 아닙니다.
7. OnGUI: 목표 수량, 일시정지·완료 제목, 재개·재시작 버튼을 연결합니다. 완료 상태에서는 Resume를 표시하지 않습니다.
8. Restart·OnDestroy: 시간 배율과 커서를 복원해 씬을 다시 열고 이벤트 구독을 해제합니다.

완료된 씬을 그대로 살려 모델만 0으로 만드는 방식과 씬을 다시 여는 방식은 다릅니다. 이번에는 월드·인벤토리·도구·목표를 모두 초기화하도록 씬을 다시 엽니다.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    public sealed class MissionController : MonoBehaviour
    {
        private readonly MissionProgress mission = new MissionProgress(10, 8);
        private BlockInteractor interactor;
        private FirstPersonController player;
        private HotbarView hotbar;
        private InventoryPanel panel;
        private bool paused;
        private float previousTimeScale = 1f;

        private void Start()
        {
            interactor = FindFirstObjectByType<BlockInteractor>();
            player = FindFirstObjectByType<FirstPersonController>();
            hotbar = FindFirstObjectByType<HotbarView>();
            panel = GetComponent<InventoryPanel>();
            interactor.BlockMined += HandleMine;
            interactor.BlockPlaced += HandlePlace;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.P) && !mission.IsComplete)
                SetPaused(!paused);
        }

        private void HandleMine()
        {
            mission.RecordMine();
            if (mission.IsComplete) SetPaused(true);
        }

        private void HandlePlace()
        {
            mission.RecordPlace();
            if (mission.IsComplete) SetPaused(true);
        }

        private void SetPaused(bool value)
        {
            if (paused == value) return;
            paused = value;
            if (value)
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
            else Time.timeScale = previousTimeScale;

            interactor.enabled = !value;
            player.enabled = !value;
            hotbar.enabled = !value;
            if (panel != null) panel.enabled = !value;
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(15f, 15f, 330f, 70f), "BUILDING MISSION | P: pause");
            GUI.Label(new Rect(25f, 40f, 310f, 25f), "Mine " + mission.Mined + "/" + mission.MineGoal
                + " | Place " + mission.Placed + "/" + mission.PlaceGoal);
            if (!paused) return;

            GUILayout.BeginArea(new Rect(Screen.width / 2f - 130f, Screen.height / 2f - 80f, 260f, 160f), GUI.skin.box);
            GUILayout.Label(mission.IsComplete ? "MISSION COMPLETE!" : "PAUSED");
            if (!mission.IsComplete && GUILayout.Button("Resume")) SetPaused(false);
            if (GUILayout.Button("Restart")) Restart();
            GUILayout.EndArea();
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void OnDestroy()
        {
            if (interactor != null)
            {
                interactor.BlockMined -= HandleMine;
                interactor.BlockPlaced -= HandlePlace;
            }
            if (paused) Time.timeScale = previousTimeScale;
        }
    }
}
```

**강사와 동시 확인:** 타입과 이벤트를 모두 입력한 뒤 저장합니다. 연결은 다음 단계에서 합니다.

## 6. 게임 시작부터 목표·재시작까지 연결

**기존 파일 Game/MiniCraftGame.Awake 전체 교체.** 앞 차시의 세 확장 컴포넌트를 유지하고 MissionController를 추가합니다. Student Lesson05에는 이전 확장이 이미 포함되어 있으므로 앞 차시 파일을 복사하지 않습니다.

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
    if (GetComponent<MissionController>() == null)
        gameObject.AddComponent<MissionController>();
}
```

**강사와 동시 확인:** P 일시정지→이동·채굴·휠 입력이 멈춤→Resume→채굴10·설치8→완료 화면→Restart를 강사와 같이 수행합니다. 재시작 뒤 시작 재료·내구도·목표·월드가 모두 초기화되어야 합니다.
