# 인게임 코드 지침

`Assets/02.Scripts/InGame/` 아래의 코드(클릭, 카피바라, 피드백 연출 등)를 추가·수정할 때 읽는다. 구조가 바뀌면 이 문서도 함께 고친다.

## 폴더 구조

- `InGame/Click/`: `Clicker`(수동 클릭 입력), `AutoClicker`(자동 클릭), `ClickInfo`(클릭 정보 구조체와 `ClickType`), `ClickEffectSpawner`(클릭 위치 이펙트), `BackgroundTouch`(-Bg- 터치 시 해바라기씨 지급, -Bg-에 부착. UI 위 터치와 다른 콜라이더가 겹친 자리의 터치는 배경 터치로 세지 않는다), `SeedEffectSpawner`(터치 위치 씨앗 아이콘 연출·풀링, `BackgroundTouch` 이벤트 구독, 같은 오브젝트에 부착)
- `InGame/Capybara/`: `Capybara`(맞는 대상. 실제로 맞으면 `OnHit(ClickInfo)` 이벤트를 낸다)
- `InGame/Feedback/`: `IFeedback`과 이를 구현하는 연출 컴포넌트
- 공용 코드는 인게임 밖에 있다: `OutGame/Manager/CurrencyManager`(재화), `OutGame/Upgrade/Manager/UpgradeManager`(클릭력·자동 클릭력), `Core/Number/NumberExtension`(숫자 줄임 표기), `UI/UI_Currency`

## 클릭 흐름

1. `Clicker`가 포인터를 뗄 때 `Physics2D.OverlapPoint`로 `Capybara`를 찾아 `ClickInfo`를 만든다(`Damage = ClickPower`, `HitPosition = 클릭한 월드 좌표`, `ClickType.Manual`).
2. `AutoClicker`가 일정 간격마다 `ClickInfo`를 만든다(`Damage = AutoPower`, `HitPosition = 카피바라 위치`, `ClickType.Auto`).
3. `Capybara.Hit(ClickInfo)`가 대미지가 0 이하면 무시하고, 아니면 모든 `IFeedback`에 `Play(clickInfo)`를 호출한 뒤 `OnHit`을 낸다. 퀘스트는 `QuestProgressReporter`(UI/Quest)가 이 이벤트와 `BackgroundTouch.OnTouched`를 구독해서 센다. 인게임 코드는 퀘스트를 참조하지 않는다.
4. 피드백은 `Capybara.Awake`에서 `GetComponentsInChildren<IFeedback>()`로 한 번 모은다. 그래서 새 피드백은 `Capybara` 오브젝트나 그 자식(현재 `Capybara/Visual`)에 붙여야 재생된다.

`Hit`에 값을 더 넘겨야 하면 매개변수를 늘리지 말고 `ClickInfo`에 필드를 추가한다.

## 데이터와 연출의 분리

- 재화 등 게임 데이터는 `CurrencyManager`만 바꾼다. 현재 카피바라 타격은 재화를 주지 않고, 해바라기씨는 `BackgroundTouch`가 지급한다.
- 피드백(`IFeedback` 구현)은 연출만 한다. 게임 데이터를 바꾸지 않고, `Capybara`·`GameManager`·다른 피드백을 참조하지 않는다. 필요한 값은 `Play(ClickInfo)`로 받는다.
- 클릭 위치 이펙트처럼 카피바라를 맞히는 것과 무관한 연출은 `IFeedback`이 아니라 별도 컴포넌트(`ClickEffectSpawner` 방식)로 만든다.

## 피드백 구현 규칙

- 새 피드백은 `add-feedback` 스킬(`.claude/skills/add-feedback/SKILL.md`)을 따른다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 두고 `[Header]`로 묶는다. 고정 참조는 `Awake`에서 한 번 찾는다.
- 필수 Inspector 칸이 비어 있으면 `Awake`에서 `Debug.LogError`로 알리고, 재생 메서드는 예외 없이 종료한다.
- DOTween: 같은 대상에 Tween을 다시 시작하면 `DOKill()`로 이전 Tween을 끊고 기억해 둔 기준값(크기·색·위치)으로 되돌린 뒤 시작한다. 매번 새로 만드는 오브젝트의 Tween은 `SetLink(gameObject)`로 오브젝트 삭제 시 함께 정리한다.
- 숫자 표시는 `double.ToFormattedString()`을 쓴다(1.50K, 2.30M).

## 씬과 프리팹

- 씬은 `Assets/01.Scenes/GameScene.unity`. 인게임 오브젝트는 `---Game---`(Stage, Capybara 등)과 `---Click---`(Clicker 등) 그룹 아래에 둔다.
- 인게임 프리팹은 `Assets/03.Prefab/Ingame/`, 스프라이트는 `Assets/04.Sprite/Ingame/`에 둔다.
- 카메라는 직교(Orthographic)이다. 월드 좌표는 `Camera.main.ScreenToWorldPoint`로 바꾸고 2D이므로 `z = 0`으로 맞춘다.
- Sorting Order 참고: Sky 0, Spa 1, Bubble/Leaf 5, Capybara Visual 10, Duck 11, 대미지 숫자 20, 클릭 이펙트 100.
- 색 톤: 스테이지는 청록, 카피바라는 따뜻한 주황 갈색이다. 새 연출 색은 이와 어울리는 파스텔 톤으로 맞춘다.
- 씬과 프리팹은 사용자가 요청할 때만 만들거나 수정한다.
