# SD Character Builder for Unity

**English** | [한국어](README_ko.md) | [中文](README_zh.md) | [日本語](README_ja.md)

A free chibi (super deformed) character maker for Unity 6. Mix parts, change colors, adjust the body, play motions, and use the character in your game. There is also a [Godot version](https://github.com/escon1004/sd-character-builder-godot).

**[Install with one address](#install)**

![](Documentation~/images/en_1_hair.webp)

## Video

https://github.com/user-attachments/assets/4a74d999-c7e1-43a3-81fc-a583f8a69865

## Features

- 79 hair parts and 26 moustaches and beards, plus eyes, eyebrows, mouths, blush, ears, horns, wings and tails
- Modern, fantasy and sci-fi outfits with hats, gloves and shoes, and 76 period outfits: Stone Age, Rome, Three Kingdoms China, medieval Europe, Crusades, samurai, ninja, Joseon Korea and royalty. 15 post-apocalyptic outfits: desert nomads, signal hunters, ruins couriers, scrap mechanics, gang bosses and more. Hair is tucked in under hats
- Change the colors of hair, eyes, skin and clothes, with a palette or your own color
- Sliders for body shape, neck, arms, eyes, eyebrows, ears, horns, hair, wings and tails. Clothes follow the body. Muscles can be added
- Gear for both hands, the back and the waist: 49 weapons, tools and shields from swords, spears and bows to rifles and beam sabers, with sliders for place, angle and size
- Hair, long beards, animal ears and tails swing when the character moves
- 7 expressions and 149 motions: 73 for everyday life and work, 76 for fights. In the customizer a motion lends the character its weapon or tool, and fight motions follow the hand that holds the weapon
- One button turns any character into a zombie: pale green skin, dead eyes, torn and dirty clothes (no blood), with four zombie motions. A slider wears out the clothes of any character
- Save and load characters, and export them as prefab, merged prefab, FBX or GLB
- Screen in English, Korean, Chinese and Japanese
- Low poly, flat color toon look or a soft vinyl figure look, one shared skeleton

## Screenshots

| | |
|---|---|
| ![](Documentation~/images/en_10_outfits.webp) | ![](Documentation~/images/en_2_hats.webp) |
| ![](Documentation~/images/en_3_eyes.webp) | ![](Documentation~/images/en_4_ears.webp) |
| ![](Documentation~/images/en_5_body.webp) | ![](Documentation~/images/en_11_zombie.webp) |
| ![](Documentation~/images/en_9_gear.webp) | ![](Documentation~/images/en_7_combat.webp) |
| ![](Documentation~/images/en_6_motions.webp) | ![](Documentation~/images/en_8_save.webp) |

## Install

You need [Git](https://git-scm.com) on your computer.

1. In Unity open **Window > Package Manager**, press **+** and choose **Install package from git URL**.
2. Paste this address and press **Install**. The package is about 140 MB, so the first time takes a few minutes.

```text
https://github.com/escon1004/sd-character-builder-unity.git
```

3. Select **SD Character Builder** in the list, open the **Samples** tab and press **Import** next to **Customizer**.
4. Open `Assets/Samples/SD Character Builder/<version>/Customizer/Customizer.unity` and press Play.

To update, select the package, press **Update** and import the sample again. To let players use it in your game, add the Customizer scene to the scene list in Build Profiles.

Do not install it next to the Asset Store version, because both contain the same files. Remove `Assets/CharacterBuilder` first, and keep a copy of the prefabs you saved in its `Characters` folder.

### Let your AI install it

Open your Unity project in an AI coding tool that can work with your files, such as Claude Code, Codex (GPT) or Gemini CLI, and paste this:

```text
Add SD Character Builder to this Unity project: https://github.com/escon1004/sd-character-builder-unity

1. Read README.md, LICENSE.md and "Third-Party Notices.txt" in that repository. Check its scripts for anything unsafe and for conflicts with my project: Unity version (6000.5 or newer), Universal Render Pipeline, Input System, and an older copy in Assets/CharacterBuilder. Tell me what you find before you change anything.
2. After I agree, add "com.bluestargames.sdcharacterbuilder": "https://github.com/escon1004/sd-character-builder-unity.git" to the dependencies in Packages/manifest.json. Do not change my other files or settings without asking.
3. Let Unity import the package, then import its Customizer sample. Open the Customizer scene, press Play and check that there are no errors. If you cannot control the editor, tell me what to press and what to look for.
4. Tell me what you added and what the license asks of me, then ask how I want to use it: only to make characters, or as a customization feature in my game.
```

A chat window that cannot open your project folder is not enough for this.

## Use a character in your game

**A finished character.** On the Save page choose **Save as prefab** or **Save as merged prefab**, or export as FBX or GLB. Prefabs are saved in `Assets/SD Character Builder/Characters`, FBX and GLB files in the `Exports` folder next to `Assets`. FBX, GLB and prefabs contain the skeleton and the expressions, but no motions.

**From code.** Add the `CharacterCustomizer` component to an empty object and set **Catalog** to `ModuleCatalog` in the package. The ids of all parts, colors and motions are in it.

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

**Where the eyes look.** The irises move freely; their shape stays the same. In the customizer it is **Look sideways** and **Look up/down** under Eyes, in code:

```csharp
character.Look(new Vector2(1, 0.5f));      // x: 1 = to the left of the character, y: 1 = up; (0, 0) = straight ahead
```

**Soft look.** The **Soft look** button at the top switches between the toon look and a soft vinyl figure; in code it is `character.Vinyl = true`. Merge after switching: a merged copy keeps the look it was made with. Saved character files do not store the look.

**Swinging hair.** Long hair, side locks, ponytails, long beards, animal ears and tails follow the movements of the body, also on merged characters and prefabs. Short hair and buns stay still. Switch off the `HairSwing` component to stop it. After moving a character somewhere else at once, call `GetComponent<HairSwing>().Settle()` so that the hair hangs still.

**Many characters on screen, or on phones.** A merged character looks the same but is one mesh and takes far fewer draw calls:

```csharp
MergedCharacter merged = CharacterMerger.Merge(character);
character.gameObject.SetActive(false);
merged.SetExpression("Smile");
```

Its parts, colors and sliders can no longer be changed. To change them, use the original character and merge again.

More in the [manual](Documentation~/Manual.md).

## Requirements

- Unity 6000.5 or newer. Made and tested with 6000.5.2f1 on Windows; other versions and systems are not tested
- A project that uses the Universal Render Pipeline, such as one made with the **Universal 3D** template

Input System and Unity UI are added on their own.

## Folders

- `Scripts`, `Editor`, `Shaders`: the tool
- `Modules`, `Textures`, `Thumbnails`, `Animations`: parts, their pictures and motions
- `Samples~/Customizer`: the customizer scene, imported from the Package Manager
- `Documentation~`: manual and pictures

## License

[SD Character Builder Community License 1.1](LICENSE.md). This is a custom license, not MIT or GPL. In short:

- You may use the characters you make and the built-in parts commercially, without credit.
- You may put the tool in your game as a character customization feature and offer it to your players, also in commercial games and also with changed features. Just give credit; you do not have to publish your source code.
- The tool itself is not for sale. A modified tool, meaning one whose features were changed so that it is no longer compatible with the original tool, may not be redistributed commercially either. We want an open source ecosystem to grow around the original tool.

Ideas for new features and bug fixes are welcome as [pull requests](https://github.com/escon1004/sd-character-builder-unity/pulls).

The text of the license applies, not this summary. The Noto fonts are under the SIL Open Font License 1.1, see [Third-Party Notices](Third-Party%20Notices.txt).
