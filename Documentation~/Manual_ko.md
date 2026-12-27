# SD Character Builder 설명서

부품을 갈아 끼워 SD 캐릭터를 만들고, 색과 체형을 바꾼 뒤 프리팹, FBX, GLB로 저장합니다. 유니티 에디터와 빌드한 게임에서 모두 쓸 수 있습니다.

## 1. 필요한 것

- Unity 6000.5 이상 (6000.5.2f1에서 제작)
- Universal Render Pipeline (`com.unity.render-pipelines.universal`)
- Input System (`com.unity.inputsystem`)
- Unity UI (`com.unity.ugui`)

## 2. 설치

컴퓨터에 [Git](https://git-scm.com)이 설치되어 있어야 합니다.

1. 유니티에서 **Window > Package Manager**를 열고 **+**를 누른 뒤 **Install package from git URL**을 고릅니다.
2. 아래 주소를 붙여 넣고 **Install**을 누릅니다. 약 140MB라 처음에는 몇 분 걸립니다.

```text
https://github.com/escon1004/sd-character-builder-unity.git
```

3. 목록에서 **SD Character Builder**를 고르고 **Samples** 탭에서 **Customizer** 옆의 **Import**를 누릅니다.
4. `Assets/Samples/SD Character Builder/<버전>/Customizer/Customizer.unity`를 열고 Play를 누릅니다.

업데이트할 때는 패키지를 고르고 **Update**를 누른 뒤 샘플을 다시 가져옵니다. 게임에서 플레이어가 쓰게 하려면 Build Profiles의 씬 목록에 Customizer 씬을 넣습니다.

에셋 스토어 버전과는 같은 파일이 들어 있어 함께 설치하면 안 됩니다. 먼저 `Assets/CharacterBuilder`를 지우고, 그 안의 `Characters`에 저장한 프리팹은 따로 보관하세요.

### AI에게 설치 맡기기

Claude Code, Codex(GPT), Gemini CLI처럼 파일을 다룰 수 있는 AI 코딩 도구에서 자신의 유니티 프로젝트를 열고 아래 글을 붙여 넣으세요.

```text
이 유니티 프로젝트에 SD Character Builder를 넣어 줘: https://github.com/escon1004/sd-character-builder-unity

1. 저장소의 README_ko.md, LICENSE_ko.md, "Third-Party Notices.txt"를 읽어. 스크립트에 위험한 부분이 없는지, 내 프로젝트와 충돌하지 않는지 검사해. 유니티 버전(6000.5 이상), URP, Input System, Assets/CharacterBuilder에 이전 버전이 있는지 확인해. 무엇이든 바꾸기 전에 결과를 먼저 알려 줘.
2. 내가 동의하면 Packages/manifest.json의 dependencies에 "com.bluestargames.sdcharacterbuilder": "https://github.com/escon1004/sd-character-builder-unity.git"을 추가해. 내 다른 파일과 설정은 묻지 않고 바꾸지 마.
3. 유니티가 패키지를 가져오게 한 뒤 Customizer 샘플을 가져와. Customizer 씬을 열고 Play를 눌러 오류가 없는지 확인해. 에디터를 직접 다룰 수 없으면 내가 무엇을 누르고 무엇을 보면 되는지 알려 줘.
4. 무엇을 추가했는지와 라이선스에서 내가 지켜야 할 것을 알려 줘. 그다음 캐릭터만 만들지, 게임 내 커스터마이즈 기능으로 넣을지 물어봐.
```

프로젝트 폴더를 열 수 없는 채팅창에서는 할 수 없습니다.

## 3. 캐릭터 꾸미기 화면

### 캐릭터 주변

| 조작 | 하는 일 |
|---|---|
| 캐릭터를 드래그 | 캐릭터를 돌립니다 |
| 마우스 휠 | 확대하고 축소합니다 |
| 여자 / 남자 | 몸을 바꿉니다. 남자용이 있는 부품은 함께 바뀌고 색과 조절값은 그대로입니다 |
| 폴리곤 | 지금 그려지는 삼각형 수입니다. 옷에 가려 숨긴 피부는 세지 않습니다 |
| 전신 / 얼굴 | 카메라를 옮깁니다 |
| 부드럽게 | 납작한 만화 그늘과 부드러운 피규어 질감을 바꿉니다. 합쳐서 저장한 프리팹에도 그대로 남습니다. 캐릭터 저장 파일에는 들어가지 않습니다 |
| 언어 버튼 | 한국어, 영어, 중국어(간체), 일본어. 고른 언어를 기억합니다 |
| 아래쪽 버튼 | 표정: 기본, 웃음, 말하기, 슬픔, 눈 감기, > <, 놀람 |

### 부품

| 묶음 | 탭 |
|---|---|
| 머리 | 헤어, 눈, 눈썹, 입, 홍조, 수염(콧수염과 턱수염), 귀, 뿔 |
| 바디 | 몸, 날개, 꼬리 |
| 의상 | 모자, 상의, 하의, 장갑, 신발, 기본(기본 의상). 현대, 판타지, SF, 시대 의상 76벌(원시시대, 로마, 삼국지, 중세 유럽, 십자군, 사무라이, 닌자, 조선, 왕실), 포스트 아포칼립스 의상 15벌 |
| 장비 | 왼손, 오른손, 등, 허리: 검·대검·카타나·도끼·망치·창·언월도·낫·지팡이·활·석궁·방패·총·광선 무기·수류탄과 작업 도구 등 49종. 위치, 각도, 크기 조절 가능 |
| 동작 | 일상(이동, 쉬기, 인사와 감정, 춤, 작업)과 전투(무기별): 캐릭터에 재생해 볼 수 있는 동작 149개. 무기나 도구가 필요한 동작은 재생하는 동안 손에 쥐여 줍니다 |

- 그림을 누르면 입고, **없음**을 누르면 벗습니다.
- 헤어는 앞머리, 옆머리, 뒷머리, 묶은 머리, 잔머리, 바탕 머리를 겹쳐서 만듭니다.
- 귀 길이나 눈 각도처럼 조절할 수 있는 부품은 그림 아래에 슬라이더가 나옵니다. **조절 되돌리기**를 누르면 처음 값으로 돌아갑니다.
- 색은 줄에서 고르거나, **직접**을 눌러 색상, 진하기, 밝기를 맞추거나, 색 코드를 입력합니다. **원래**를 누르면 처음 색으로 돌아갑니다.
- 콧수염과 턱수염은 따로 고르고 섞어 쓸 수 있습니다. 위치, 가로와 세로 크기, 두께를 각각 조절하고 색도 따로 바꿉니다. 색을 고르기 전에는 머리색을 따라갑니다. **랜덤**에서는 남자에게만 붙습니다.
- 모자를 쓰면 자리가 없는 부품은 숨겨집니다. 모자를 벗으면 다시 나옵니다.
- 동작을 누르면 재생되고, **정지**를 누르면 다시 가만히 섭니다. 확인용이라 FBX, GLB, 프리팹에는 동작이 들어가지 않습니다. 클립은 `Packages/com.bluestargames.sdcharacterbuilder/Animations`에 있는 휴머노이드 클립이며, 직접 만든 Animator에서 쓸 수 있습니다.
- **몸** 탭에서 체형(어깨, 가슴, 허리, 골반, 발목, 근육량), 목 길이, 팔 위치를 바꿉니다. 옷도 체형을 따라갑니다.
- **몸** 탭의 **좀비로 만들기**를 누르면 창백한 피부, 풀린 눈, 찢어진 옷이 되고, **원래대로**를 누르면 돌아옵니다. **헤진 정도**(몸, 상의, 하의 탭)는 어떤 캐릭터의 옷이든 찢고 더럽힙니다. 구멍은 셰이더 효과라서 프리팹에는 남지만 FBX와 GLB에는 멀쩡한 옷이 들어갑니다.

### 부품 아래 버튼

- **랜덤**: 캐릭터를 무작위로 만듭니다.
- **처음으로**: 기본 부품과 색으로 돌아갑니다. 성별은 그대로입니다.
- **저장**: 저장 화면을 엽니다.

## 4. 저장과 내보내기

**저장**을 누르고 캐릭터 이름을 적은 뒤 고릅니다.

| 버튼 | 결과 | 위치 |
|---|---|---|
| 저장하기 / 덮어쓰기 | 다시 불러와 고칠 수 있는 캐릭터 | `Application.persistentDataPath`의 `Characters` |
| 프리팹으로 저장 (에디터 전용) | 전용 머티리얼이 딸린 프리팹 | `Assets/SD Character Builder/Characters/<이름>/` |
| 합쳐서 프리팹으로 저장 (에디터 전용) | 캐릭터가 많이 나오는 게임용 가벼운 프리팹. 부품이 메시 하나로 합쳐집니다 | 같은 폴더의 `<이름>_Merged.prefab` |
| FBX로 내보내기 | FBX와 같은 폴더의 텍스처 | `Exports/<이름>/` |
| GLB로 내보내기 | 텍스처가 들어 있는 GLB 하나 | `Exports/<이름>/` |

- `Exports` 폴더는 에디터에서는 `Assets` 옆에, 빌드에서는 `Application.persistentDataPath` 안에 생깁니다.
- **내보낸 폴더 열기**를 누르면 내보낸 파일이 보입니다.
- 같은 이름으로 다시 내보내면 이전 파일을 덮어씁니다.
- FBX와 GLB에는 뼈대, 스킨 웨이트, 표정이 들어 있습니다. 자세는 T포즈이고 단위는 미터입니다.
- 저장한 프리팹은 완성된 캐릭터라 부품을 갈아 끼울 수 없습니다. 나중에 고치려면 **저장하기**도 눌러 두세요.
- 합친 프리팹은 모습은 같고 그리는 횟수(드로우 콜)가 훨씬 적어서 특히 휴대폰에서 유리합니다. 뼈대와 표정은 그대로 쓸 수 있고, 색은 바꿀 수 없습니다. 손과 등에 든 장비는 따로 남습니다.
- 툰 음영은 유니티 셰이더의 기능입니다. 다른 프로그램에서는 색은 같고 음영은 그 프로그램 방식으로 보입니다.

**저장한 캐릭터**에서 그림을 누르면 불러옵니다. **삭제**는 한 번 더 확인한 뒤 지웁니다.

## 5. 스크립트에서 쓰기

빈 오브젝트에 `CharacterCustomizer`를 붙이고 **Catalog**에 `Packages/com.bluestargames.sdcharacterbuilder/ModuleCatalog.asset`을 넣습니다. 씬이 시작되면 기본 캐릭터가 만들어집니다.

```csharp
using SDCharacterBuilder;
using SDCharacterBuilder.Export;
using UnityEngine;

public class CharacterExample : MonoBehaviour
{
    [SerializeField] CharacterCustomizer character;

    void Start()
    {
        character.Male = false;
        character.Equip(SlotId.Hat, 0);      // 첫 번째 모자, -1이면 벗기
        character.SetColor(CharacterCustomizer.Hair, Color.red);
        character.SetExpression("Smile");    // ""이면 기본 표정

        character.ToPreset().Save("Hero", null);
        character.Apply(CharacterPreset.Load("Hero"));

        string path = CharacterExport.Glb(character, "Hero");
        Debug.Log(path);
    }
}
```

| 이름 | 쓰임 |
|---|---|
| `Equip(slot, index)`, `GetEquipped(slot)` | 부품 입히기, 입은 부품 확인 |
| `Catalog.Find(slot).modules` | 자리마다 있는 부품 목록 |
| `SetColor`, `ClearColor`, `ChannelsOf(slot)` | 색 바꾸기와 부품이 쓰는 색 목록 |
| `SetBody(key, value)` | 체형, -1에서 1. 키: `Body_Shoulders`, `Body_Chest`, `Body_Waist`, `Body_Hips`, `Body_Ankles`. `Body_Muscle`은 0에서 1 |
| `Neck`, `ArmsDown` | 0에서 1 |
| `SetExpression(name)` | `""`, `Smile`, `Talk`, `Sad`, `Blink`, `><`, `O_O` |
| `Look(direction)` | 눈동자 움직이기: x는 -1에서 1로 캐릭터의 오른쪽에서 왼쪽, y는 -1에서 1로 아래에서 위. 매 프레임 불러도 되고, 합친 캐릭터에서도 됩니다 |
| `MakeZombie()`, `MakeZombie(false)` | 좀비로 만들기, 원래대로 |
| `Worn` | 옷이 헤진 정도, 0에서 1 |
| `PlayMotion(id)`, `StandStill()` | `Walk`, `Dance_01` 같은 동작 재생과 정지. id는 `Catalog.motions`에 있습니다 |
| `Randomize()`, `ResetAll()` | 화면의 버튼과 같습니다 |
| `TriangleCount` | 지금 그려지는 삼각형 수 |
| `Changed` | 바뀐 뒤 불리는 이벤트 |

게임 안에서 유저가 캐릭터를 꾸민다면, 꾸미기가 끝난 뒤 실행 중에 합칠 수 있습니다.

```csharp
MergedCharacter light = CharacterMerger.Merge(character);   // 같은 자리에 새 오브젝트로 생깁니다
character.gameObject.SetActive(false);
light.SetExpression("Smile");
```

다시 갈아입히려면 합친 캐릭터를 지우고 원래 캐릭터를 켜서 바꾼 뒤 새로 합칩니다. 합치는 데 시간이 조금 걸리니 매 프레임이 아니라 꾸미기가 끝났을 때 한 번만 하세요.

### 머리카락 흔들림

긴 머리, 옆머리, 묶은 머리, 리본, 긴 수염, 동물 귀, 꼬리는 캐릭터가 움직이면 따라 흔들립니다. 앞머리는 조금만 흔들리고, 짧은 머리와 올림머리는 흔들리지 않습니다. 합친 캐릭터와 저장한 프리팹에서도 그대로 됩니다.
캐릭터에 붙은 `HairSwing` 컴포넌트가 하는 일이라서, 끄면 멈춥니다. 캐릭터를 먼 곳으로 순간 이동시킨 뒤에는 `GetComponent<HairSwing>().Settle()`을 부르면 바로 가라앉습니다.

## 6. 문제 해결

| 문제 | 해결 |
|---|---|
| 전부 분홍색으로 보임 | URP가 꺼져 있습니다. Project Settings > Graphics에서 URP 에셋을 지정합니다 |
| 버튼이 눌리지 않음 | Project Settings > Player의 Active Input Handling을 Input System Package 또는 Both로 바꿉니다 |
| "프리팹으로 저장"이 없음 | 에디터에서만 나오고 빌드에는 없습니다 |
| "모자를 쓴 동안 숨김"이라고 나옴 | 모자를 벗거나 다른 모자를 고릅니다 |

## 7. 라이선스

[SD Character Builder Community License 1.1](../LICENSE.md)([한국어 번역](../LICENSE_ko.md))을 따릅니다. MIT나 GPL이 아닌 자체 라이선스입니다. 요약하면 다음과 같습니다.

- 만든 캐릭터와 내장 파츠는 출처 표기 없이 상업적으로 써도 됩니다.
- 툴을 게임 내 커스터마이즈 기능으로 넣어 유저에게 제공하는 것은 아무 문제가 없습니다. 상업적인 게임도 되고, 기능을 수정한 툴도 됩니다. 출처만 표기하면 되고 소스 코드는 공개하지 않아도 됩니다.
- 툴 자체를 파는 것은 안 됩니다. 수정한 툴, 곧 어떤 식으로든 기능이 바뀌어 원본 툴과 호환이 깨진 툴도 상업적으로 재배포할 수 없습니다. 원본 툴을 바탕으로 오픈소스 생태계가 만들어지기를 바라기 때문입니다.

기능 추가 제안이나 버그 수정은 [PR(Pull Request)](https://github.com/escon1004/sd-character-builder-unity/pulls)로 받습니다.

이 요약이 아니라 라이선스 원문이 적용됩니다. Noto 글꼴은 SIL Open Font License 1.1을 따릅니다. [Third-Party Notices](../Third-Party%20Notices.txt)를 참고하세요.
