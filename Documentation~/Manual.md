# SD Character Builder - Manual

Build a chibi (SD) character from swappable parts, change its colors and proportions, and save it as a prefab, FBX or GLB. It works in the Unity Editor and in your built game.

## 1. Requirements

- Unity 6000.5 or newer (made with 6000.5.2f1)
- Universal Render Pipeline (`com.unity.render-pipelines.universal`)
- Input System (`com.unity.inputsystem`)
- Unity UI (`com.unity.ugui`)

## 2. Setup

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

## 3. The customizer screen

### Around the character

| Control | What it does |
|---|---|
| Drag on the character | Turns the character |
| Mouse wheel | Zooms |
| Female / Male | Changes the body. Parts with a male version are swapped; colors and sliders stay |
| Polygons | Triangles drawn right now. Skin hidden by clothes is not counted |
| Full body / Face | Moves the camera |
| Soft look | Switches between flat toon shades and a soft vinyl figure. Merged prefabs keep it; saved character files do not store it |
| Language button | Korean, English, Chinese (Simplified), Japanese. The choice is remembered |
| Buttons at the bottom | Expression: Default, Smile, Talk, Sad, Eyes closed, > <, Surprise |

### Parts

| Group | Tabs |
|---|---|
| Head | Hair, Eyes, Eyebrows, Mouth, Blush, Beard (mustache and beard), Ears, Horns |
| Body | Body, Wings, Tail |
| Outfit | Hat, Top, Bottom, Gloves, Shoes, Default (basic outfit). Modern, fantasy, sci-fi, 76 period outfits (Stone Age, Rome, Three Kingdoms China, medieval Europe, Crusades, samurai, ninja, Joseon Korea, royalty) and 15 post-apocalyptic outfits |
| Gear | Left hand, Right hand, Back, Waist: 49 items: swords, axes, hammers, spears, staffs, bows, shields, guns, beam weapons, grenades and work tools, with position, angle and size sliders |
| Motion | Daily (moving, resting, greetings and feelings, dances, work) and Combat (by weapon): 149 motions to try on the character. A motion that needs a weapon or a tool puts it in the hand while it plays |

- Click a picture to wear a part. **None** takes it off.
- Hair is made of layers: bangs, side hair, back hair, tied hair, loose strands and base hair can be combined.
- Some parts have sliders below the pictures, such as ear length or eye angle. **Undo adjustments** puts them back.
- Pick a color from the row, press **Custom** for hue, saturation and brightness, or type a color code. **Original** brings the first color back.
- Mustache and beard are chosen separately and can be mixed. Each has sliders for position, width, height and thickness, and its own color; until you pick one it follows the hair. **Random** gives them to male characters only.
- A hat may hide parts it has no room for. They come back when the hat is taken off.
- Press a motion to play it and **Stop** to stand still again. Motions are for trying out: FBX, GLB and prefab files contain no motion. The clips are Humanoid clips in `Packages/com.bluestargames.sdcharacterbuilder/Animations`, and you can use them in your own Animator.
- The **Body** tab has body shape sliders (shoulders, chest, waist, hips, ankles, muscles), neck length and arm position. Clothes follow the body shape.
- **Make a zombie** in the **Body** tab gives pale skin, dead eyes and torn clothes; **Back to normal** undoes it. **Wear** (Body, Top and Bottom tabs) tears and stains the clothes of any character. The holes are a shader effect: prefabs keep them, FBX and GLB files hold the clothes whole.

### Buttons below the parts

- **Random** makes a random character.
- **Reset** goes back to the default parts and colors. Female or male stays as chosen.
- **Save** opens the save page.

## 4. Saving and exporting

Press **Save**, type a character name, then choose:

| Button | Result | Where |
|---|---|---|
| Save / Overwrite | A character you can load and edit again | `Characters` in `Application.persistentDataPath` |
| Save as prefab (editor only) | A prefab with its own materials | `Assets/SD Character Builder/Characters/<name>/` |
| Save as merged prefab (editor only) | A light prefab for games with many characters: all parts in one mesh | `<name>_Merged.prefab` in the same folder |
| Export as FBX | FBX file with its textures next to it | `Exports/<name>/` |
| Export as GLB | One GLB file with the textures inside | `Exports/<name>/` |

- In the editor the `Exports` folder is next to `Assets`. In a build it is inside `Application.persistentDataPath`.
- **Open export folder** shows the exported files.
- Exporting again with the same name replaces the earlier files.
- FBX and GLB contain the skeleton, skin weights and expressions. The character stands in a T-pose, in meters.
- A saved prefab is a finished character. It has no customizer component, so parts cannot be swapped on it. Use **Save** as well if you want to edit it later.
- A merged prefab looks the same but is drawn in far fewer steps (draw calls), which helps most on phones. It keeps the skeleton and the expressions. Colors are fixed too. Items in the hands and on the back stay separate objects.
- The toon shading belongs to the Unity shader. Other programs show the same colors with their own shading.

Click a character under **Saved characters** to load it. **Delete** asks once more before it deletes.

## 5. Using it from your own scripts

Add the `CharacterCustomizer` component to an empty object and set **Catalog** to `Packages/com.bluestargames.sdcharacterbuilder/ModuleCatalog.asset`. The default character is built when the scene starts.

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
        character.Equip(SlotId.Hat, 0);      // first hat, -1 takes it off
        character.SetColor(CharacterCustomizer.Hair, Color.red);
        character.SetExpression("Smile");    // "" is the default face

        character.ToPreset().Save("Hero", null);
        character.Apply(CharacterPreset.Load("Hero"));

        string path = CharacterExport.Glb(character, "Hero");
        Debug.Log(path);
    }
}
```

| Member | Use |
|---|---|
| `Equip(slot, index)`, `GetEquipped(slot)` | Wear a part, or read which one is worn |
| `Catalog.Find(slot).modules` | List of parts for a slot |
| `SetColor`, `ClearColor`, `ChannelsOf(slot)` | Colors, and which ones a part uses |
| `SetBody(key, value)` | Body shape from -1 to 1. Keys: `Body_Shoulders`, `Body_Chest`, `Body_Waist`, `Body_Hips`, `Body_Ankles`. `Body_Muscle` goes from 0 to 1 |
| `Neck`, `ArmsDown` | 0 to 1 |
| `SetExpression(name)` | `""`, `Smile`, `Talk`, `Sad`, `Blink`, `><`, `O_O` |
| `Look(direction)` | Moves the irises: x -1 to 1 = to the right or left of the character, y -1 to 1 = down or up. Can be called every frame, and works on a merged character too |
| `MakeZombie()`, `MakeZombie(false)` | Turn the character into a zombie, or back |
| `Worn` | How worn-out the clothes are, 0 to 1 |
| `PlayMotion(id)`, `StandStill()` | Play a motion such as `Walk` or `Dance_01`, or stop it. The ids are in `Catalog.motions` |
| `Randomize()`, `ResetAll()` | Same as the buttons |
| `TriangleCount` | Triangles drawn now |
| `Changed` | Event raised after a change |

If players dress up characters in your game, merge the finished one while the game runs:

```csharp
MergedCharacter light = CharacterMerger.Merge(character);   // a new object at the same place
character.gameObject.SetActive(false);
light.SetExpression("Smile");
```

To change clothes again, destroy the merged character, switch the original on, change it and merge once more. Merging takes a moment, so do it when the player is finished, not in every frame.

### Swinging hair

Long hair, side locks, tied hair, ribbons, long beards, animal ears and tails swing when the character moves. The fringe swings a little, short hair and buns do not. It works on merged characters and saved prefabs too.
The `HairSwing` component on the character does this; switch it off to stop it. After moving a character to a far place at once, call `GetComponent<HairSwing>().Settle()` to calm the hair.

## 6. Troubleshooting

| Problem | Solution |
|---|---|
| Everything is pink | URP is not active. Set a URP asset in Project Settings > Graphics |
| Buttons do not react | Set Active Input Handling to Input System Package or Both in Project Settings > Player |
| "Save as prefab" is missing | It exists only in the editor, not in a build |
| A part is marked "hidden under the hat" | Take the hat off or choose another one |

## 7. License

[SD Character Builder Community License 1.1](../LICENSE.md). This is a custom license, not MIT or GPL. In short:

- You may use the characters you make and the built-in parts commercially, without credit.
- You may put the tool in your game as a character customization feature and offer it to your players, also in commercial games and also with changed features. Just give credit; you do not have to publish your source code.
- The tool itself is not for sale. A modified tool, meaning one whose features were changed so that it is no longer compatible with the original tool, may not be redistributed commercially either. We want an open source ecosystem to grow around the original tool.

Ideas for new features and bug fixes are welcome as [pull requests](https://github.com/escon1004/sd-character-builder-unity/pulls).

The text of the license applies, not this summary. The Noto fonts are under the SIL Open Font License 1.1, see [Third-Party Notices](../Third-Party%20Notices.txt).
