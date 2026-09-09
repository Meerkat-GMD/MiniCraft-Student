# Lesson 5 Flow: 파티클과 효과음을 직접 만들고 연결하기

**기초편 예상: 100~150분. 기존 30분 배정은 폐기합니다.** PlayFeedback 한 메서드만 채우지 않고, 제공되어 있던 BlockFeedback 내부도 강사와 함께 작성합니다. 파티클 발사, 소리 데이터 생성, 재생, 블록 색 전달을 하나씩 연결합니다.

## 준비와 입력 규칙

Unity `6000.3.23f1`에서 `Assets/Lesson05/Scenes/MiniCraft.unity`를 엽니다. 이하 파일 위치는 `Assets/Lesson05/Scripts/` 기준입니다. 이동·수집·핫바·설치는 완성되어 있습니다. 오늘 TODO가 비어 있으면 채굴·설치 효과가 재생되지 않는 것이 정상입니다.

동일 이름의 메서드를 찾아 **메서드 전체를 교체**합니다. 이미 완성된 메서드도 강사와 함께 다시 입력합니다. 모든 파일을 처음부터 지우지 않고 선언과 호출 관계를 유지합니다. 이 순서에서는 호출되는 메서드가 이미 존재하므로 각 단계에서 저장할 수 있습니다.

외부 오디오 파일을 준비하지 않아도 되도록 현재 완성본의 소리 생성 코드를 사용합니다. 배열, 반복문, 0~1 비율을 눈으로 확인하면서 설명합니다. 음향 수학을 따로 증명하지 않고 각 식이 소리의 길이·크기·변화를 담당한다는 수준에서 따라갑니다.

기존 각 구간은 사용자 피드백에 따라 약 10~15분으로 다시 잡습니다. 실측값은 아닙니다. 설명과 입력, 동시 확인을 포함합니다.

## 기초편 순서 — 구간당 약 10~15분

| 구간 | 분 | 함께 만드는 내용 |
|---|---:|---|
| 순서대로 진행 | 10~15 | 효과 컴포넌트 참조와 파티클 설정 |
| 순서대로 진행 | 10~15 | 위치·색·개수를 받아 파티클 발사 |
| 순서대로 진행 | 10~15 | 소리 한 번 재생과 볼륨 |
| 순서대로 진행 | 10~15 | 샘플 배열로 설치음 만들기 |
| 순서대로 진행 | 10~15 | 음높이와 감쇠를 적용한 설치음 |
| 순서대로 진행 | 10~15 | 잡음으로 짧은 채굴음 만들기 |
| 순서대로 진행 | 10~15 | 초기화와 채굴·설치 효과 묶기 |
| 순서대로 진행 | 10~15 | 블록 재질색과 효과 분기 연결 |
| 순서대로 진행 | 10~15 | 성공한 채굴·설치에만 효과 호출 |
| 순서대로 진행 | 10~15 | 효과 수치 조절과 최종 연결 완성 |

## 1. 효과 오브젝트와 참조 준비 — 약 10~15분

**파일:** `Feedback/BlockFeedback.cs`.

씬의 `Block Feedback` 오브젝트를 선택합니다. 제공된 AudioSource, ParticleSystem, BlockFeedback을 사용하며 같은 컴포넌트를 중복 추가하지 않습니다. BlockFeedback의 Audio Source와 Particles 필드에 같은 오브젝트의 컴포넌트가 연결되어 있는지 확인합니다.

아래 선언을 기존 위치에서 함께 다시 입력합니다. 클래스와 다른 메서드는 유지합니다.

```csharp
[SerializeField] private AudioSource audioSource;
[SerializeField] private ParticleSystem particles;

private AudioClip mineClip;
private AudioClip placeClip;
```

강사와 Inspector를 함께 설정합니다. AudioSource의 Play On Awake는 끄고 Spatial Blend는 기존값 0.7을 사용합니다. ParticleSystem은 Play On Awake를 끄고 Start Lifetime 0.45, Start Speed 2.2, Start Size 0.12, Gravity Modifier 0.8, Max Particles 48로 맞춥니다. Emission 모듈은 끕니다. 자동 방출 대신 코드에서 필요한 개수만 Emit할 것입니다.

**동시 확인:** Play 시작만으로 입자가 계속 나오거나 소리가 반복되지 않는지 확인합니다. 씬 안에 AudioListener가 있는 플레이어 카메라를 확인합니다. 설정을 바꿨다면 Play 종료 상태에서 최종 값을 저장합니다.

## 2. 파티클을 필요한 위치에 발사 — 약 10~15분

`BlockFeedback.Emit`을 함께 교체합니다.

```csharp
private void Emit(Vector3 position, Color color, int count)
{
    if (particles == null)
    {
        return;
    }

    particles.transform.position = position;
    var emit = new ParticleSystem.EmitParams
    {
        startColor = color
    };
    particles.Emit(emit, count);
}
```

강사는 위치 이동, EmitParams 생성, startColor 설정, Emit 호출을 나누어 입력합니다. `count`는 한 번에 발사할 입자 개수입니다. ParticleSystem 전체 Material 색을 바꾸는 대신 이번 방출의 입자 색을 전달합니다.

참조가 없으면 return하는 이유를 설명합니다. 이는 입자 표시를 건너뛰는 동작이며 게임 데이터까지 취소하는 동작은 아닙니다. 정상 완성 상태에서는 참조가 연결되어 있어야 합니다.

**동시 확인:** 저장하고 Console을 확인합니다. 아직 상호작용 쪽 PlayFeedback이 비어 있어 실제 채굴 시 입자가 안 보일 수 있습니다. ParticleSystem의 Scene 뷰 미리보기는 효과 형태를 보는 용도이며 실제 성공 이벤트 연결과 다릅니다.

## 3. AudioSource로 한 번 재생 — 약 10~15분

같은 파일의 `Play`를 교체합니다.

```csharp
private void Play(AudioClip clip, float volume)
{
    if (audioSource != null && clip != null)
    {
        audioSource.PlayOneShot(clip, volume);
    }
}
```

AudioClip은 소리 데이터이고 AudioSource는 재생하는 컴포넌트입니다. 한 소리 데이터를 여러 번 재생할 수 있으므로 매 클릭마다 샘플 배열을 다시 만들 필요는 없습니다. `PlayOneShot`에 clip과 볼륨 배율을 전달합니다.

강사는 null 조건 두 개를 따로 읽습니다. 재생기가 없거나 클립이 없으면 이번 소리를 건너뜁니다. `Play()`라는 우리 메서드 이름과 `audioSource.PlayOneShot()`이라는 Unity 메서드를 구별합니다.

**동시 확인:** 파일에 `using UnityEngine;`이 유지되어 있는지 확인하고 저장합니다. AudioSource의 Mute가 꺼져 있고 Game 뷰의 오디오 음소거가 해제되어 있는지 같이 확인합니다. 실제 소리 비교는 생성과 호출 연결을 마친 뒤 진행합니다.

## 4. 배열을 오디오 클립으로 바꾸기 — 약 10~15분

`CreateToneClip`을 아래 **중간 코드**로 교체합니다. 이 시간에는 일정한 높이의 짧은 소리를 만들고 다음 시간에 변화를 넣습니다.

```csharp
private static AudioClip CreateToneClip()
{
    const int sampleRate = 22050;
    const int sampleCount = 1764;
    var samples = new float[sampleCount];

    for (var index = 0; index < sampleCount; index++)
    {
        samples[index] = Mathf.Sin(2f * Mathf.PI * 300f * index / sampleRate)
            * 0.35f;
    }

    var clip = AudioClip.Create("Place", sampleCount, 1, sampleRate, false);
    clip.SetData(samples, 0);
    return clip;
}
```

1초에 22050개의 값을 재생하므로 1764개는 0.08초입니다. samples의 값은 파형의 높이를 뜻하며 0.35를 곱하면 진폭이 줄어듭니다. `1`은 모노 채널 수, 마지막 false는 스트리밍하지 않는다는 인자입니다. `SetData`로 배열 내용을 클립에 복사합니다.

강사는 배열의 첫 몇 칸을 그림으로 보여주고, 반복문이 모든 칸을 채운다는 점을 설명합니다. 사인 곡선 공식은 그대로 함께 입력하되 `sampleCount`, `sampleRate`, `0.35f`가 맡은 역할은 구별합니다.

**동시 확인:** 저장해 컴파일 오류가 없는지 확인합니다. 이 단계는 최종 효과 연결 전이므로 귀로 비교하려고 임의 호출 코드를 덧붙이지 않습니다.

## 5. 짧게 줄어드는 설치음 — 약 10~15분

`CreateToneClip` 전체를 아래 최종 코드로 교체합니다.

```csharp
private static AudioClip CreateToneClip()
{
    const int sampleRate = 22050;
    const int sampleCount = 1764;
    var samples = new float[sampleCount];

    for (var index = 0; index < sampleCount; index++)
    {
        var progress = index / (float)sampleCount;
        var frequency = Mathf.Lerp(360f, 220f, progress);
        samples[index] = Mathf.Sin(2f * Mathf.PI * frequency * index / sampleRate)
            * (1f - progress)
            * 0.35f;
    }

    var clip = AudioClip.Create("Place", sampleCount, 1, sampleRate, false);
    clip.SetData(samples, 0);
    return clip;
}
```

`progress`는 재생 구간에서 얼마나 진행했는지 나타내는 0~1 비율입니다. `index / (float)sampleCount`의 형변환을 빼면 정수 나눗셈이 되어 대부분 0이 됩니다. `1f - progress`를 곱해 소리가 점점 작아지게 만듭니다.

`Mathf.Lerp(360f, 220f, progress)`로 파형 계산에 쓰는 값을 바꿉니다. 이 코드는 짧은 게임 효과를 만드는 단순한 파형이며 정밀한 주파수 스윕 합성을 다루는 수업은 아닙니다. 강사는 이전 코드와 달라진 progress, frequency, 감쇠 세 부분을 나란히 보여줍니다.

**동시 확인:** 전원이 `(float)`와 `1f - progress`를 입력했는지 확인하고 저장합니다. 최종 듣기 비교는 10단계에서 함께 진행합니다.

## 6. 잡음으로 채굴음 만들기 — 약 10~15분

`CreateNoiseClip`을 함께 교체합니다.

```csharp
private static AudioClip CreateNoiseClip()
{
    const int sampleRate = 22050;
    const int sampleCount = 2205;
    var samples = new float[sampleCount];
    var random = new System.Random(731);
    var previous = 0f;

    for (var index = 0; index < sampleCount; index++)
    {
        var noise = (float)(random.NextDouble() * 2.0 - 1.0);
        previous = Mathf.Lerp(previous, noise, 0.35f);
        samples[index] = previous * (1f - index / (float)sampleCount);
    }

    var clip = AudioClip.Create("Mine", sampleCount, 1, sampleRate, false);
    clip.SetData(samples, 0);
    return clip;
}
```

`System.Random(731)`은 같은 수열을 재현하기 위한 시작값입니다. NextDouble의 0~1 값을 `* 2.0 - 1.0`으로 -1~1 범위로 바꿉니다. previous를 이용한 Lerp는 변화가 너무 거칠지 않게 이전 값과 새 잡음을 섞습니다.

여기에서도 마지막에 감쇠를 곱해 짧게 사라지는 소리를 만듭니다. 샘플 2205개를 22050Hz로 재생하므로 길이는 0.1초입니다. 설치음의 사인 값 대신 잡음을 채웠지만 클립 생성·SetData·반환 구조는 같습니다.

**동시 확인:** `System.Random`을 정확히 썼는지 확인합니다. `UnityEngine.Random`과 이름이 겹치므로 전체 이름을 사용합니다. 저장하고 두 생성 메서드가 모두 AudioClip을 반환하는지 확인합니다.

## 7. 초기화와 두 가지 효과 묶기 — 약 10~15분

먼저 `Awake`를 함께 교체합니다.

```csharp
private void Awake()
{
    mineClip = CreateNoiseClip();
    placeClip = CreateToneClip();
}
```

클립은 시작할 때 한 번 만들고 필드에 저장합니다. 이어서 `PlayMine`, `PlayPlace`를 교체합니다.

```csharp
public void PlayMine(Vector3 position, Color color)
{
    Emit(position, color, 12);
    Play(mineClip, 0.45f);
}
```

```csharp
public void PlayPlace(Vector3 position, Color color)
{
    Emit(position, color, 6);
    Play(placeClip, 0.3f);
}
```

채굴은 12개 입자와 볼륨 0.45, 설치는 6개 입자와 볼륨 0.3으로 구별합니다. 두 메서드는 같은 Emit과 Play를 재사용하므로 입자 위치 처리나 null 검사를 복사할 필요가 없습니다.

**동시 확인:** 아직 BlockInteractor의 연결이 남아 있음을 확인하고 저장합니다. `Awake → CreateNoiseClip/CreateToneClip`, `PlayMine/PlayPlace → Emit/Play` 호출 관계를 강사가 화면에 표시합니다. 컴파일 오류가 있다면 누락된 메서드 이름부터 함께 대조합니다.

## 8. 블록 색과 효과 종류 연결 — 약 10~15분

**파일:** `Interaction/BlockInteractor.cs`.

먼저 기존 `GetBlockColor`를 함께 교체합니다.

```csharp
private static Color GetBlockColor(GameObject blockObject)
{
    var renderer = blockObject.GetComponent<Renderer>();
    return renderer != null && renderer.sharedMaterial != null
        ? renderer.sharedMaterial.color
        : Color.white;
}
```

Renderer나 Material이 없으면 흰색을 사용합니다. 여기서는 공유 Material의 색을 읽기만 하며 바꾸지 않습니다. 다른 블록의 색까지 바뀌는 동작을 만들지 않습니다.

이어서 TODO인 `PlayFeedback`을 교체합니다.

```csharp
private void PlayFeedback(bool isMining, Vector3 position, GameObject blockObject)
{
    if (feedback == null)
    {
        return;
    }

    var color = GetBlockColor(blockObject);
    if (isMining)
    {
        feedback.PlayMine(position, color);
    }
    else
    {
        feedback.PlayPlace(position, color);
    }
}
```

isMining이 true면 채굴, false면 설치입니다. 성공 행동의 위치와 블록 색을 효과 컴포넌트에 넘깁니다. BlockInteractor는 파형이나 입자 상세 설정을 알 필요 없이 의미가 드러나는 메서드를 호출합니다.

**동시 확인:** BlockInteractor의 Feedback 필드가 씬의 Block Feedback 컴포넌트를 가리키는지 확인하고 Play합니다. 이제 기존 호출 지점에서 채굴·설치 효과가 나옵니다. 다음 단계에서는 그 호출 지점도 함께 작성합니다.

## 9. 성공 지점에만 효과 호출 — 약 10~15분

`TryMineTarget`과 `TryPlaceSelected`를 아래 최종 코드로 함께 교체합니다. 이전 기능 전체를 다시 설명하지 않고 이번에 추가되는 PlayFeedback의 위치를 중심으로 입력합니다.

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
    return true;
}
```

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
    return true;
}
```

채굴에서는 수집 성공을 확인하고 파괴하기 전에 블록의 색을 읽습니다. 설치에서는 생성과 수량 소비가 모두 성공한 뒤 효과를 냅니다. 함수 맨 위에서 효과를 호출하면 빈 슬롯이나 막힌 설치에서도 성공 소리가 나므로 그렇게 하지 않습니다.

**동시 확인:** Dirt 채굴→Stone 채굴→Dirt 설치→빈 슬롯 설치 시도→Bedrock 채굴 시도 순으로 같이 조작합니다. 성공한 행동에만 소리와 입자가 나타나고 재료에 따라 입자 색이 달라집니다.

## 10. 효과 수치를 같이 조정하고 마무리 — 약 10~15분

강사가 `PlayMine`의 기존 호출 줄을 아래처럼 **잠시 교체**하고 전원이 같이 입력합니다.

```csharp
Emit(position, color, 24);
Play(mineClip, 0.2f);
```

저장 후 Play를 다시 시작하고 Dirt를 채굴합니다. 입자는 많아지고 소리는 작아집니다. 다음으로 Play를 종료하고 원래 값으로 되돌립니다.

```csharp
Emit(position, color, 12);
Play(mineClip, 0.45f);
```

설치 효과는 원래 `Emit(position, color, 6)`과 `Play(placeClip, 0.3f)`를 유지합니다. 강사는 한 번에 한 종류의 값만 바꾸어 화면·소리 변화와 코드의 관계를 보여줍니다. 학생이 별도 효과를 설계하는 과제를 내지 않습니다.

**동시 확인:** Play를 종료하고 최종 값을 저장한 뒤 다시 실행합니다. 연속 채굴과 설치를 해 보고, Game 뷰 음소거·AudioSource Mute·참조 누락을 강사와 같이 확인합니다. 소리가 안 들릴 때 진폭을 무작정 키우지 않습니다.

현재 소리는 AudioSource 오브젝트 위치에서 재생되고, 파티클을 같은 오브젝트에서 이동시키는 구조입니다. 설치·채굴 위치 전달이 Emit에서 transform 이동으로 이어지는 부분을 마지막으로 짚습니다. 파티클 Simulation Space가 Local이면 기존 입자가 발사기 이동을 따라갈 수 있으므로, 서로 다른 위치에 빠르게 효과를 내는 경우의 모습도 함께 관찰합니다. 이번 최종 코드는 기존 설정을 유지합니다.

## 수업 종료 상태

강사와 함께 파티클 방출과 효과음 생성부터 성공 행동 연결까지 작성했습니다. 채굴·설치·수집 데이터는 기존대로 동작하고, 성공한 순간의 위치와 재료색이 효과로 전달됩니다. Play를 종료하고 코드와 씬을 저장합니다.


다음으로 [확장편](EXPANSION.md)을 강사와 함께 작성합니다. 기초편만으로 5시간 분량이라고 계산하지 않습니다.
