# SD Character Builder for Unity

[English](README.md) | [한국어](README_ko.md) | [中文](README_zh.md) | **日本語**

Unity 6 用の無料 SD(ちび)キャラクター作成ツールです。パーツを組み合わせ、色を変え、体型を調整し、動きを再生して、ゲームで使えます。[Godot 版](https://github.com/escon1004/sd-character-builder-godot)もあります。

**[アドレスひとつでインストール](#インストール)**

![](Documentation~/images/ja_1_hair.webp)

## 動画

https://github.com/user-attachments/assets/4a74d999-c7e1-43a3-81fc-a583f8a69865

## 機能

- 79 種類の髪パーツと 26 種類の口ひげ・あごひげ、目、眉、口、チーク、耳、角、翼、しっぽ
- 現代、ファンタジー、SF の衣装と、帽子、手袋、靴。時代衣装 76 着(原始時代、ローマ、三国志、中世ヨーロッパ、十字軍、侍、忍者、朝鮮王朝、王室)。ポストアポカリプス衣装 15 着(砂漠の遊牧民、信号ハンター、廃墟の配達人、スクラップ整備士、一味の頭目など)。帽子をかぶると髪が中に収まります
- 髪、目、肌、服の色をパレットや好きな色に変更
- 体型、首、腕、目、眉、耳、角、髪、翼、しっぽのスライダー。服は体型に合わせて変わります。筋肉も付けられます
- 両手、背中、腰に付ける装備: 剣、槍、弓からライフル、ビームサーベルまで、武器・道具・盾 49 種類。位置、角度、大きさを調整できます
- キャラクターが動くと、髪、動物の耳、しっぽが揺れます
- 表情 7 種類と動き 149 種類(日常と作業 73、戦闘 76)。カスタマイズ画面で動きを選ぶと、合う武器や道具を一時的に持たせます。戦闘の動きは武器を持つ手に合わせて変わります
- ボタン一つでゾンビに: 青白い緑の肌、うつろな目、破れて汚れた服(血はなし)、ゾンビの動き 4 種類。服のボロボロ具合はどのキャラクターでもスライダーで調整できます
- キャラクターの保存と読み込み、プレハブ、まとめたプレハブ、FBX、GLB の書き出し
- 日本語、英語、韓国語、中国語の画面
- ローポリ、単色のトゥーン調またはやわらかいフィギュア調、共通のスケルトン

## スクリーンショット

| | |
|---|---|
| ![](Documentation~/images/ja_10_outfits.webp) | ![](Documentation~/images/ja_2_hats.webp) |
| ![](Documentation~/images/ja_3_eyes.webp) | ![](Documentation~/images/ja_4_ears.webp) |
| ![](Documentation~/images/ja_5_body.webp) | ![](Documentation~/images/ja_11_zombie.webp) |
| ![](Documentation~/images/ja_9_gear.webp) | ![](Documentation~/images/ja_7_combat.webp) |
| ![](Documentation~/images/ja_6_motions.webp) | ![](Documentation~/images/ja_8_save.webp) |

## インストール

パソコンに [Git](https://git-scm.com) が必要です。

1. Unity で **Window > Package Manager** を開き、**+** を押して **Install package from git URL** を選びます。
2. 次のアドレスを貼り付けて **Install** を押します。約 140 MB あるため、初回は数分かかります。

```text
https://github.com/escon1004/sd-character-builder-unity.git
```

3. 一覧で **SD Character Builder** を選び、**Samples** タブで **Customizer** の横の **Import** を押します。
4. `Assets/Samples/SD Character Builder/<バージョン>/Customizer/Customizer.unity` を開いて Play を押します。

更新するときは、パッケージを選んで **Update** を押し、サンプルをもう一度インポートします。ゲームでプレイヤーに使ってもらうには、Build Profiles のシーン一覧に Customizer シーンを追加します。

Asset Store 版とは同じファイルが入っているため、一緒にインストールしないでください。先に `Assets/CharacterBuilder` を削除し、その中の `Characters` に保存したプレハブは別の場所に残しておいてください。

### AI にインストールを任せる

Claude Code、Codex(GPT)、Gemini CLI のようにファイルを扱える AI コーディングツールで自分の Unity プロジェクトを開き、次の文を貼り付けてください。

```text
この Unity プロジェクトに SD Character Builder を追加して: https://github.com/escon1004/sd-character-builder-unity

1. リポジトリの README_ja.md、LICENSE.md、"Third-Party Notices.txt" を読んで。スクリプトに危険な部分がないか、私のプロジェクトと衝突しないかを調べて。Unity のバージョン(6000.5 以降)、URP、Input System、Assets/CharacterBuilder に古いバージョンがないかを確認して。何かを変更する前に、結果を教えて。
2. 私が同意したら、Packages/manifest.json の dependencies に "com.bluestargames.sdcharacterbuilder": "https://github.com/escon1004/sd-character-builder-unity.git" を追加して。ほかのファイルと設定は確認なしに変更しないで。
3. Unity にパッケージをインポートさせてから、Customizer サンプルをインポートして。Customizer シーンを開いて Play を押し、エラーがないか確認して。エディターを直接操作できない場合は、何を押して何を見ればよいか教えて。
4. 何を追加したかと、ライセンスで私が守るべきことを教えて。そのあと、キャラクターを作るだけか、ゲーム内のカスタマイズ機能として使うかを聞いて。
```

プロジェクトフォルダーを開けないチャット画面ではできません。

## ゲームでキャラクターを使う

**完成したキャラクター。** 保存ページでプレハブまたはまとめたプレハブとして保存するか、FBX、GLB に書き出します。プレハブは `Assets/SD Character Builder/Characters` に、FBX と GLB は `Assets` の隣の `Exports` フォルダーに保存されます。どれもスケルトンと表情が入っていて、動きは含まれません。

**コードから作る。** 空のオブジェクトに `CharacterCustomizer` を追加し、**Catalog** にパッケージの `ModuleCatalog` を設定します。パーツ、色、動きの id はすべてその中にあります。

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

**視線。** 瞳は形を保ったまま上下左右に自由に動きます。カスタマイズ画面では目のページの **視線 左右** と **視線 上下**、コードでは次のとおりです。

```csharp
character.Look(new Vector2(1, 0.5f));      // x: 1 = キャラクターの左、y: 1 = 上、(0, 0) = 正面
```

**やわらかい見た目。** 上の **ソフト** ボタンで、トゥーン調とやわらかいフィギュア調を切り替えます。コードでは `character.Vinyl = true` です。まとめたキャラクターはまとめたときの見た目のままなので、先に切り替えてください。保存したキャラクターのファイルにこの設定は入りません。

**髪の揺れ。** 長い髪、横髪、結んだ髪、長いひげ、動物の耳、しっぽが体の動きに合わせて揺れます。まとめたキャラクターとプレハブでも同じです。短い髪とお団子は揺れません。`HairSwing` コンポーネントをオフにすると止まります。キャラクターを離れた場所へ瞬間移動させたあとは、`GetComponent<HairSwing>().Settle()` を呼ぶとすぐに落ち着きます。

**大勢を表示するとき、スマートフォン向けのとき。** まとめたキャラクターは見た目が同じままメッシュが 1 つになり、描画回数がずっと少なくなります。

```csharp
MergedCharacter merged = CharacterMerger.Merge(character);
character.gameObject.SetActive(false);
merged.SetExpression("Smile");
```

まとめたあとはパーツ、色、スライダーを変更できません。変更するときは、元のキャラクターを直してからもう一度まとめてください。

詳しくは[マニュアル(英語)](Documentation~/Manual.md)をご覧ください。

## 動作環境

- Unity 6000.5 以降。Windows の 6000.5.2f1 で制作し、テストしました。ほかのバージョンと OS ではテストしていません
- URP を使うプロジェクト。**Universal 3D** テンプレートで作れます

Input System と Unity UI は自動でインストールされます。

## フォルダー

- `Scripts`、`Editor`、`Shaders`：ツール本体
- `Modules`、`Textures`、`Thumbnails`、`Animations`：パーツとその画像、動き
- `Samples~/Customizer`：カスタマイズ用シーン。Package Manager からインポートします
- `Documentation~`：マニュアルと画像

## ライセンス

[SD Character Builder Community License 1.1](LICENSE.md) に従います。MIT や GPL ではない独自のライセンスです。要点は次のとおりです。

- 作ったキャラクターと内蔵パーツは、クレジットなしで商用利用できます。
- ツールをゲーム内のキャラクターカスタマイズ機能として組み込み、プレイヤーに提供しても問題ありません。商用ゲームでも、機能を変更したツールでも可能です。クレジットの表示だけが必要で、ソースコードの公開は不要です。
- ツール自体の販売はできません。改変版ツール、つまり何らかの機能変更によって元のツールとの互換性が失われたツールも、商用の再配布はできません。元のツールを土台にオープンソースのエコシステムが育ってほしいからです。

機能追加の提案やバグ修正は [Pull Request](https://github.com/escon1004/sd-character-builder-unity/pulls) で受け付けています。

この要約ではなく、ライセンスの原文が適用されます。Noto フォントは SIL Open Font License 1.1 に従います。[Third-Party Notices](Third-Party%20Notices.txt) をご覧ください。
