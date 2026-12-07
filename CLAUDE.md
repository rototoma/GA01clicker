# 프로젝트 지침

## 프로젝트 개요

2D 모바일 클리커 게임을 만드는 개인 프로젝트이다. Unity 6.3(6000.3.22f1)과 C#을 사용한다.

## 레이어드 아키텍처 (5계층)

코드는 아래 5개 계층의 역할을 지켜서 작성한다. 새 클래스는 역할에 맞는 계층에 두고, 각 계층이 담지 말아야 할 것을 그 계층에 넣지 않는다. 아이템 구매를 예로 들어 설명한다.

Presentation 계층은 플레이어의 입력을 받고 결과를 화면에 표시한다. MonoBehaviour, UI 갱신, 이펙트가 여기에 들어가며 규칙과 저장 로직은 담지 않는다. 구매 버튼 클릭을 받고 골드 텍스트를 갱신하는 코드가 예시이다.

UseCase 계층은 플레이어의 한 행동을 처음부터 끝까지 진행한다. 행동 단위 클래스, 호출 순서, 결과 반환을 담당하며 세부 규칙 계산과 UI 코드는 담지 않는다. `BuyItemUseCase.Execute()`가 예시이다.

Manager 계층은 게임 중 유지되는 상태를 들고 여러 도메인 객체를 조율한다. 인벤토리나 지갑 같은 현재 상태를 보관하고, 상태 변경 이벤트를 발생시키고, Repository를 호출한다. 화면 처리와 규칙 자체는 담지 않는다. `InventoryManager`, `WalletManager`가 예시이다.

Domain 계층은 게임 규칙과 데이터를 가진다. 엔티티, 값 객체, 규칙 검사가 여기에 들어가며 `UnityEngine` 참조와 저장 방식은 담지 않는다. `Wallet.TrySpend()`, `Item`이 예시이다.

Repository 계층은 데이터 저장과 불러오기를 감춘다. 인터페이스와 그 구현(Json, PlayerPrefs, 서버)을 담으며 게임 규칙은 담지 않는다. `IInventoryRepository`가 예시이다.

## 인게임 코드 작업

- 인게임 관련 코드(`Assets/02.Scripts/InGame/` 아래의 클릭, 카피바라, 피드백 연출 등)를 작성·수정할 때만 `.claude/rules/ingame.md`를 읽고 따른다.
- 인게임과 관련 없는 작업(UI, 아웃게임, 설정, 문서 등)에서는 `.claude/rules/ingame.md`를 읽지 않는다.

## C# 작업 완료 전 필수 검사

- `Assets/02.Scripts/`의 C#을 추가·수정하기 전에 `.editorconfig`을 읽고 팀 규칙을 따른다.
- 여러 줄 `if`에는 중괄호를 사용한다(`IDE0011`, `csharp_prefer_braces = when_multiline`). 조건이 여러 줄이거나 본문이 다른 제어문인 경우도 포함한다. 한 줄 조기 반환은 현재 팀 규칙대로 허용한다.
- C# 수정 후 완료를 보고하기 전에 저장소 루트에서 실제 pre-commit 검사를 실행하고 종료 코드 0을 확인한다. Git Bash에서는 `bash .husky/pre-commit`으로 커밋 없이 실행할 수 있다.
- 현재 hook의 검사 명령은 다음과 같다. hook이 변경되면 hook의 최신 명령을 기준으로 한다.

  ```powershell
  dotnet format "GA01clicker.sln" --verify-no-changes --severity warn --include Assets/02.Scripts/
  ```

  `.sln`이 없으면 hook과 동일하게 `.slnx`를 사용한다. 둘 다 없으면 없다고 보고하고 작업을 멈춘다.

- Unity 컴파일 성공이나 `git diff --check`만으로 위 검사를 대신하지 않는다. 검사를 통과한 뒤 C#을 다시 수정했다면 재검사한다.
- 실패하면 자신이 작성·수정한 범위의 위반을 고치고 다시 실행한다. 다른 팀원의 코드까지 일괄 포맷하지 않는다. 환경 문제나 기존 코드 때문에 통과하지 못하면 원인과 미검증 범위를 명시한다.
- 통과를 위해 hook을 끄거나(`HUSKY=0`, `--no-verify`) `.editorconfig`의 경고 수준을 낮추지 않는다.
- 사용자 요청 없이 스테이징·커밋·푸시하지 않는다. 기존 스테이징 상태와 사용자 변경은 보존한다. 검사 대상은 작업 트리이므로 실제 커밋에는 수정된 최신 파일이 포함되어야 한다.


