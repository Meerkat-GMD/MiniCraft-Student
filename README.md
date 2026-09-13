# MiniCraft Student

Unity `6000.3.23f1`을 사용하는 5차시 3D 블록 게임 학생용 프로젝트입니다.

## 수업 시작

각 Lesson은 서로 독립된 Unity 프로젝트입니다. 수업 차시에 맞는 폴더 하나를 Unity Hub에 추가해서 엽니다.

- `MiniCraft_Student_Lesson1`: 컨트롤러 최소 뼈대에서 이동, 시점 회전, 점프를 직접 작성
- `MiniCraft_Student_Lesson2`: 블록 조준과 파기
- `MiniCraft_Student_Lesson3`: 인벤토리, 핫바, 아이템 수집
- `MiniCraft_Student_Lesson4`: 블록 설치와 수량 소비
- `MiniCraft_Student_Lesson5`: 채굴·설치 피드백

프로젝트를 연 뒤 `Assets/Lesson0N/Docs/START_HERE.md`를 먼저 읽으세요.

- Lesson01은 [210분 Lesson 1 Flow](MiniCraft_Student_Lesson1/Assets/Lesson01/Docs/FLOW.md)를 보며 `FirstPersonController.cs`를 최소 뼈대부터 직접 작성합니다.
- Lesson02~Lesson05는 **각 5시간 운영 목표, 휴식 별도·실제 소요 시간 미검증**로 강사와 함께 코드를 입력하며 완성합니다. TODO 외에 제공된 보조 코드도 함께 작성합니다.

| 수업 | 따라 만들기 교안 | 함께 작성할 내용 |
|---|---|---|
| Lesson02 | [기초+확장 FLOW](MiniCraft_Student_Lesson2/Assets/Lesson02/Docs/FLOW.md) | 블록 데이터, Raycast, 강조 표시, 채굴, 입력 |
| Lesson03 | [기초+확장 FLOW](MiniCraft_Student_Lesson3/Assets/Lesson03/Docs/FLOW.md) | 슬롯 모델, 검색·추가·소비, 핫바, 이벤트, 수집 |
| Lesson04 | [기초+확장 FLOW](MiniCraft_Student_Lesson4/Assets/Lesson04/Docs/FLOW.md) | 격자·법선, 프리팹, 충돌 검사, 설치·소비 |
| Lesson05 | [기초+확장 FLOW](MiniCraft_Student_Lesson5/Assets/Lesson05/Docs/FLOW.md) | 파티클, 효과음 생성·재생, 재질색, 성공 이벤트 연결 |

각 FLOW는 기초편(FOUNDATION)과 새 기능 확장편(EXPANSION)으로 연결되며 입력 코드·강사 설명·동시 확인을 포함합니다. 기존 각 구간의 30분 표기는 폐기했습니다. 기존 메서드는 해당 단계에서만 교체하고 중복 추가하지 않습니다.

각 Lesson은 서로 독립적이므로 앞 수업에 참여하지 못했어도 해당 차시부터 진행할 수 있습니다. Lesson01은 플레이어 조작 전 상태, 나머지 Lesson은 해당 차시 TODO 전 상태에서도 컴파일되고 Play Mode가 실행됩니다. Lesson03의 채굴은 수집 기능과 함께 다시 작성하므로 시작 상태에서는 블록이 제거되지 않습니다. 정확한 시작 상태와 단계별 결과는 각 FLOW를 따릅니다.

## 새로 함께 구현할 기능

- Lesson02: 누르기 채굴, 대상 변경 취소, 도구 전환·내구도·수리, 진행도 HUD
- Lesson03: 스택 제한·분산 저장, 휠 순환, 정렬, 인벤토리 패널
- Lesson04: 설치 가능 미리보기, 마지막 설치 취소와 환불
- Lesson05: 성공 목표, 일시정지·클리어 화면, 씬 재시작

Student는 이전 차시 확장까지 포함하고 오늘 확장은 교안에서 직접 작성합니다. Teacher는 해당 차시 확장까지 완성되어 있습니다. 분량을 시간으로 확정하려면 실제 학생과 수업 리허설이 필요합니다.
