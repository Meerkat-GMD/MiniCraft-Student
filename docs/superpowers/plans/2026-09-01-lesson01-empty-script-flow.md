# Lesson01 Empty Script Flow Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 학생용 Lesson01을 컴파일 가능한 `FirstPersonController` 최소 뼈대에서 시작해 210분 동안 이동·시점·점프를 직접 완성하는 독립 수업 프로젝트로 바꾼다.

**Architecture:** 기존 Unity 씬과 직렬화 참조, 비주얼 에셋, 보조 시스템은 유지하고 학생이 작성할 `FirstPersonController.cs`만 최소 뼈대로 축소한다. `FLOW.md`가 단계별 누적 코드와 실행 체크포인트를 제공하며, 프로젝트 자체 검증기는 시작 상태에 Lesson01 코드 TODO가 없다는 계약과 씬 실행 가능성을 검증한다.

**Tech Stack:** Unity `6000.3.23f1`, C#, CharacterController, Legacy Input Manager, Markdown, Unity Test Framework

## Global Constraints

- 변경 범위는 `D:/UnityProjects/MiniCraft/MiniCraft_Course/Student` 저장소의 학생용 Lesson01과 학생 안내 문서뿐이다.
- 교사용 Lesson01 및 학생용 Lesson02~Lesson05는 수정하지 않는다.
- 씬, 프리팹, 재질, 아이콘 및 `.meta` GUID를 보존한다.
- 학생 작성 전에도 컴파일 오류, Missing Script, 처리되지 않은 예외 없이 Play Mode가 실행되어야 한다.
- 수업 종료 결과는 교사용 Lesson01의 WASD 이동, 마우스 시점, 중력, 점프, 커서 동작 계약과 일치해야 한다.
- 작업 전부터 수정된 `Lesson01/ProjectSettings/PackageManagerSettings.asset`은 스테이징하거나 커밋하지 않는다.
- Unity 실행 파일은 `D:/Unity/Hub/6000.3.23f1/Editor/Unity.exe`를 사용한다.

---

### Task 1: Lesson01 시작 스크립트 계약을 최소 뼈대로 변경

**Files:**
- Modify: `Lesson01/Assets/Lesson01/CourseProfile.json`
- Modify: `Lesson01/Assets/Lesson01/Scripts/Player/FirstPersonController.cs`
- Verify: `Lesson01/Assets/Lesson01/Editor/CourseProjectTools.cs`
- Test: `Lesson01/Assets/Lesson01/Tests/CoursePlayMode/CourseSmokeTests.cs`

**Interfaces:**
- Consumes: 씬이 직렬화한 `MiniCraft.FirstPersonController` 타입과 `CharacterController`, `cameraPivot` 참조
- Produces: 컴파일 가능한 `FirstPersonController` 타입, `SetLookEnabled(bool enabled)` 공개 메서드, 학생 코드 작성 전 Play Mode 안전성

- [ ] **Step 1: Lesson01 학생 시작 상태의 검증 기대값을 먼저 변경**

`CourseProfile.json`의 `expectedTodoCount`를 `3`에서 `0`으로 바꾼다. Lesson01은 메서드별 정답 빈칸이 아니라 하나의 스크립트를 단계적으로 작성하는 수업이므로 코드 내 기존 TODO/Hint 블록을 요구하지 않는다.

```json
{
  "day": 1,
  "role": "Student",
  "title": "블록 월드 탐험",
  "featureLevel": "movement",
  "expectedTodoCount": 0,
  "controls": "WASD 이동 | 마우스 시점 | Space 점프 | Esc 커서 해제"
}
```

- [ ] **Step 2: Unity 검증을 실행해 예상한 이유로 실패하는지 확인**

Run:

```powershell
& 'D:\Unity\Hub\6000.3.23f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath 'D:\UnityProjects\MiniCraft\MiniCraft_Course\Student\Lesson01' -executeMethod MiniCraft.Course.Editor.CourseProjectTools.ConfigureAndValidate -logFile 'D:\UnityProjects\MiniCraft\CourseTestResults\lesson01-empty-red.log'
```

Expected: non-zero exit 또는 로그에 `Expected 0 TODO markers, found 3`가 나타난다. 실패 원인은 새 계약과 기존 컨트롤러의 세 TODO 블록 불일치여야 한다.

- [ ] **Step 3: `FirstPersonController.cs`를 컴파일 가능한 최소 뼈대로 교체**

전체 파일을 다음 구조로 만든다. 씬의 MonoBehaviour GUID는 `.meta` 파일을 유지하여 보존한다.

```csharp
using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float lookSensitivity = 2f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;

        private float pitch;
        private float verticalVelocity;
        private bool lookEnabled = true;

        private void Awake()
        {
        }

        private void Start()
        {
        }

        private void Update()
        {
        }

        public void SetLookEnabled(bool enabled)
        {
        }
    }
}
```

- [ ] **Step 4: Unity 프로젝트 검증을 다시 실행해 GREEN 확인**

Run: Step 2와 같은 명령에서 로그 파일만 `lesson01-empty-green.log`로 변경한다.

Expected: exit code `0`, `COURSE_PROJECT_VALIDATION_PASSED role=Student day=1`, Missing Script 없음, TODO 개수 `0`.

- [ ] **Step 5: PlayMode smoke test 실행**

Run:

```powershell
& 'D:\Unity\Hub\6000.3.23f1\Editor\Unity.exe' -batchmode -nographics -projectPath 'D:\UnityProjects\MiniCraft\MiniCraft_Course\Student\Lesson01' -runTests -testPlatform PlayMode -testResults 'D:\UnityProjects\MiniCraft\CourseTestResults\lesson01-empty-playmode.xml' -logFile 'D:\UnityProjects\MiniCraft\CourseTestResults\lesson01-empty-playmode.log'
```

Expected: `MiniCraftScene_LoadsAndRunsForTwoFrames` PASS. 플레이어, 카메라, 게임 루트, 블록이 존재하고 예상하지 않은 로그가 없다.

- [ ] **Step 6: 변경 파일만 커밋**

```powershell
git add -- Lesson01/Assets/Lesson01/CourseProfile.json Lesson01/Assets/Lesson01/Scripts/Player/FirstPersonController.cs
git commit -m "feat: start Lesson01 from controller skeleton"
```

---

### Task 2: 210분 학생용 단계별 Flow 문서 작성

**Files:**
- Create: `Lesson01/Assets/Lesson01/Docs/FLOW.md`
- Create: `Lesson01/Assets/Lesson01/Docs/FLOW.md.meta`

**Interfaces:**
- Consumes: Task 1의 최소 뼈대 필드명과 교사용 `FirstPersonController` 동작 계약
- Produces: 학생이 위에서 아래로 누적 작성할 210분 수업 절차, 각 단계의 정확한 코드·확인법·3단계 힌트·복구 지점

- [ ] **Step 1: Unity용 Markdown meta 파일 생성**

`FLOW.md.meta`는 다음처럼 새 고유 GUID를 갖는 TextScriptImporter 메타 파일로 만든다.

```yaml
fileFormatVersion: 2
guid: 7f5ae322a8c14f8bbde45f613c31a801
TextScriptImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
```

- [ ] **Step 2: 20분 도입과 25분 C# 구조 구간 작성**

문서 첫 부분에 다음을 포함한다.

- Unity Hub에서 `Lesson01` 폴더를 프로젝트로 여는 방법
- `Assets/Lesson01/Scenes/MiniCraft.unity`를 열고 Play Mode로 블록 월드가 보이는지 확인
- 시작 상태에서 움직이지 않는 것이 정상이라는 설명
- Console의 첫 빨간 오류부터 읽는 법
- `Awake`, `Start`, `Update`의 실행 시점 설명
- `Awake`에 아래 코드를 입력하는 단계

```csharp
if (characterController == null)
{
    characterController = GetComponent<CharacterController>();
}
```

이 단계의 Hint 1~3은 “같은 GameObject의 컴포넌트”, “null일 때만”, “`GetComponent<CharacterController>()`” 순서로 공개한다.

- [ ] **Step 3: 35분 WASD 이동 구간 작성**

학생이 클래스 안에 `CalculatePlanarVelocity`를 새로 추가하도록 다음 코드를 단계적으로 제시한다.

```csharp
private Vector3 CalculatePlanarVelocity()
{
    var input = new Vector3(
        Input.GetAxisRaw("Horizontal"),
        0f,
        Input.GetAxisRaw("Vertical"));
    input = Vector3.ClampMagnitude(input, 1f);
    return transform.TransformDirection(input) * moveSpeed;
}
```

그 후 `Update`에 다음을 추가한다.

```csharp
var velocity = CalculatePlanarVelocity();
characterController.Move(velocity * Time.deltaTime);
```

체크포인트는 WASD 이동, 대각선 속도 제한, `Time.deltaTime` 누락 여부다. Hint 1~3은 축 입력, `ClampMagnitude`, `TransformDirection` 순서다.

- [ ] **Step 4: 35분 마우스 시점 구간 작성**

다음 메서드를 추가하게 한다.

```csharp
private void HandleLook()
{
    var yaw = Input.GetAxis("Mouse X") * lookSensitivity;
    var pitchDelta = Input.GetAxis("Mouse Y") * lookSensitivity;

    pitch = Mathf.Clamp(pitch - pitchDelta, -85f, 85f);
    cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    transform.Rotate(Vector3.up * yaw);
}
```

`Update`의 이동 계산 앞에 `HandleLook();`을 넣고, yaw/pitch 차이, pitch 부호, `cameraPivot` Inspector 참조를 설명한다. Hint 1~3은 Mouse 축, `Mathf.Clamp`, 두 Transform의 역할 순서다.

- [ ] **Step 5: 40분 중력과 점프 구간 작성**

다음 메서드를 추가하게 한다.

```csharp
private float CalculateVerticalVelocity()
{
    if (characterController.isGrounded && verticalVelocity < 0f)
    {
        verticalVelocity = -2f;
    }

    if (characterController.isGrounded && Input.GetButtonDown("Jump"))
    {
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    verticalVelocity += gravity * Time.deltaTime;
    return verticalVelocity;
}
```

`Update`의 이동 코드를 다음으로 확장한다.

```csharp
var velocity = CalculatePlanarVelocity();
velocity.y = CalculateVerticalVelocity();
characterController.Move(velocity * Time.deltaTime);
```

체크포인트는 바닥 고정, 낙하, Space 점프다. Hint 1~3은 접지 보정, 점프 공식, 프레임별 중력 누적 순서다.

- [ ] **Step 6: 20분 커서 처리 구간 작성**

`LockCursor`, `UnlockCursor`, `UpdateCursorState`를 추가하고 `Start`, `Update`, `SetLookEnabled`를 완성하게 한다.

```csharp
private static void LockCursor()
{
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
}

private static void UnlockCursor()
{
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

private static void UpdateCursorState()
{
    if (Input.GetKeyDown(KeyCode.Escape))
    {
        UnlockCursor();
    }
    else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
    {
        LockCursor();
    }
}
```

```csharp
private void Start()
{
    LockCursor();
}

public void SetLookEnabled(bool enabled)
{
    lookEnabled = enabled;
    if (!enabled)
    {
        UnlockCursor();
    }
}
```

최종 `Update`는 `UpdateCursorState`를 먼저 호출하고, 커서가 잠긴 동안만 `HandleLook`을 호출한 뒤 이동을 처리한다.

- [ ] **Step 7: 25분 통합 점검과 10분 도전 과제 작성**

통합 체크리스트는 다음 여덟 항목을 포함한다.

1. Console 빨간 오류 0개
2. WASD 네 방향 이동
3. W+D 대각선 속도 과속 없음
4. 마우스 좌우는 몸, 상하는 카메라 회전
5. 상하 시점 `-85`~`85`도 제한
6. 바닥에서 Space 점프
7. Esc 커서 해제
8. Game 뷰 클릭 시 커서 재잠금

도전 과제는 Inspector에서 `moveSpeed`와 `lookSensitivity`만 조절해 체감 차이를 기록하게 한다. 복구 절에는 중괄호, 메서드 위치, 세미콜론, Inspector 참조, 첫 Console 오류 순으로 확인하게 하고, 단계별 체크포인트 코드는 바로 이전 단계까지만 제공한다.

- [ ] **Step 8: 문서 자체 검토 후 커밋**

확인 기준:

- 시간 합계가 정확히 `210`분이다.
- 코드의 필드명과 메서드명이 Task 1 뼈대 및 교사용 완성본과 일치한다.
- 각 주요 구현 구간에 Hint 1, Hint 2, Hint 3이 있다.
- 학생이 한 단계씩 누적했을 때 모든 체크포인트가 컴파일된다.
- 완성본 전체를 한 번에 제공하는 단일 복사 블록이 없다.

```powershell
git add -- Lesson01/Assets/Lesson01/Docs/FLOW.md Lesson01/Assets/Lesson01/Docs/FLOW.md.meta
git commit -m "docs: add 210-minute Lesson01 coding flow"
```

---

### Task 3: Lesson01 진입 문서와 저장소 안내 갱신

**Files:**
- Modify: `Lesson01/Assets/Lesson01/Docs/START_HERE.md`
- Modify: `Lesson01/Assets/Lesson01/Docs/DAY_GUIDE.md`
- Modify: `README.md`

**Interfaces:**
- Consumes: Task 2의 `Assets/Lesson01/Docs/FLOW.md`
- Produces: 학생이 프로젝트를 연 직후 Flow 문서를 찾는 단일 진입 경로와 정확한 Unity 버전·수업 시간 안내

- [ ] **Step 1: `START_HERE.md`를 Lesson01 시작 절차로 변경**

다음을 명시한다.

- Unity 버전 `6000.3.23f1`
- Scene 경로 `Assets/Lesson01/Scenes/MiniCraft.unity`
- 주 교재 경로 `Assets/Lesson01/Docs/FLOW.md`
- 시작 상태는 블록 월드가 실행되지만 캐릭터 조작은 아직 동작하지 않음
- 210분 후 목표는 이동, 시점, 중력, 점프, 커서 제어 완성
- 다른 Lesson이나 교사용 코드를 복사하지 않음

- [ ] **Step 2: `DAY_GUIDE.md`를 간단한 수업 지도와 완료 조건으로 변경**

기존 세 TODO 메서드 검색 안내를 제거한다. 대신 “`FirstPersonController.cs`를 열고 `FLOW.md`의 체크포인트를 순서대로 진행”하도록 안내하고, 210분 시간표와 최종 여덟 항목 체크리스트를 요약한다.

- [ ] **Step 3: 루트 `README.md`의 Lesson01 설명 갱신**

Lesson01 항목에 “컨트롤러 최소 뼈대에서 시작”과 `FLOW.md`를 명시한다. Lesson02~Lesson05의 이전 기능 완성 상태와 TODO 안내는 그대로 유지하며, “각 Lesson 모두 TODO를 검색”이라는 일반 문장을 Lesson01 예외가 드러나도록 수정한다.

- [ ] **Step 4: 문서 링크와 버전 문자열 확인**

Run:

```powershell
rg -n "6000\.5\.3f1|150분|TODO Lesson 1|CalculatePlanarVelocity|FLOW\.md" README.md Lesson01/Assets/Lesson01/Docs
```

Expected: `6000.5.3f1`, `150분`, 기존 Lesson01 TODO 검색 안내가 없다. `FLOW.md` 링크는 `START_HERE.md`, `DAY_GUIDE.md`, `README.md`에서 찾을 수 있다.

- [ ] **Step 5: 변경 파일만 커밋**

```powershell
git add -- README.md Lesson01/Assets/Lesson01/Docs/START_HERE.md Lesson01/Assets/Lesson01/Docs/DAY_GUIDE.md
git commit -m "docs: route Lesson01 students through coding flow"
```

---

### Task 4: Starter와 완성 경로 최종 검증 및 공개 저장소 반영

**Files:**
- Verify: `Lesson01/Assets/Lesson01/Scripts/Player/FirstPersonController.cs`
- Verify: `Lesson01/Assets/Lesson01/Docs/FLOW.md`
- Verify: `Lesson01/Assets/Lesson01/Scenes/MiniCraft.unity`
- Verify: `Lesson02` through `Lesson05`
- Verify: Git index and remote `origin/main`

**Interfaces:**
- Consumes: Task 1~3의 학생용 배포 변경
- Produces: Unity 검증 로그, PlayMode XML, 범위 보존 확인, 공개 GitHub 저장소의 최신 `main`

- [ ] **Step 1: 학생용 Lesson01 Starter 최종 검증**

Task 1의 프로젝트 검증과 PlayMode 명령을 다시 실행한다.

Expected: 두 Unity 프로세스 exit code `0`; validator passed; PlayMode failure `0`; 컴파일 오류, Missing Script, 처리되지 않은 예외 없음.

- [ ] **Step 2: Flow 완성 경로를 임시 사본에서 검증**

`D:/UnityProjects/MiniCraft/CourseTestResults/Lesson01CompletedCheck` 임시 폴더에 Lesson01의 `Assets`, `Packages`, `ProjectSettings`만 복사한다. Flow의 최종 누적 결과와 동일한 교사용 `FirstPersonController.cs`를 임시 사본의 같은 경로에 넣고 프로젝트 검증 및 PlayMode smoke test를 실행한다.

Expected: 컴파일 성공, validator passed, PlayMode failure `0`. 검증 후 임시 폴더만 제거하며 학생용 Starter 파일은 되돌리지 않는다.

- [ ] **Step 3: 범위와 Git 상태 확인**

```powershell
git diff HEAD~3 --name-only
git status --short --branch
git diff --check
```

Expected: 변경은 Lesson01 controller/profile/docs, 루트 README, 설계/계획 문서뿐이다. `Lesson02`~`Lesson05`와 교사용 저장소에는 diff가 없다. 기존 `Lesson01/ProjectSettings/PackageManagerSettings.asset`만 스테이지되지 않은 사용자 변경으로 남는다.

- [ ] **Step 4: 사용자 변경을 제외하고 최종 결과 커밋**

검증 과정에서 추적 파일이 추가로 변경되었다면 정확한 대상만 지정해 스테이징한다. `PackageManagerSettings.asset`은 포함하지 않는다.

```powershell
git status --short
git diff --cached --check
```

Expected: 의도하지 않은 스테이징 파일 없음.

- [ ] **Step 5: 학생용 공개 저장소로 push**

```powershell
git push origin main
git status --short --branch
```

Expected: `main...origin/main`이 ahead/behind 없이 동기화되고, 로컬에는 기존 `PackageManagerSettings.asset` 사용자 변경만 남는다.
