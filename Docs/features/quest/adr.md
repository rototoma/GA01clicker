# 일일 퀘스트 ADR

- 날짜: 2026-12-09
- 관련 문서: [spec-fixed.md](spec-fixed.md) (이 문서는 스펙을 바꾸지 않는다. 규칙 번호 R1~R48은 스펙을 가리킨다.)

## 전체 구조

업그레이드 기능과 같은 모양의 5계층 구조로 만든다. 업그레이드는 `UpgradeSpec`(기획 값 한 줄) + `UpgradeSpecTableSO`(테이블 에셋) → `Upgrade`(엔티티) → `UpgradeManager`(상태 보관·이벤트) 구조를 쓰고 있다. 같은 모양으로 만들면 기획자는 같은 방식으로 테이블을 고치고, 개발자는 새 개념 없이 읽을 수 있다.

```
[InGame]  BackgroundTouch / Capybara / Hamster
              │ (기존·추가 이벤트만 발생, 퀘스트를 모름)
              ▼
Presentation  QuestProgressReporter ─┐   UI_QuestButton / UI_QuestPopup / UI_QuestItem
                                     │        │ 구독(이벤트)          │ 버튼 입력
UseCase       ReportQuestProgressUseCase   ClaimQuestRewardUseCase / ClaimAllQuestRewardsUseCase
                                     │        │
Manager       QuestManager (현재 퀘스트 상태, 초기화 감시, 이벤트)  ── CurrencyManager
                                     │
Domain        Quest, QuestSpec, QuestSpecTableSO, QuestGoalType, QuestState,
              IQuestUnlockCondition(+구현), QuestDay(날짜 계산), QuestOrder(정렬 규칙)
                                     │
Repository    IQuestRepository, IServerTimeProvider, IQuestRewardService (+ 로컬/서버 구현)
```

- 폴더는 업그레이드와 같이 `OutGame/Quest/2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`로 나누고, UI는 `UI/Quest/`에 둔다.
- 따르는 기준: `CLAUDE.md`의 5계층, 재화는 `CurrencyManager`만 바꾸고 금액은 `Currency` 값 객체로 다룬다, 인게임 코드와 피드백은 게임 데이터를 직접 바꾸지 않는다(`.claude/rules/ingame.md`).

---

## ADR-1. 기획 데이터는 `QuestSpec` + `QuestSpecTableSO`로 둔다

- 상태: 확정

### Decision
- 퀘스트 한 줄의 기획 값을 `QuestSpec`(직렬화 클래스)으로 두고, 목록을 `QuestSpecTableSO`(ScriptableObject)로 관리한다.
- `QuestSpec`: 퀘스트 ID, 목표 타입, 목표 수량, 보상 재화 종류, 보상 수량, 해금 타입, 해금 인자(선행 퀘스트 ID)
- 테이블의 순서가 곧 R39의 "데이터 테이블 순서"이다.
- 진행도·상태처럼 플레이 중 바뀌는 값은 `QuestSpec`에 두지 않는다(업그레이드와 같은 규칙).

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| CSV/JSON 표 파일 | 외부 표 파일을 읽어 테이블 생성 | 퀘스트 수가 적고 업그레이드가 ScriptableObject를 쓰고 있다. 표가 커지거나 서버에서 내려받아야 하면 그때 바꾼다. |

### Consequences
- 장점: 목표 수량, 보상, 해금 관계, 목록 순서를 모두 테이블 에셋에서 바꾼다. 코드 수정이 필요 없다(R4). 업그레이드 테이블과 같은 방식이라 익숙하다.
- 단점: 테이블을 Unity 에디터에서만 고칠 수 있다. 서버에서 퀘스트 목록을 내려받으려면 데이터 방식을 바꿔야 한다.

---

## ADR-2. 목표 타입은 enum + 단일 보고 창구로 받는다

- 상태: 확정

### Decision
- 목표 타입은 `QuestGoalType` enum으로 두고, 모든 카운트는 **"어떤 타입의 행동이 몇 번 일어났다"** 하나의 형태로 보고한다.

  ```
  ReportQuestProgressUseCase.Execute(QuestGoalType type, long amount = 1)
    → QuestManager가 해금된 & 진행 중인 같은 타입 퀘스트 모두에 더한다 (R9)
    → 목표 수량에서 멈추고(R10) 완료로 바꾼다(R11)
  ```

- 인게임 코드는 퀘스트를 모른다. Presentation 계층의 `QuestProgressReporter`가 인게임 이벤트를 구독해 목표 타입으로 바꿔 전달한다.
  - 배경 탭: 기존 `BackgroundTouch.OnTouched`
  - 카피바라 탭: `Capybara`에 맞았을 때의 이벤트를 추가하고, `ClickType.Manual`만 보고한다(R5 자동 클릭 제외)
  - 햄스터 탭: 햄스터 탭 기능이 생길 때 이벤트를 추가한다(스펙 전제 조건)
- R7(맨 위 대상 하나만), R8(UI 탭 제외)은 퀘스트가 아니라 **이벤트를 내는 쪽의 입력 판정**으로 지킨다. 각 이벤트가 "그 대상이 실제로 탭되었을 때만" 발생하면 퀘스트는 받은 그대로 세면 된다.

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| 목표 타입마다 전략 객체 | `IQuestGoal`을 두고 타입별 클래스가 직접 이벤트를 구독 | 지금 타입은 모두 "횟수 +1"이라 클래스만 늘고 하는 일은 같다. 횟수가 아닌 목표가 생길 때 전환한다. |
| 인게임 코드가 `QuestManager`를 직접 호출 | `BackgroundTouch` 안에서 `QuestManager.Instance.Report(...)` | 가장 짧지만 인게임이 퀘스트에 묶이고, 인게임 지침(게임 데이터를 바꾸지 않음)과 맞지 않는다. |
| 전역 이벤트 버스 | 모든 게임 이벤트를 한 버스로 발행·구독 | 다른 기능은 아직 버스를 쓰지 않는다. 퀘스트 하나 때문에 새 공용 기반을 만드는 것은 과하다. 이벤트를 내는 곳이 많아지면 다시 검토한다. |

### Consequences
- 장점: 목표 타입을 추가할 때 enum 값 1개, 보고 지점 1곳, 문구·아이콘 1줄만 고친다(R3). 인게임은 이벤트만 내고 퀘스트는 중계 컴포넌트로만 받아서, 퀘스트를 꺼도 인게임은 그대로 동작한다.
- 단점:
  - "레벨 N 달성"(현재 값 기준)이나 "N초 동안 유지" 같은 횟수가 아닌 목표는 단일 보고 창구로 표현하기 어렵다. 그런 타입이 생기면 목표 타입도 전략 객체로 바꿔야 한다.
  - R7, R8이 지켜지는지는 `Clicker`·`BackgroundTouch`·햄스터 탭이 서로 겹치지 않게 판정하는지에 달려 있다. 퀘스트 테스트만으로는 확인되지 않아서 입력 쪽 검사가 따로 필요하다.
  - 인게임 코드 수정이 필요하다: `Capybara`에 "맞았을 때" 이벤트를 추가하고, 햄스터 탭 기능과 이벤트를 추가해야 한다(`ingame.md` 지침 적용).

---

## ADR-3. 해금 타입은 조건 객체(전략) + 생성 함수로 판정한다

- 상태: 확정

### Decision
- 해금 조건은 `IQuestUnlockCondition` 인터페이스와 타입별 구현으로 둔다: `AlwaysUnlockedCondition`(없음), `PrerequisiteClaimedCondition`(선행 퀘스트 수령)
- `QuestSpec`의 해금 타입·인자로 조건 객체를 만드는 생성 함수가 한 곳에 있다.
- `QuestManager`는 수령이 성공할 때마다 잠긴 퀘스트의 조건을 다시 검사하고, 통과하면 해금(진행도 0, R16)하고 저장한다. 한 번 해금되면 다시 잠그지 않는다(R17).
- 수령 이력은 따로 저장하지 않는다. 나중에 추가하는 퀘스트는 해금 조건 "없음"만 쓰므로, 예전에 받은 선행 퀘스트를 다시 확인할 일이 없다.

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| enum + switch | 해금 타입 enum 하나와 판정 switch 한 곳 | "없음"은 항상 참이고 "선행 퀘스트 수령"은 다른 퀘스트를 봐야 한다. 이후 후보(햄스터 보유, 업그레이드 레벨)는 다른 시스템을 봐야 한다. 판정 로직이 타입마다 달라서 switch가 점점 커진다. |
| 수령 이력 저장 | 한 번이라도 받은 퀘스트 ID를 계속 저장 | 나중에 선행 조건이 있는 퀘스트를 추가하지 않기로 해서 쓸 일이 없다. 저장할 값만 늘어난다. |

### Consequences
- 장점: 해금 타입을 추가할 때 조건 클래스 1개와 생성 함수 1줄만 더한다(R3). 조건마다 따로 테스트할 수 있다.
- 단점: 해금 타입 2개에 인터페이스와 클래스가 3개 생겨서 지금 규모에는 다소 무겁다. 나중에 선행 조건이 있는 퀘스트를 추가하게 되면 수령 이력 저장이 필요해진다.

---

## ADR-4. 일일 초기화는 서버 시간 제공자 + 순수 날짜 계산으로 판단한다

- 상태: 확정

### Decision
- `IServerTimeProvider`(Repository)가 서버 기준 현재 UTC 시각을 준다. 로그인 시 서버 시각과 기기 경과 시간(`Time.realtimeSinceStartup` 같은 단조 증가 시계)의 차이를 한 번 맞춰 두고 그 뒤로는 계산한다. 기기 시계를 바꿔도 영향이 없다(R26).
- `QuestDay`(Domain, 순수 C#)가 "서버 UTC 시각 + 기기 시간대 오프셋 → 날짜 키"와 "다음 자정까지 남은 시간"을 계산한다(R25, R38).
- `QuestManager`가 1초마다 날짜 키를 비교해, 저장된 마지막 초기화 날짜와 다르면 즉시 초기화하고 `OnDailyReset` 이벤트를 낸다(R27~R29). 받지 않은 보상은 그대로 버린다(R28).

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| 기기 시계를 그대로 사용 | `DateTime.Now`로 날짜 판단 | R26(기기 시간을 바꿔도 초기화되지 않음)을 지킬 수 없다. |
| 자정에 한 번 예약 | 다음 자정까지 남은 시간만큼 기다렸다가 초기화 | 앱이 일시정지되었다 돌아오면 예약 시각이 어긋날 수 있다. 어차피 타이머 표시(R38)를 위해 매초 계산이 필요하다. |

### Consequences
- 장점: 기기 시계 조작에 영향을 받지 않는다. 날짜 계산이 `UnityEngine` 없는 Domain 코드라 가짜 시계로 자정 경계를 바로 재현해 시험할 수 있다.
- 단점:
  - 서버 구현이 아직 없어서 당분간은 로컬 구현으로 돌아간다. 그 기간에는 R26이 실제로 보장되지 않는다.
  - 초기화 감시가 매초 돈다. 비용은 작지만 팝업을 닫아도 `QuestManager`의 감시는 계속된다.

---

## ADR-5. 수령은 UseCase가 흐름을, 서버가 판정을 맡는다

- 상태: 확정

### Decision
```
ClaimQuestRewardUseCase.ExecuteAsync(questId)
  1. QuestManager: 수령 가능인지 확인 → "대기 중" 표시(버튼 잠금, R21)
  2. IQuestRewardService.ClaimAsync(questId 목록, 오늘 날짜 키) → 서버가 날짜·상태 확인
  3-성공: QuestManager 수령 완료 처리 → CurrencyManager.Add(보상) → 해금 재검사 → 저장
  3-실패(날짜 지남): 초기화 처리 + "퀘스트가 초기화되었습니다" 결과 반환 (R30)
  3-실패(그 외): 수령 가능으로 되돌림 + "보상을 받지 못했습니다" 결과 반환 (R24)
```

- 수령 요청은 한 번에 하나만 진행한다. 단일 수령이든 모두 받기든 응답을 기다리는 동안에는 다른 수령 요청을 받지 않는다(R21).
- `ClaimAllQuestRewardsUseCase`는 수령 가능한 퀘스트 전부를 **요청 한 번**으로 보내고, 결과를 전부 반영하거나 전부 되돌린다(R22, R23).
- UseCase는 화면을 모른다. 성공/실패 종류와 받은 재화 합계(재화 종류별, R48)를 결과 값으로 돌려주고, 안내 문구와 연출은 Presentation이 고른다.

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| 클라이언트 먼저 지급 후 서버 동기화 | 누르는 즉시 재화 지급, 실패 시 회수 | R20("서버가 확인한 뒤에만 성공")과 어긋나고, 회수 시 재화·화면을 모두 되돌려야 한다. |
| 모두 받기를 퀘스트마다 따로 요청 | 수령 가능한 퀘스트 수만큼 요청 | 일부만 성공하는 경우가 생겨 R23(전부 성공 또는 전부 실패)을 지키기 어렵다. |

### Consequences
- 장점: 서버 응답 후에만 `CurrencyManager`에 반영하므로 실패 시 되돌릴 것이 퀘스트 상태 하나뿐이다. 가짜 서버로 성공·실패·자정 경계를 재현해 시험할 수 있다.
- 단점:
  - 서버 구현이 아직 없어서 당분간은 로컬 구현으로 돌아간다.
  - 서버는 수령 시 날짜와 상태만 확인하고, "정말 10번 탭했는지"는 클라이언트 보고를 믿는다. 진행도 조작은 막지 못한다. 스펙은 진행도 검증을 요구하지 않으므로 받아들인다.
  - 지금 재화는 로컬(`CurrencyManager` + 로컬 저장)인데 퀘스트 보상은 서버가 확인한다. 서버가 재화까지 관리하게 되면 "서버 응답의 재화 값으로 맞춘다"처럼 재화 쪽 구조도 바꿔야 한다. 이 ADR은 서버 성공 후 `CurrencyManager.Add`로 반영하는 데서 멈춘다.

---

## ADR-6. 화면은 Manager 이벤트를 구독하고, 표시 규칙은 Domain에서 가져온다

- 상태: 확정

### Decision
- `QuestManager` 이벤트: `OnQuestChanged`(진행도·상태 변경), `OnQuestCompleted`(완료 순간), `OnQuestUnlocked`, `OnDailyReset`, `OnClaimableCountChanged`
- `UI_QuestButton`: 수령 가능 수로 RedDot을 켜고 끈다(R33, R34). `OnQuestCompleted`가 같은 프레임 근처에 여러 번 오면 강조 연출을 한 번만 재생한다(R35, R36).
- `UI_QuestPopup`: 열 때만 `QuestOrder`(Domain의 정렬 규칙)로 정렬하고(R39), 열려 있는 동안은 아이템 자리를 유지한 채 표시만 갱신한다(R40). `OnDailyReset`이면 목록을 새로 그린다. 열려 있는 동안 `OnQuestUnlocked`가 오면 그 퀘스트를 목록 가장 위에 추가한다.
- `UI_QuestItem`: 이름 문구 틀(R43)과 목표 타입별 아이콘, 재화 아이콘(R44)은 화면에만 필요한 값이므로 UI 쪽 설정 에셋(목표 타입 → 문구 틀·아이콘)에 둔다.

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| 화면이 매 프레임 상태를 읽음 | 이벤트 없이 `Update`에서 퀘스트 상태를 확인 | 팝업이 닫혀 있어도 버튼이 계속 읽어야 하고, "완료 순간"(R35)을 알기 어렵다. |
| 상태가 바뀔 때마다 다시 정렬 | 변경 이벤트마다 목록 재정렬 | R40(열려 있는 동안 순서 유지)과 어긋나고, 연속으로 누를 때 잘못 누르기 쉽다. |
| 문구·아이콘을 `QuestSpec`에 둠 | 퀘스트마다 이름과 아이콘 지정 | 스펙이 목표 타입별 자동 문구로 정했다(R43). 수량만 바꾸고 이름을 안 고치는 실수가 생긴다. |

### Consequences
- 장점: `CurrencyManager`·`UpgradeManager`와 같은 이벤트 방식이라 익숙하다. 정렬 규칙이 Domain에 있어 Unity 없이 시험할 수 있다.
- 단점: 이벤트가 5종류라 구독과 해제를 빠뜨리기 쉽다. 강조 연출 방식(R35)과 수령 연출 중 재화 표시 가림(R47)은 스펙 미결 사항으로 남아 있다(이 구조에는 영향 없음).

---

## ADR-7. 저장은 `IQuestRepository` 뒤에 두고, 되돌리면 안 되는 변화만 즉시 저장한다

- 상태: 확정

### Decision
- `IQuestRepository`가 퀘스트별 진행도·상태, 해금된 퀘스트 ID 목록, 마지막 초기화 날짜 키를 저장/불러오기 한다.
- 지금은 `LocalCurrencyRepository`처럼 로컬 구현으로 시작하고, 서버가 붙으면 구현만 바꾼다.
- 진행도는 탭마다 저장하지 않고 `CurrencyManager`처럼 변경 표시 후 주기·일시정지·종료 시점에 저장한다.
- 수령·해금·초기화처럼 되돌리면 안 되는 변화는 즉시 저장한다.

### Alternatives
| 대안 | 내용 | 채택하지 않은 이유 |
|---|---|---|
| 탭마다 즉시 저장 | 진행도가 바뀔 때마다 저장 | 클리커는 탭이 매우 잦아서 저장 비용이 크다. |
| 종료 시에만 저장 | 앱 종료·일시정지 때만 저장 | 강제 종료나 충돌 시 수령·해금 같은 중요한 변화가 사라질 수 있다. |

### Consequences
- 장점: 저장 방식이 인터페이스 뒤에 있어 로컬에서 서버로 바꿀 때 구현만 교체한다. 가짜 저장소로 불러오기 규칙을 시험할 수 있다.
- 단점: 강제 종료 시 마지막 주기 이후의 진행도 일부가 사라질 수 있다. 저장 시점이 두 종류(주기 저장, 즉시 저장)라 어느 변화가 어느 쪽인지 지켜야 한다.
