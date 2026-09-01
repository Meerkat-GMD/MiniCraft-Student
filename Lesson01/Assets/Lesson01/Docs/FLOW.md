# Lesson 1 Flow: 빈 컨트롤러에서 3D 플레이어 완성하기

오늘은 이미 만들어진 블록 월드에 **플레이어 조작 코드를 직접 입력**합니다. 시작할 때 캐릭터가 움직이지 않는 것이 정상입니다. 수업이 끝날 때는 WASD 이동, 마우스 시점 회전, 중력, 점프, 커서 제어가 모두 동작하고, 남은 시간에는 이 기능을 직접 변형합니다.

## 오늘의 완성 조건

- Unity `6000.3.23f1`에서 컴파일 오류가 없다.
- WASD로 플레이어 기준 앞·뒤·좌·우 이동을 한다.
- 대각선 이동이 직선 이동보다 빨라지지 않는다.
- 마우스로 좌우와 상하 시점을 조작한다.
- 위아래 시점이 뒤집히지 않는다.
- 플레이어가 바닥에 붙어 있고 Space로 점프한다.
- Esc로 커서를 풀고 Game 뷰를 클릭해 다시 잠근다.

## 4시간 수업 지도

| 구간 | 시간 | 완성할 내용 |
|---|---:|---|
| 0. 프로젝트 확인 | 20분 | 씬, Console, 시작 상태 확인 |
| 1. C# 스크립트 구조 | 25분 | 컴포넌트 참조와 Unity 실행 순서 |
| 2. WASD 이동 | 35분 | 입력, 방향, 프레임 독립 이동 |
| 3. 마우스 시점 | 35분 | yaw, pitch, 각도 제한 |
| 4. 중력과 점프 | 40분 | 접지, 중력 누적, 점프 공식 |
| 5. 커서와 코드 정리 | 20분 | 잠금, 해제, 최종 Update |
| 6. 통합 테스트 | 25분 | 전체 기능과 오류 해결 |
| 7. 기능 변형 챌린지 | 남은 시간 전체 | 필수 1~4와 선택 5~7 중 수준에 맞게 진행 |

기본 Flow를 마친 시점부터 남은 수업 시간은 기능 변형 챌린지에 사용합니다. 모든 챌린지를 끝내는 것이 목표가 아니며, 필수 경로를 정확히 설명하고 검증하는 것이 우선입니다.

---

## 0. 프로젝트 확인 — 20분

### 0-1. 프로젝트 열기

1. Unity Hub에서 **Add project from disk**를 선택합니다.
2. 저장소 안의 `Lesson01` 폴더를 선택합니다.
3. Unity 버전이 `6000.3.23f1`인지 확인하고 프로젝트를 엽니다.
4. Project 창에서 `Assets/Lesson01/Scenes/MiniCraft.unity`를 엽니다.
5. 상단의 Play 버튼을 누릅니다.

### 0-2. 시작 상태 관찰

정상이라면 다음과 같습니다.

- 블록 월드, 카메라, UI가 보인다.
- Console에 빨간 컴파일 오류가 없다.
- WASD, 마우스, Space를 눌러도 플레이어는 아직 움직이지 않는다.

Play Mode를 종료한 뒤 `Assets/Lesson01/Scripts/Player/FirstPersonController.cs`를 엽니다. 오늘 수정할 스크립트는 이 파일 하나입니다.

### 오류가 있다면

Console에서 가장 위에 있는 **첫 번째 빨간 오류**만 먼저 확인합니다. 아래 오류는 첫 오류 때문에 연달아 생긴 것일 수 있습니다.

---

## 1. C# 스크립트 구조 — 25분

### 1-1. 이미 준비된 부분 읽기

클래스 위의 두 Attribute를 확인합니다.

- `[DisallowMultipleComponent]`: 같은 오브젝트에 컨트롤러를 여러 개 붙이지 못하게 합니다.
- `[RequireComponent(typeof(CharacterController))]`: 이 스크립트가 `CharacterController`를 필요로 한다고 Unity에 알립니다.

Inspector에서 조절할 값도 이미 선언되어 있습니다.

- `characterController`: 실제 이동을 처리할 컴포넌트
- `cameraPivot`: 카메라가 위아래로 회전할 기준점
- `moveSpeed`: 이동 속도
- `lookSensitivity`: 마우스 감도
- `jumpHeight`: 점프 높이
- `gravity`: 아래 방향 가속도이므로 음수

### 1-2. Awake에서 컴포넌트 찾기

`Awake()`의 중괄호 안에 직접 입력합니다.

```csharp
if (characterController == null)
{
    characterController = GetComponent<CharacterController>();
}
```

Inspector 연결이 빠졌을 때 같은 GameObject에서 `CharacterController`를 자동으로 찾는 안전장치입니다.

### 체크포인트 1

1. 파일을 저장합니다.
2. Unity로 돌아가 우측 아래 컴파일 표시가 끝날 때까지 기다립니다.
3. Console의 빨간 오류가 0개인지 확인합니다.
4. Play Mode가 실행되는지 확인합니다.

아직 이동하지 않는 것이 정상입니다.

### 단계별 힌트

- Hint 1: 필요한 컴포넌트는 플레이어와 같은 GameObject에 있습니다.
- Hint 2: Inspector 참조가 `null`일 때만 자동으로 찾습니다.
- Hint 3: `GetComponent<CharacterController>()`의 결과를 `characterController`에 저장합니다.

### 자주 생기는 오류

- `; expected`: `GetComponent<CharacterController>()` 뒤의 세미콜론을 확인합니다.
- `} expected`: `if`와 `Awake`의 닫는 중괄호가 각각 있는지 확인합니다.
- `GetComponent does not exist`: 코드를 클래스 밖이 아니라 `Awake()` 안에 입력했는지 확인합니다.

---

## 2. WASD 이동 — 35분

### 2-1. 입력을 이동 속도로 바꾸는 메서드 추가

`Update()` 아래, `SetLookEnabled()` 위에 다음 메서드를 직접 입력합니다. 다른 메서드의 중괄호 안에 넣지 않도록 주의합니다.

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

코드를 한 줄씩 해석해 봅니다.

1. `Horizontal`은 A/D 또는 왼쪽/오른쪽 방향키 입력입니다.
2. `Vertical`은 W/S 또는 위쪽/아래쪽 방향키 입력입니다.
3. Y축은 높이이므로 평면 이동에서는 `0f`입니다.
4. `ClampMagnitude`는 W와 D를 동시에 눌러도 입력 크기를 1 이하로 제한합니다.
5. `TransformDirection`은 입력 방향을 플레이어가 바라보는 방향으로 바꿉니다.
6. 마지막에 `moveSpeed`를 곱해 초당 이동 속도를 만듭니다.

### 2-2. 매 프레임 이동시키기

비어 있는 `Update()`를 다음과 같이 채웁니다.

```csharp
private void Update()
{
    var velocity = CalculatePlanarVelocity();
    characterController.Move(velocity * Time.deltaTime);
}
```

`velocity`는 초당 이동량입니다. `Time.deltaTime`을 곱하면 컴퓨터의 프레임 속도가 달라도 비슷한 속도로 이동합니다.

### 체크포인트 2

Play Mode에서 확인합니다.

- W와 S로 앞뒤 이동
- A와 D로 좌우 이동
- W+D를 함께 눌렀을 때 지나치게 빨라지지 않음
- Space와 마우스는 아직 동작하지 않음

### 단계별 힌트

- Hint 1: X에는 `Horizontal`, Z에는 `Vertical` 입력을 넣습니다.
- Hint 2: 대각선 입력은 `Vector3.ClampMagnitude(input, 1f)`로 제한합니다.
- Hint 3: `transform.TransformDirection(input) * moveSpeed`를 반환하고 `Move`할 때 `Time.deltaTime`을 곱합니다.

### 자주 생기는 오류

- 뒤로만 움직임: `Horizontal`과 `Vertical`의 위치를 확인합니다.
- 대각선이 빠름: `ClampMagnitude` 줄이 반환문보다 먼저 실행되는지 확인합니다.
- 속도가 너무 빠름: `Move` 호출에 `Time.deltaTime`이 있는지 확인합니다.
- `CalculatePlanarVelocity does not exist`: 메서드 철자와 대소문자를 비교합니다.

### 복구 지점

이 단계가 끝난 `Update()`에는 두 줄만 있습니다. 먼저 `velocity`를 계산하고, 다음 줄에서 `CharacterController.Move`를 호출합니다. 오류가 계속되면 Step 2-1과 Step 2-2의 코드만 다시 비교합니다.

---

## 3. 마우스 시점 회전 — 35분

마인크래프트식 1인칭 시점은 두 회전을 나눠 처리합니다.

- yaw: 플레이어 몸 전체의 좌우 회전
- pitch: 카메라 Pivot의 위아래 회전

### 3-1. 시점 회전 메서드 추가

`CalculatePlanarVelocity()` 아래에 다음 메서드를 추가합니다.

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

`pitch - pitchDelta`로 계산하는 이유는 마우스를 위로 움직였을 때 화면도 위를 보게 하기 위해서입니다. `Mathf.Clamp`는 위아래로 계속 돌아 화면이 뒤집히는 것을 막습니다.

### 3-2. Update에서 호출

현재 `Update()`의 첫 줄에 `HandleLook();`을 추가합니다.

```csharp
private void Update()
{
    HandleLook();

    var velocity = CalculatePlanarVelocity();
    characterController.Move(velocity * Time.deltaTime);
}
```

### 체크포인트 3

- 마우스 좌우 이동: 플레이어 몸과 이동 방향이 함께 회전한다.
- 마우스 상하 이동: 카메라만 위아래로 회전한다.
- 계속 위나 아래로 움직여도 화면이 뒤집히지 않는다.

현재는 커서가 화면 밖으로 나갈 수 있습니다. Step 5에서 잠금 기능을 추가합니다.

### 단계별 힌트

- Hint 1: `Mouse X`는 yaw, `Mouse Y`는 pitch 변화량입니다.
- Hint 2: 누적한 `pitch`를 `Mathf.Clamp(..., -85f, 85f)`로 제한합니다.
- Hint 3: `cameraPivot.localRotation`에는 pitch를, 플레이어 `transform.Rotate`에는 yaw를 적용합니다.

### 자주 생기는 오류

- 상하가 반대로 움직임: `pitch + pitchDelta`가 아니라 `pitch - pitchDelta`인지 확인합니다.
- 카메라가 옆으로 기울어짐: `Quaternion.Euler(pitch, 0f, 0f)`의 축 순서를 확인합니다.
- `NullReferenceException`: Player의 First Person Controller에서 Camera Pivot 참조를 확인합니다.

---

## 4. 중력과 점프 — 40분

### 4-1. 수직 속도 계산 메서드 추가

`HandleLook()` 아래에 다음 메서드를 추가합니다.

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

세 부분의 역할을 구분합니다.

1. 바닥에 있고 내려가는 중이면 작은 음수 `-2f`로 바닥에 붙입니다.
2. 바닥에서 Jump 입력을 받으면 목표 높이에 필요한 위쪽 속도를 계산합니다.
3. 매 프레임 중력을 누적해 다시 내려오게 합니다.

`gravity`는 음수이므로 `jumpHeight * -2f * gravity`는 양수가 되고 제곱근을 계산할 수 있습니다.

### 4-2. 평면 속도에 수직 속도 합치기

`Update()`의 이동 부분을 다음과 같이 바꿉니다.

```csharp
var velocity = CalculatePlanarVelocity();
velocity.y = CalculateVerticalVelocity();
characterController.Move(velocity * Time.deltaTime);
```

### 체크포인트 4

- 플레이어가 공중에 머물지 않고 바닥으로 내려온다.
- 바닥에서 Space를 한 번 누르면 점프한다.
- 공중에서 Space를 반복해도 이중 점프하지 않는다.
- 이동하면서도 점프할 수 있다.

### 단계별 힌트

- Hint 1: `isGrounded`이면서 아래로 이동 중이면 수직 속도를 `-2f`로 보정합니다.
- Hint 2: 점프 속도는 `Mathf.Sqrt(jumpHeight * -2f * gravity)`입니다.
- Hint 3: 접지 보정 → 점프 검사 → `gravity * Time.deltaTime` 누적 → 반환 순서를 지킵니다.

### 자주 생기는 오류

- 점프가 되지 않음: Input Manager의 버튼 이름은 대소문자를 포함해 `Jump`입니다.
- 계속 위로 올라감: `gravity`가 `-20`처럼 음수인지 Inspector에서 확인합니다.
- 바닥에서 떨림: 접지 시 수직 속도를 `0f`가 아니라 작은 음수 `-2f`로 보정했는지 확인합니다.
- 두 번 중력을 곱한 느낌: `gravity`에는 한 번, 최종 `Move`에는 한 번만 `Time.deltaTime`을 적용합니다.

### 복구 지점

점프 코드를 잠시 주석 처리하고 중력만 확인할 수 있습니다. 바닥에 정상적으로 붙으면 점프 `if` 블록의 괄호와 공식만 다시 비교합니다.

---

## 5. 커서 제어와 코드 정리 — 20분

### 5-1. 커서 잠금과 해제 메서드 추가

클래스의 마지막, `SetLookEnabled()` 아래에 다음 세 메서드를 추가합니다.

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
    else if (Input.GetMouseButtonDown(0)
        && Cursor.lockState != CursorLockMode.Locked)
    {
        LockCursor();
    }
}
```

### 5-2. Start와 SetLookEnabled 완성

비어 있던 두 메서드를 다음처럼 채웁니다.

```csharp
private void Start()
{
    LockCursor();
}
```

```csharp
public void SetLookEnabled(bool enabled)
{
    lookEnabled = enabled;
    if (!enabled)
    {
        UnlockCursor();
    }
}
```

### 5-3. 최종 Update 작성

기존 `Update()` 전체를 다음 코드로 정리합니다.

```csharp
private void Update()
{
    UpdateCursorState();

    if (lookEnabled && Cursor.lockState == CursorLockMode.Locked)
    {
        HandleLook();
    }

    var velocity = CalculatePlanarVelocity();
    velocity.y = CalculateVerticalVelocity();
    characterController.Move(velocity * Time.deltaTime);
}
```

### 체크포인트 5

- Play Mode 시작 시 커서가 숨겨지고 화면 중앙에 잠긴다.
- Esc를 누르면 커서가 보이고 자유롭게 움직인다.
- 커서가 풀린 동안 마우스를 움직여도 시점은 회전하지 않는다.
- Game 뷰를 클릭하면 커서가 다시 잠기고 시점 회전이 재개된다.

### 단계별 힌트

- Hint 1: 잠금은 `CursorLockMode.Locked`, 해제는 `CursorLockMode.None`입니다.
- Hint 2: Esc는 잠금을 풀고, 왼쪽 클릭은 잠겨 있지 않을 때 다시 잠급니다.
- Hint 3: `UpdateCursorState()`를 먼저 실행한 뒤 `lookEnabled`와 커서 상태가 모두 참일 때만 `HandleLook()`을 호출합니다.

### 자주 생기는 오류

- Esc 후에도 카메라가 회전함: 최종 `Update()`의 `if` 조건을 확인합니다.
- 클릭해도 다시 잠기지 않음: `Input.GetMouseButtonDown(0)`과 `else if` 위치를 확인합니다.
- 커서가 보이는데 잠겨 있음: `Cursor.visible` 값을 잠금 메서드와 해제 메서드에서 반대로 지정했는지 확인합니다.

---

## 6. 통합 테스트와 오류 해결 — 25분

기능을 하나씩 확인하고 통과하면 체크합니다.

- [ ] Console 빨간 오류가 0개다.
- [ ] W, A, S, D 네 방향으로 이동한다.
- [ ] W+D 대각선 이동이 과속하지 않는다.
- [ ] 마우스 좌우는 플레이어 몸을 회전한다.
- [ ] 마우스 상하는 카메라만 회전하며 `-85`~`85`도에서 멈춘다.
- [ ] 바닥에서 Space로 점프하고 다시 내려온다.
- [ ] Esc로 커서를 해제할 수 있다.
- [ ] Game 뷰 클릭으로 커서를 다시 잠글 수 있다.

### 오류 해결 순서

1. 파일을 저장했는지 확인합니다.
2. Console의 첫 번째 빨간 오류를 더블클릭합니다.
3. 오류 줄 바로 위의 중괄호와 세미콜론을 확인합니다.
4. 메서드가 다른 메서드 안에 들어가지 않았는지 확인합니다.
5. 철자와 대소문자를 Flow 코드와 비교합니다.
6. Player 오브젝트의 `Character Controller`와 `Camera Pivot` 참조를 확인합니다.
7. 마지막으로 선생님과 직전 체크포인트 코드만 비교합니다.

### 증상별 빠른 확인

| 증상 | 먼저 확인할 곳 |
|---|---|
| WASD가 안 됨 | Game 뷰 포커스, 축 이름, `Update` 호출 |
| 카메라가 안 움직임 | 커서 잠금, `cameraPivot`, `HandleLook` 조건 |
| 바닥 아래로 내려감 | CharacterController와 바닥 Collider |
| 점프가 안 됨 | `isGrounded`, `Jump`, 중력 부호 |
| 화면이 뒤집힘 | pitch의 `Mathf.Clamp` 범위 |
| NullReferenceException | Console 첫 줄과 Inspector 참조 |

---

## 7. 기능 변형 챌린지 — 남은 시간 전체

오늘 작성한 컨트롤러를 조금씩 바꾸며 입력, 조건문, 벡터, 접지 상태를 다시 사용합니다.

- 챌린지 1~4는 순서대로 진행합니다.
- 챌린지 5~7은 시간이 남을 때 선택합니다.
- 먼저 예상과 구현 방법을 적은 뒤 코드를 수정합니다.
- 5분 이상 막혔을 때 Hint 1부터 한 단계씩 확인합니다.
- 각 챌린지를 시작하기 전에 현재 파일의 사본을 저장합니다.
- 기존 기능이 깨지면 마지막으로 통과한 체크포인트로 돌아갑니다.

---

### 챌린지 1. Shift 달리기 — 약 20분 · 필수

#### 목표

왼쪽 Shift를 누르는 동안에만 평소보다 빠르게 이동합니다. Shift를 놓으면 즉시 기본 속도로 돌아와야 합니다.

#### 구현 전 생각

1. 한 번 누른 순간이 아니라 누르고 있는 동안을 검사하려면 `GetKeyDown`과 `GetKey` 중 무엇을 사용해야 할까요?
2. `moveSpeed` 자체를 매 프레임 바꾸면 어떤 문제가 생길 수 있을까요?
3. 대각선 이동 제한은 속도 배율을 적용하기 전과 후 중 어디에 남아 있어야 할까요?

예상을 두 문장으로 적은 뒤 구현합니다.

#### Hint 1

Inspector에서 조절할 수 있는 `sprintMultiplier` 필드를 추가합니다. 기본값은 `1.6f`처럼 1보다 큰 값이 적당합니다.

#### Hint 2

`CalculatePlanarVelocity()`에서 입력 벡터를 만든 뒤, 이번 프레임에 사용할 `speedMultiplier`를 결정합니다. 왼쪽 Shift 상태는 `Input.GetKey(KeyCode.LeftShift)`로 확인할 수 있습니다.

#### Hint 3

입력 벡터의 크기 제한은 그대로 유지하고, 마지막 반환식에서 `moveSpeed`와 이번 프레임의 배율을 함께 곱합니다. `moveSpeed` 필드 값 자체는 변경하지 않습니다.

#### 완성 확인

- [ ] Shift를 누르는 동안에만 빨라진다.
- [ ] Shift를 놓으면 기본 속도로 돌아온다.
- [ ] W+D 대각선 이동이 과속하지 않는다.
- [ ] 점프, 마우스 시점, Esc 커서 제어가 그대로 동작한다.

---

### 챌린지 2. Ctrl 천천히 걷기 — 약 15분 · 필수

#### 목표

왼쪽 Ctrl을 누르는 동안 이동 속도를 낮춥니다. Shift와 Ctrl을 함께 누르면 천천히 걷기가 우선해야 합니다.

#### 구현 전 생각

1. Shift 조건과 Ctrl 조건을 각각 독립된 `if`로 쓰면 두 키를 함께 눌렀을 때 어떤 값이 선택될까요?
2. 어떤 조건을 먼저 검사해야 천천히 걷기를 우선할 수 있을까요?

#### Hint 1

0과 1 사이 값을 갖는 `walkMultiplier` 필드를 추가합니다. 예를 들어 `0.45f`는 기본 속도의 45%를 뜻합니다.

#### Hint 2

챌린지 1에서 만든 `speedMultiplier` 결정 부분에 Ctrl 조건을 추가합니다. Ctrl을 먼저 검사하고 Shift는 `else if`로 이어 봅니다.

#### Hint 3

조건 우선순위는 `Ctrl이면 걷기 배율`, `그렇지 않고 Shift이면 달리기 배율`, `둘 다 아니면 1` 순서입니다.

#### 완성 확인

- [ ] Ctrl을 누르는 동안에만 느려진다.
- [ ] Shift와 Ctrl을 함께 누르면 천천히 걷는다.
- [ ] 아무 키도 누르지 않으면 기본 속도를 유지한다.
- [ ] 대각선 제한, 점프, 시점, 커서 제어가 그대로 동작한다.

---

### 챌린지 3. 공중 이동 감소 — 약 20분 · 필수

#### 목표

바닥에서는 기존 속도를 유지하고, 점프한 뒤 공중에서는 좌우 이동이 둔해지게 만듭니다.

#### 구현 전 생각

1. 플레이어가 바닥에 있는지는 어떤 속성으로 확인했나요?
2. 수직 속도까지 공중 배율을 곱하면 점프 높이와 낙하 속도는 어떻게 될까요?
3. 이번 챌린지에서 바꿔야 하는 것은 평면 속도와 전체 속도 중 무엇일까요?

#### Hint 1

0과 1 사이 값을 갖는 `airControlMultiplier` 필드를 추가합니다. 처음에는 `0.55f`로 실험합니다.

#### Hint 2

`CalculatePlanarVelocity()` 안에서 `characterController.isGrounded`가 거짓일 때만 현재 속도 배율에 공중 배율을 추가로 곱합니다.

#### Hint 3

공중 배율은 `velocity.y`가 설정되기 전의 평면 속도 계산에만 적용합니다. `CalculateVerticalVelocity()`는 수정하지 않습니다.

#### 완성 확인

- [ ] 지상 이동 속도는 이전과 같다.
- [ ] 공중에서 방향 전환이 지상보다 둔하다.
- [ ] 점프 높이와 낙하 속도는 이전과 같다.
- [ ] 달리기, 걷기, 대각선 제한, 시점, 커서 제어가 유지된다.

---

### 챌린지 4. R 키로 시작 위치 복귀 — 약 20분 · 필수

#### 목표

게임 시작 위치를 저장하고 R 키를 누르면 그 위치로 돌아갑니다. 복귀 직후에는 이전 낙하 속도가 남아 있지 않아야 합니다.

#### 구현 전 생각

1. 시작 위치는 `Awake()`와 `Start()` 중 언제 저장하는 것이 자연스러울까요?
2. 위치만 바꾸고 `verticalVelocity`를 그대로 두면 높은 곳에서 떨어지던 플레이어는 복귀 직후 어떻게 될까요?
3. `CharacterController`가 켜진 상태에서 Transform 위치를 직접 바꾸면 충돌 처리와 충돌할 가능성이 있습니다. 잠시 껐다 켜려면 어떤 순서가 필요할까요?

#### Hint 1

`Vector3 startPosition` 상태를 추가하고 `Start()`에서 현재 `transform.position`을 저장합니다.

#### Hint 2

`Update()`에서 `Input.GetKeyDown(KeyCode.R)`을 검사하고, 복귀만 담당하는 별도 메서드를 호출합니다.

#### Hint 3

복귀 메서드의 순서는 `CharacterController 끄기 → 위치 복원 → verticalVelocity를 0으로 만들기 → CharacterController 켜기`입니다.

#### 완성 확인

- [ ] 다른 곳으로 이동한 뒤 R을 누르면 시작 위치로 돌아온다.
- [ ] 공중에서 R을 눌러도 이전 낙하 속도가 남지 않는다.
- [ ] 복귀 위치가 블록이나 벽 안이 아니다.
- [ ] 이동, 달리기, 걷기, 점프, 시점, 커서 제어가 유지된다.

필수 경로를 마쳤습니다. Console의 빨간 오류가 없고 기존 기능이 모두 유지될 때만 선택 챌린지로 이동합니다.

---

### 챌린지 5. 한 번만 가능한 이중 점프 — 약 25분 · 선택

#### 목표

지상에서 점프한 뒤 공중에서 Space를 한 번 더 눌러 두 번째 점프를 할 수 있게 합니다. 착지하면 다시 공중 점프를 한 번 사용할 수 있어야 합니다.

#### 구현 전 생각

1. 공중 점프를 사용했는지 기억하려면 어떤 자료형이 적당할까요?
2. 그 상태는 언제 사용할 수 있게 만들고, 언제 사용할 수 없게 만들어야 할까요?
3. 지상 점프와 공중 점프 조건을 같은 프레임에 모두 실행하면 어떤 문제가 생길까요?

#### Hint 1

`extraJumpAvailable`이라는 `bool` 상태를 추가합니다.

#### Hint 2

바닥에 닿았을 때 상태를 다시 사용할 수 있게 합니다. 공중에서 Jump 입력을 받았고 상태가 참일 때만 두 번째 점프 속도를 적용한 뒤 거짓으로 바꿉니다.

#### Hint 3

조건 순서는 다음과 같습니다.

```text
바닥에 닿음 → 공중 점프 사용 가능으로 초기화
바닥에서 Jump 입력 → 일반 점프
그렇지 않고 공중에서 Jump 입력 + 사용 가능 → 공중 점프 후 사용 완료
마지막에 중력 누적
```

#### 완성 확인

- [ ] 지상 점프 후 공중에서 한 번 더 점프한다.
- [ ] 세 번째 Space 입력에는 점프하지 않는다.
- [ ] 착지하면 공중 점프를 다시 한 번 사용할 수 있다.
- [ ] 무제한 상승하지 않고 중력과 이동 기능이 유지된다.

---

### 챌린지 6. 마우스 상하 반전 — 약 15분 · 선택

#### 목표

Inspector의 옵션 하나로 일반 상하 조작과 반전 상하 조작을 선택합니다. 좌우 회전은 변하지 않아야 합니다.

#### 구현 전 생각

1. 두 모드 중 하나를 저장하기에 적당한 자료형은 무엇인가요?
2. 기존 `pitch - pitchDelta`에서 어느 값의 부호를 바꾸면 상하만 반전될까요?
3. `Mathf.Clamp`는 조건문 안과 밖 중 어디에 두어야 두 모드에서 모두 화면 뒤집힘을 막을까요?

#### Hint 1

Inspector에 표시되는 `invertVerticalLook`이라는 `bool` 필드를 추가합니다.

#### Hint 2

`HandleLook()`에서 yaw 계산은 그대로 둡니다. `invertVerticalLook` 값에 따라 pitch에 `pitchDelta`를 더하거나 뺍니다.

#### Hint 3

일반 모드는 기존처럼 빼고, 반전 모드는 더합니다. 두 경우가 끝난 뒤 공통으로 `Mathf.Clamp`와 카메라 회전을 적용합니다.

#### 완성 확인

- [ ] 옵션이 꺼지면 기존 상하 조작과 같다.
- [ ] 옵션이 켜지면 마우스 상하만 반대로 움직인다.
- [ ] 좌우 회전은 두 모드에서 동일하다.
- [ ] 어느 모드에서도 화면이 위아래로 뒤집히지 않는다.

---

### 챌린지 7. 나만의 이동 조합 — 30분 이상 · 확장

#### 목표

앞선 기능 중 두 가지 이상을 조합하고, 다른 학생이 플레이해도 의도한 조작감을 느낄 수 있도록 값을 조정합니다.

#### 구현 전 생각

1. 어떤 플레이 경험을 만들고 싶나요? 빠른 탐험, 조심스러운 점프, 낮은 공중 제어 중 하나를 고릅니다.
2. 선택한 경험을 만들려면 어떤 필드 값을 먼저 바꿔야 할까요?
3. 새 기능 때문에 깨질 가능성이 있는 기존 기능은 무엇인가요?

#### Hint 1

달리기·걷기·공중 이동·위치 복귀·이중 점프·상하 반전 중 두 가지 이상을 선택합니다.

#### Hint 2

한 번에 한 값만 바꾸고 실행 결과를 기록합니다. 여러 값을 동시에 바꾸면 어떤 값이 결과를 만들었는지 판단하기 어렵습니다.

#### Hint 3

코드를 더 늘리기보다 이미 만든 필드와 조건의 값을 조절합니다. 조합 후에는 이 문서의 통합 테스트 여덟 항목을 다시 확인합니다.

#### 완성 확인

- [ ] 선택한 기능 두 가지 이상이 함께 동작한다.
- [ ] 기존 이동·시점·점프·커서 기능이 깨지지 않았다.
- [ ] 다른 학생이 플레이하고 조작감 의견을 한 가지 남겼다.
- [ ] 변경한 조건과 값이 결과에 미친 영향을 설명할 수 있다.

#### 제출 기록

| 항목 | 기록 |
|---|---|
| 선택한 기능 | |
| 변경한 값 | |
| 변경 전 예상 | |
| 실제 실행 결과 | |
| 짝 피드백 | |

## 제출 전 마지막 확인

- `FirstPersonController.cs`를 저장했다.
- Console에 빨간 오류가 없다.
- 오늘의 완성 조건 일곱 가지를 모두 직접 확인했다.
- 다른 Lesson의 파일이나 교사용 코드를 복사하지 않았다.

Lesson 1 완성입니다. Lesson02는 별도의 Unity 프로젝트이며, Lesson01의 이동·시점·점프가 이미 완성된 상태에서 블록 조준과 파기를 시작합니다.
