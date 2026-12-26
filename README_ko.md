# SD Character Builder 유니티판

[English](README.md) | **한국어**

유니티에서 쓰는 무료 SD 캐릭터 제작 툴입니다. 파츠를 조합하고, 색과 체형을 바꾸고, 동작을 재생해 보고, 만든 캐릭터를 게임에 쓸 수 있습니다. [고도판](https://github.com/escon1004/sd-character-builder-godot)도 있습니다.

## 기능

- 머리 파츠 60개 이상, 콧수염과 턱수염 25개, 눈, 눈썹, 입, 홍조, 귀, 뿔, 날개, 꼬리
- 현대, 판타지, SF 의상과 모자, 헬멧, 장갑, 신발. 모자를 쓰면 머리카락이 안으로 정리됩니다
- 머리, 눈, 피부, 옷의 색 변경, 체형과 파츠 조절
- 무기와 도구 46개, 입혀서 볼 수 있는 동작 145개
- 긴 머리, 수염, 동물 귀, 꼬리는 움직일 때 흔들립니다
- 캐릭터 저장, 프리팹, 합친 프리팹, FBX, GLB 내보내기
- 에디터와 빌드한 게임에서 모두 동작합니다. 화면은 한국어, 영어, 중국어, 일본어를 지원합니다

## 필요한 것

- Unity 6000.5 이상 (6000.5.2f1에서 만들고 시험했습니다)
- URP를 쓰는 프로젝트. **Universal 3D** 템플릿으로 만들면 됩니다
- 컴퓨터에 설치된 [Git](https://git-scm.com)

Input System과 Unity UI는 자동으로 함께 설치됩니다.

## 설치

1. 유니티에서 **Window > Package Manager**를 열고 **+**를 누른 뒤 **Install package from git URL**을 고릅니다.
2. 아래 주소를 붙여 넣고 **Install**을 누릅니다. 약 140MB라 처음에는 몇 분 걸립니다.

```text
https://github.com/escon1004/sd-character-builder-unity.git
```

3. 목록에서 **SD Character Builder**를 고르고 **Samples** 탭에서 **Customizer** 옆의 **Import**를 누릅니다.
4. `Assets/Samples/SD Character Builder/<버전>/Customizer/Customizer.unity`를 열고 Play를 누릅니다.

업데이트할 때는 패키지를 고르고 **Update**를 누른 뒤 샘플을 다시 가져옵니다. 에셋 스토어 버전과는 같은 파일이 들어 있어 함께 설치하면 안 됩니다. 먼저 `Assets/CharacterBuilder`를 지우고, 그 안의 `Characters`에 저장한 프리팹은 따로 보관하세요.

게임에서 플레이어가 쓰게 하려면 Build Profiles의 씬 목록에 Customizer 씬을 넣습니다.

## 설명서

[설명서](Documentation~/Manual_ko.md): 화면, 저장과 내보내기, 스크립트에서 쓰기, 문제 해결

## 라이선스

[SD Character Builder Community License 1.1](LICENSE.md)([한국어 번역](LICENSE_ko.md))을 따릅니다. MIT나 GPL이 아닌 자체 라이선스입니다. 요약하면 다음과 같습니다.

- 만든 캐릭터와 내장 파츠는 출처 표기 없이 상업적으로 써도 됩니다.
- 툴을 게임 내 커스터마이즈 기능으로 넣어 유저에게 제공해도 됩니다. 상업적인 게임도 되고, 기능을 수정한 툴도 됩니다. 출처만 표기하면 되고 소스 코드는 공개하지 않아도 됩니다.
- 툴 자체를 파는 것은 안 됩니다. 기능이 바뀌어 원본 툴과 호환이 깨진 툴도 상업적으로 재배포할 수 없습니다. 원본 툴을 바탕으로 오픈소스 생태계가 만들어지기를 바라기 때문입니다.

이 요약이 아니라 라이선스 원문이 적용됩니다. Noto 글꼴은 SIL Open Font License 1.1을 따릅니다. [Third-Party Notices](Third-Party%20Notices.txt)를 참고하세요.
