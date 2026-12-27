# SD Character Builder for Unity

[English](README.md) | **한국어** | [中文](README_zh.md) | [日本語](README_ja.md)

Unity 6용 무료 SD(치비) 캐릭터 제작 툴입니다. 파츠를 섞고, 색을 바꾸고, 체형을 조절하고, 동작을 재생해 게임에 쓸 수 있습니다. [고도판](https://github.com/escon1004/sd-character-builder-godot)도 있습니다.

**[주소 하나로 설치하기](#설치)**

![](Documentation~/images/ko_1_hair.webp)

## 영상

https://github.com/user-attachments/assets/4a74d999-c7e1-43a3-81fc-a583f8a69865

## 기능

- 머리 파츠 79개, 콧수염과 턱수염 26개, 눈, 눈썹, 입, 홍조, 귀, 뿔, 날개, 꼬리
- 현대, 판타지, SF 의상과 모자, 장갑, 신발. 시대 의상 76벌(원시시대, 로마, 삼국지, 중세 유럽, 십자군, 사무라이, 닌자, 조선, 왕실). 포스트 아포칼립스 의상 15벌(사막 유목민, 신호 사냥꾼, 폐허 배달꾼, 고철 정비사, 무리의 두목 등). 모자를 쓰면 머리카락이 안으로 정리됩니다
- 머리카락, 눈, 피부, 옷의 색을 팔레트나 원하는 색으로 변경
- 체형, 목, 팔, 눈, 눈썹, 귀, 뿔, 머리카락, 날개, 꼬리 슬라이더. 옷이 체형을 따라갑니다. 근육도 넣을 수 있습니다
- 양손, 등, 허리에 다는 장비: 검, 창, 활부터 라이플, 빔 세이버까지 무기·도구·방패 49개. 위치, 각도, 크기를 조절할 수 있습니다
- 캐릭터가 움직이면 머리카락, 긴 수염, 동물 귀, 꼬리가 따라 흔들립니다
- 표정 7개, 동작 149개(생활과 작업 73개, 전투 76개). 꾸미기 화면에서 동작을 고르면 맞는 무기나 도구를 잠시 쥐여 주고, 전투 동작은 무기를 든 손에 맞춰 바뀝니다
- 버튼 하나로 좀비 만들기: 창백한 초록 피부, 풀린 눈, 찢어지고 때 묻은 옷(피는 없음), 좀비 동작 4개. 옷이 헤진 정도는 어떤 캐릭터든 슬라이더로 조절합니다
- 캐릭터 저장과 불러오기, 프리팹, 합친 프리팹, FBX, GLB 내보내기
- 한국어, 영어, 중국어, 일본어 화면
- 로우폴리, 단색 툰 스타일 또는 부드러운 피규어 느낌, 공용 뼈대 하나

## 스크린샷

| | |
|---|---|
| ![](Documentation~/images/ko_10_outfits.webp) | ![](Documentation~/images/ko_2_hats.webp) |
| ![](Documentation~/images/ko_3_eyes.webp) | ![](Documentation~/images/ko_4_ears.webp) |
| ![](Documentation~/images/ko_5_body.webp) | ![](Documentation~/images/ko_11_zombie.webp) |
| ![](Documentation~/images/ko_9_gear.webp) | ![](Documentation~/images/ko_7_combat.webp) |
| ![](Documentation~/images/ko_6_motions.webp) | ![](Documentation~/images/ko_8_save.webp) |

## 설치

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

## 게임에서 캐릭터 쓰기

**완성한 캐릭터.** 저장 화면에서 **프리팹으로 저장**이나 **합쳐서 프리팹으로 저장**을 누르거나 FBX, GLB로 내보냅니다. 프리팹은 `Assets/SD Character Builder/Characters`에, FBX와 GLB는 `Assets` 옆의 `Exports` 폴더에 저장됩니다. 모두 뼈대와 표정이 들어 있고 동작은 들어 있지 않습니다.

**코드로 만들기.** 빈 오브젝트에 `CharacterCustomizer`를 붙이고 **Catalog**에 패키지의 `ModuleCatalog`를 넣습니다. 파츠, 색, 동작의 id가 모두 그 안에 있습니다.

```csharp
using SDCharacterBuilder;
using UnityEngine;

public class CharacterExample : MonoBehaviour
{
    [SerializeField] CharacterCustomizer character;

    void Start()
    {
        Wear(SlotId.HairFront, "HairFront_17_Blunt");
        Wear(SlotId.Upper, "Modern_02_Hoodie_Upper");
        Wear(SlotId.Lower, "Modern_04_Jeans_Lower");
        Wear(SlotId.Shoes, "Shoes_01_Sneaker");
        character.SetColor(CharacterCustomizer.Hair, new Color32(140, 198, 232, 255));
        character.SetExpression("Smile");
        character.PlayMotion("Walk");
    }

    void Wear(SlotId slot, string id) =>
        character.Equip(slot, character.Catalog.Find(slot).modules.FindIndex(m => m.id == id));
}
```

**시선.** 눈동자는 모양을 그대로 유지한 채 상하좌우로 자유롭게 움직입니다. 꾸미기 화면에서는 눈 탭의 **눈동자 좌우**, **눈동자 위아래**이고, 코드로는 이렇게 씁니다.

```csharp
character.Look(new Vector2(1, 0.5f));      // x: 1 = 캐릭터의 왼쪽, y: 1 = 위, (0, 0) = 정면
```

**부드러운 느낌.** 위쪽의 **부드럽게** 버튼으로 툰 스타일과 부드러운 피규어 느낌을 바꿉니다. 코드에서는 `character.Vinyl = true`입니다. 합친 캐릭터는 합칠 때의 느낌을 그대로 가지므로, 먼저 바꾼 다음 합치세요. 저장한 캐릭터 파일에는 이 설정이 들어가지 않습니다.

**머리카락 흔들림.** 긴 머리, 옆머리, 묶은 머리, 긴 수염, 동물 귀, 꼬리가 몸의 움직임을 따라 흔들립니다. 합친 캐릭터와 프리팹에서도 그대로 됩니다. 짧은 머리와 올림머리는 흔들리지 않습니다. `HairSwing` 컴포넌트를 끄면 멈춥니다. 캐릭터를 먼 곳으로 순간 이동시킨 뒤에는 `GetComponent<HairSwing>().Settle()`을 부르면 바로 가라앉습니다.

**여러 명이 나오거나 모바일 게임이라면.** 합친 캐릭터는 모습은 같지만 메시 하나라서 그리기 횟수가 훨씬 적습니다.

```csharp
MergedCharacter merged = CharacterMerger.Merge(character);
character.gameObject.SetActive(false);
merged.SetExpression("Smile");
```

합친 캐릭터의 파츠, 색, 슬라이더는 바꿀 수 없습니다. 바꾸려면 원본 캐릭터를 고친 뒤 다시 합치세요.

자세한 내용은 [설명서](Documentation~/Manual_ko.md)에 있습니다.

## 필요한 환경

- Unity 6000.5 이상. Windows의 6000.5.2f1에서 만들고 시험했습니다. 다른 버전과 운영체제에서는 시험하지 않았습니다
- URP를 쓰는 프로젝트. **Universal 3D** 템플릿으로 만들면 됩니다

Input System과 Unity UI는 자동으로 함께 설치됩니다.

## 폴더

- `Scripts`, `Editor`, `Shaders`: 툴 본체
- `Modules`, `Textures`, `Thumbnails`, `Animations`: 파츠와 그림, 동작
- `Samples~/Customizer`: 꾸미기 씬. Package Manager에서 가져옵니다
- `Documentation~`: 설명서와 그림

## 라이선스

[SD Character Builder Community License 1.1](LICENSE.md)([한국어 번역](LICENSE_ko.md))을 따릅니다. MIT나 GPL이 아닌 자체 라이선스입니다. 요약하면 다음과 같습니다.

- 만든 캐릭터와 내장 파츠는 출처 표기 없이 상업적으로 써도 됩니다.
- 툴을 게임 내 커스터마이즈 기능으로 넣어 유저에게 제공하는 것은 아무 문제가 없습니다. 상업적인 게임도 되고, 기능을 수정한 툴도 됩니다. 출처만 표기하면 되고 소스 코드는 공개하지 않아도 됩니다.
- 툴 자체를 파는 것은 안 됩니다. 수정한 툴, 곧 어떤 식으로든 기능이 바뀌어 원본 툴과 호환이 깨진 툴도 상업적으로 재배포할 수 없습니다. 원본 툴을 바탕으로 오픈소스 생태계가 만들어지기를 바라기 때문입니다.

기능 추가 제안이나 버그 수정은 [PR(Pull Request)](https://github.com/escon1004/sd-character-builder-unity/pulls)로 받습니다.

이 요약이 아니라 라이선스 원문이 적용됩니다. Noto 글꼴은 SIL Open Font License 1.1을 따릅니다. [Third-Party Notices](Third-Party%20Notices.txt)를 참고하세요.
