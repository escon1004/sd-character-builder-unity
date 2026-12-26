# SD Character Builder for Unity

**English** | [한국어](README_ko.md)

A free chibi (super deformed) character maker for Unity. Mix parts, change colors, adjust the body, play motions, and use the character in your game. There is also a [Godot version](https://github.com/escon1004/sd-character-builder-godot).

## Features

- Over 60 hair parts and 25 mustaches and beards, plus eyes, eyebrows, mouths, blush, ears, horns, wings and tails
- Modern, fantasy and sci-fi outfits with hats, helmets, gloves and shoes. Hair is tucked in under hats
- Colors of hair, eyes, skin and clothes, and sliders for the body and many parts
- 46 weapons and tools, and 145 motions to try on
- Long hair, beards, animal ears and tails swing when the character moves
- Save characters, and export them as prefab, merged prefab, FBX or GLB
- Works in the editor and in your built game. Screen in English, Korean, Chinese and Japanese

## Requirements

- Unity 6000.5 or newer (made and tested with 6000.5.2f1)
- A project that uses the Universal Render Pipeline, such as one made with the **Universal 3D** template
- [Git](https://git-scm.com) on your computer

Input System and Unity UI are added on their own.

## Install

1. In Unity open **Window > Package Manager**, press **+** and choose **Install package from git URL**.
2. Paste this address and press **Install**. The package is about 140 MB, so the first time takes a few minutes.

```text
https://github.com/escon1004/sd-character-builder-unity.git
```

3. Select **SD Character Builder** in the list, open the **Samples** tab and press **Import** next to **Customizer**.
4. Open `Assets/Samples/SD Character Builder/<version>/Customizer/Customizer.unity` and press Play.

To update, select the package and press **Update**, then import the sample again. Do not install it next to the Asset Store version: both contain the same files. Remove `Assets/CharacterBuilder` first, and keep a copy of your own prefabs in `Assets/CharacterBuilder/Characters`.

To let players use it in your game, add the Customizer scene to the scene list in Build Profiles.

## Manual

[Manual](Documentation~/Manual.md): the screen, saving and exporting, use from your own scripts, troubleshooting.

## License

[SD Character Builder Community License 1.1](LICENSE.md). This is a custom license, not MIT or GPL. In short:

- You may use the characters you make and the built-in parts commercially, without credit.
- You may put the tool in your game as a character customization feature and offer it to your players, also in commercial games and also with changed features. Just give credit; you do not have to publish your source code.
- The tool itself is not for sale. A modified tool, meaning one whose features were changed so that it is no longer compatible with the original tool, may not be redistributed commercially either. We want an open source ecosystem to grow around the original tool.

The text of the license applies, not this summary. The Noto fonts are under the SIL Open Font License 1.1, see [Third-Party Notices](Third-Party%20Notices.txt).
