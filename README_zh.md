# SD Character Builder for Unity

[English](README.md) | [한국어](README_ko.md) | **中文** | [日本語](README_ja.md)

适用于 Unity 6 的免费 Q 版(SD)角色制作工具。可以组合部件、更换颜色、调整体型、播放动作，并在游戏中使用角色。另有 [Godot 版](https://github.com/escon1004/sd-character-builder-godot)。

**[用一个地址安装](#安装)**

![](Documentation~/images/zh_1_hair.webp)

## 视频

https://github.com/user-attachments/assets/4a74d999-c7e1-43a3-81fc-a583f8a69865

## 功能

- 79 种头发部件和 26 种胡须，以及眼睛、眉毛、嘴、腮红、耳朵、角、翅膀和尾巴
- 现代、奇幻和科幻服装，以及帽子、手套和鞋子。另有 76 套历史服装：原始时代、罗马、三国、中世纪欧洲、十字军、武士、忍者、朝鲜王朝和王室。还有 15 套末日废土服装：沙漠游牧民、信号猎人、废墟快递员、废铁机械师、帮派头目等。戴帽时头发会自动收进帽内
- 用调色板或自定义颜色更改头发、眼睛、皮肤和服装的颜色
- 可用滑块调整体型、脖子、手臂、眼睛、眉毛、耳朵、角、头发、翅膀和尾巴。服装会随体型变化。还可以添加肌肉线条
- 可装备在双手、背部和腰部的 49 种武器、工具和盾牌，从剑、长枪、弓到步枪和光束军刀，可调整位置、角度和大小
- 角色移动时，头发、动物耳朵和尾巴会随之摆动
- 7 种表情和 149 种动作（日常和工作 73 种，战斗 76 种）。在自定义界面选择动作时，角色会临时拿起对应的武器或工具；战斗动作会随持武器的手变化
- 一键把任何角色变成僵尸：苍白的绿色皮肤、呆滞的眼睛、破烂弄脏的衣服（没有血），并附带 4 种僵尸动作。衣服的破旧程度可用滑块调整，适用于任何角色
- 保存和读取角色，导出为预制体、合并预制体、FBX 或 GLB
- 界面支持中文、英语、韩语和日语
- 低多边形、纯色卡通风格或柔和的手办质感，共用一套骨骼

## 截图

| | |
|---|---|
| ![](Documentation~/images/zh_10_outfits.webp) | ![](Documentation~/images/zh_2_hats.webp) |
| ![](Documentation~/images/zh_3_eyes.webp) | ![](Documentation~/images/zh_4_ears.webp) |
| ![](Documentation~/images/zh_5_body.webp) | ![](Documentation~/images/zh_11_zombie.webp) |
| ![](Documentation~/images/zh_9_gear.webp) | ![](Documentation~/images/zh_7_combat.webp) |
| ![](Documentation~/images/zh_6_motions.webp) | ![](Documentation~/images/zh_8_save.webp) |

## 安装

电脑上需要先安装 [Git](https://git-scm.com)。

1. 在 Unity 中打开 **Window > Package Manager**，点击 **+**，选择 **Install package from git URL**。
2. 粘贴以下地址并点击 **Install**。包约 140 MB，首次安装需要几分钟。

```text
https://github.com/escon1004/sd-character-builder-unity.git
```

3. 在列表中选择 **SD Character Builder**，打开 **Samples** 选项卡，点击 **Customizer** 旁的 **Import**。
4. 打开 `Assets/Samples/SD Character Builder/<版本>/Customizer/Customizer.unity`，点击 Play。

更新时，选择该包并点击 **Update**，然后重新导入示例。要让玩家在游戏中使用，请把 Customizer 场景加入 Build Profiles 的场景列表。

请勿与 Asset Store 版同时安装，因为两者包含相同的文件。请先删除 `Assets/CharacterBuilder`，并另行保留其中 `Characters` 文件夹里保存的预制体。

### 让 AI 来安装

请在能够处理文件的 AI 编程工具(如 Claude Code、Codex(GPT)或 Gemini CLI)中打开您的 Unity 项目，然后粘贴以下内容：

```text
请把 SD Character Builder 添加到这个 Unity 项目中：https://github.com/escon1004/sd-character-builder-unity

1. 阅读该仓库的 README_zh.md、LICENSE.md 和 "Third-Party Notices.txt"。检查脚本是否有不安全的内容，以及是否与我的项目冲突：Unity 版本(6000.5 或更高)、URP、Input System，以及 Assets/CharacterBuilder 中是否已有旧版本。在做任何更改之前，先告诉我检查结果。
2. 我同意后，在 Packages/manifest.json 的 dependencies 中加入 "com.bluestargames.sdcharacterbuilder": "https://github.com/escon1004/sd-character-builder-unity.git"。未经询问不要更改我的其他文件和设置。
3. 让 Unity 导入该包，然后导入 Customizer 示例。打开 Customizer 场景，点击 Play，确认没有错误。如果无法直接操作编辑器，请告诉我该点击什么、该看什么。
4. 告诉我添加了什么，以及许可证要求我遵守什么。然后问我想怎么用：只制作角色，还是作为游戏内的自定义功能。
```

无法打开项目文件夹的聊天窗口不能完成这项工作。

## 在游戏中使用角色

**完成的角色。** 在保存页面选择保存为预制体或合并预制体，或导出为 FBX、GLB。预制体保存在 `Assets/SD Character Builder/Characters`，FBX 和 GLB 保存在 `Assets` 旁的 `Exports` 文件夹。它们都包含骨骼和表情，不含动作。

**用代码创建。** 给空物体添加 `CharacterCustomizer` 组件，并把 **Catalog** 设为包中的 `ModuleCatalog`。所有部件、颜色和动作的 id 都在其中。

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

**视线。** 瞳孔可以上下左右自由移动，形状保持不变。在自定义界面中是眼睛页的 **视线左右** 和 **视线上下**，代码如下：

```csharp
character.Look(new Vector2(1, 0.5f));      // x：1 = 角色的左侧，y：1 = 上，(0, 0) = 正前方
```

**柔和质感。** 用上方的 **柔和质感** 按钮在卡通风格和柔和的手办质感之间切换，代码中为 `character.Vinyl = true`。合并后的角色保持合并时的外观，请先切换再合并。保存的角色文件不包含此设置。

**头发摆动。** 长发、侧发、扎起的头发、长胡须、动物耳朵和尾巴会随身体动作摆动，合并后的角色和预制体也一样。短发和丸子头不会摆动。关闭 `HairSwing` 组件即可停止。把角色瞬间移动到别处后，调用 `GetComponent<HairSwing>().Settle()` 可让头发立即静止。

**多个角色同屏或手机游戏。** 合并后的角色外观相同，但只有一个网格，绘制次数少得多：

```csharp
MergedCharacter merged = CharacterMerger.Merge(character);
character.gameObject.SetActive(false);
merged.SetExpression("Smile");
```

合并后不能再更改部件、颜色和滑块。需要更改时，请修改原角色后重新合并。

更多内容请参阅[手册(英文)](Documentation~/Manual.md)。

## 运行环境

- Unity 6000.5 或更高版本。在 Windows 上使用 6000.5.2f1 制作并测试，其他版本和系统未经测试
- 使用 URP 的项目，例如用 **Universal 3D** 模板创建的项目

Input System 和 Unity UI 会自动安装。

## 文件夹

- `Scripts`、`Editor`、`Shaders`：工具本体
- `Modules`、`Textures`、`Thumbnails`、`Animations`：部件及其图片、动作
- `Samples~/Customizer`：自定义场景，从 Package Manager 导入
- `Documentation~`：手册和图片

## 许可证

采用 [SD Character Builder Community License 1.1](LICENSE.md)。这是自定义许可证，不是 MIT 或 GPL。概要如下：

- 您制作的角色和内置部件可用于商业用途，无需署名。
- 可以把工具作为角色自定义功能放进游戏并提供给玩家，商业游戏和修改了功能的工具也可以。只需署名，无需公开源代码。
- 工具本身不得出售。修改版工具，即功能发生任何变化而不再与原版兼容的工具，也不得进行商业再分发。这是因为我们希望围绕原版工具形成开源生态。

欢迎通过 [Pull Request](https://github.com/escon1004/sd-character-builder-unity/pulls) 提交新功能建议和错误修复。

以许可证原文为准，而非此概要。Noto 字体采用 SIL Open Font License 1.1，参见 [Third-Party Notices](Third-Party%20Notices.txt)。
