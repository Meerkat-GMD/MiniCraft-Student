# Lesson 3 학생 실습: 블록 수집과 인벤토리

## 오늘 작성할 메서드

- `InventoryModel.Add`
- `InventoryModel.Select`
- `InventoryModel.TryConsumeSelected`
- `InventoryModel.Count`
- `HotbarView.HandleSlotSelection`
- `HotbarView.RenderSlot`
- `BlockInteractor.TryMineTarget`

코드에서 `TODO Lesson 3`를 검색하고 Hint 1, 2, 3 순서로 확인하세요.

## 구현 전 확인

- Console 컴파일 오류가 없다.
- Play Mode가 실행된다.
- 이전 Day 기능은 작동한다.
- 오늘 기능 입력은 안전하게 무시된다.

## 구현 후 완료 조건

- 블록 수집과 인벤토리 기능이 Play Mode에서 작동한다.
- 이전 기능이 계속 작동한다.
- Console에 처리되지 않은 예외가 없다.

## 문제 해결 순서

첫 Console 오류 → Inspector 참조 → Layer/Collider → 입력 조건 → 데이터 변경 순서로 확인하세요.