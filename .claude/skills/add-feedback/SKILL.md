---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트(<이름>Feedback.cs)를 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 클릭·타격 연출을 새로 만들 때 사용한다.
---

# add-feedback

`IFeedback`을 구현하는 연출 컴포넌트를 `<이름>Feedback.cs` 파일 하나로 추가한다.

## 먼저 읽을 것

작업 전에 아래를 읽는다. 읽지 않고 파일을 만들지 않는다.

- `CLAUDE.md`와 `.editorconfig` (C# 규칙, pre-commit 검사)
- `Assets/02.Scripts/InGame/Feedback/IFeedback.cs`: 재생 메서드의 이름과 매개변수를 확인한다. 현재 `Play(ClickInfo clickInfo)`이며, `ClickInfo`(`Click/ClickInfo.cs`)에는 `Damage`, `HitPosition`, `ClickType`이 있다. 시그니처가 바뀌었다면 바뀐 쪽을 따른다.
- 같은 폴더의 `FeedbackContainer.cs`: 있을 때만 읽는다. 현재는 없다.
- 같은 폴더의 기존 피드백(`ScaleFeedback.cs`, `FlashFeedback.cs`, `SoundFeedback.cs` 등): 주석, 필드, `[Header]` 스타일을 맞춘다.
- `Assets/02.Scripts/InGame/Capybara/Capybara.cs`: 피드백을 어떻게 모아 재생하는지 확인한다. 현재는 `GetComponentsInChildren<IFeedback>()`로 찾는다.

## 작업 순서

1. 새 연출에 필요한 값이 `ClickInfo`에 있는지(대미지 숫자는 `Damage`·`HitPosition`, 클릭 종류별 연출은 `ClickType`)와, 새 연출에 필요한 참조(Transform, Renderer, 프리팹, 카메라 등)와 조절값(세기, 시간, 색 등)을 정리한다.
2. 아래 파일을 바꿔야만 연출이 성립하면 **파일을 만들기 전에 멈추고** 이유를 사용자에게 알린다. 마음대로 고치지 않는다.
   - `Capybara`, `FeedbackContainer`, `IFeedback`, `GameManager`, 기존 피드백
3. `Assets/02.Scripts/InGame/Feedback/<이름>Feedback.cs` 하나만 만든다. `.meta`는 Unity가 만든다.
4. 검사한다.
   - 저장소 루트에서 `bash .husky/pre-commit`을 실행해 `dotnet format` 서식 검사의 종료 코드 0을 확인한다.
   - Unity CLI가 연결돼 있으면 다시 컴파일하고 Console 오류를 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.
   - 실패하면 새 파일의 위반만 고치고 다시 실행한다. 다른 사람의 코드는 포맷하지 않는다.

## 구현 규칙

- `public class <이름>Feedback : MonoBehaviour, IFeedback`로 선언한다. 파일명과 클래스명이 같아야 한다.
- 재생 메서드는 `public void Play(ClickInfo clickInfo)`로 구현한다. 값이 필요 없는 연출도 시그니처는 그대로 둔다.
- 재생 메서드는 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둔다. `[Header]`로 묶는다.
- 고정된 참조는 `Awake`에서 한 번만 찾고 필드에 저장한다. 재생할 때마다 찾지 않는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 `DOKill()`로 끊고, 기억해 둔 기준값(원래 크기·색·위치)으로 되돌린 뒤 시작한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError`로 어떤 칸이 비었는지 알리고, 재생 메서드는 그 상태에서 예외 없이 안전하게 종료한다.
- 씬과 프리팹은 건드리지 않는다. 붙이는 방법은 보고로 안내한다.
- C# 규칙은 `.editorconfig`를 따른다. private 필드는 `_camelCase`, 타입은 PascalCase(`_` 금지), 지역변수는 camelCase, 여러 줄 `if`는 중괄호를 쓴다. 한 줄 조기 반환은 허용한다.
- 주석은 기존 피드백처럼 한국어로, 무엇을 하는지 짧게 쓴다.

## 하지 않는 것

- 새 파일 하나 외의 파일 수정, 스테이징, 커밋, 푸시
- hook 우회(`HUSKY=0`, `--no-verify`)나 `.editorconfig` 경고 수준 하향

## 보고할 것

- 새 파일 경로, 기존 파일 변경 여부(없어야 한다)
- 서식 검사 결과(명령과 종료 코드), Console 확인 여부(미확인이면 그렇게 적는다)
- 사용자가 Unity에서 할 일
  - 붙일 오브젝트: 현재 구조에서는 `Capybara` 오브젝트나 그 자식에 붙여야 `GetComponentsInChildren<IFeedback>()`에 잡힌다.
  - 연결할 Inspector 칸
  - Play에서 볼 동작
