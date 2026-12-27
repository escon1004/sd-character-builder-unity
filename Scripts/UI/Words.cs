using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    public enum Language { Korean, English, Chinese, Japanese }

    /// <summary>Everything the app shows, in four languages. The Korean text is the key; text without a translation stays Korean.</summary>
    public static class Words
    {
        const string Key = "SDCharacterBuilder.Language";

        /// <summary>Each language in its own writing, in the order of <see cref="Language"/>.</summary>
        public static readonly string[] Names = { "한국어", "English", "中文", "日本語" };

        static Dictionary<string, string[]> table;
        static Language? current;

        /// <summary>The chosen language is remembered; the first start follows the device.</summary>
        public static Language Current
        {
            get
            {
                if (current == null) current = (Language)Mathf.Clamp(PlayerPrefs.GetInt(Key, (int)OfDevice()), 0, Names.Length - 1);
                return current.Value;
            }
            set { current = value; PlayerPrefs.SetInt(Key, (int)value); PlayerPrefs.Save(); }
        }

        static Language OfDevice()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Korean: return Language.Korean;
                case SystemLanguage.Japanese: return Language.Japanese;
                case SystemLanguage.Chinese: case SystemLanguage.ChineseSimplified: case SystemLanguage.ChineseTraditional: return Language.Chinese;
                default: return Language.English;
            }
        }

        public static bool Has(string korean) => Find(korean) != null;

        /// <summary>The text in the chosen language.</summary>
        public static string T(string korean)
        {
            if (Current == Language.Korean || string.IsNullOrEmpty(korean)) return korean;
            string number = NumberOf(korean);
            var row = Find(korean.Substring(0, korean.Length - number.Length));
            return row != null ? row[(int)Current] + number : korean;
        }

        public static bool CanTranslate(string korean) => Find(korean.Substring(0, korean.Length - NumberOf(korean).Length)) != null;

        // "악마 2" = the second of its kind
        static string NumberOf(string korean)
        {
            int cut = korean.LastIndexOf(' ');
            return cut > 0 && int.TryParse(korean.Substring(cut + 1), out _) ? korean.Substring(cut) : "";
        }

        /// <summary>The same for a sentence with a {0} in it.</summary>
        public static string T(string korean, string inside) => T(korean).Replace("{0}", inside);

        static string[] Find(string korean)
        {
            if (table == null)
            {
                table = new Dictionary<string, string[]>();
                foreach (var line in Table.Split('\n'))
                {
                    var row = line.Trim().Split('|');
                    if (row.Length == Names.Length) table[row[0]] = row;
                }
            }
            return table.TryGetValue(korean, out var found) ? found : null;
        }

        // Korean | English | Chinese (simplified) | Japanese
        const string Table = @"
바탕 머리|Base hair|底发|ベースヘア
앞머리|Bangs|刘海|前髪
옆머리|Side hair|鬓发|横髪
뒷머리|Back hair|后发|後ろ髪
묶은 머리|Tied hair|扎发|結び髪
잔머리|Loose strands|碎发|おくれ毛
눈 모양|Eye shape|眼型|目の形
눈썹 모양|Eyebrow shape|眉形|眉の形
입 모양|Mouth shape|嘴型|口の形
볼 홍조|Blush|腮红|頬の赤み
콧수염|Mustache|髭须|口ひげ
턱수염|Beard|胡子|あごひげ
수염|Beard|胡须|ひげ
수염 끈|Beard tie|胡须绳|ひげの飾り
귀족|Noble|贵族|貴族
신사|Gentleman|绅士|紳士
드워프|Dwarf|矮人|ドワーフ
장비 수염|Zhang Fei|张飞|張飛
임꺽정|Im Kkeokjeong|林巨正|イム・コッチョン
유비|Liu Bei|刘备|劉備
관우|Guan Yu|关羽|関羽
메소포타미아|Mesopotamian|美索不达米亚|メソポタミア
까칠한 수염|Stubble|胡茬|無精ひげ
짧은 수염|Short beard|短须|短いひげ
턱 끝 수염|Chin tuft|山羊胡|ヤギひげ
푸만추|Fu Manchu|傅满洲|フー・マンチュー
마법사|Wizard|巫师|魔法使い
팔자수염|Walrus|八字胡|八の字ひげ
채플린|Chaplin|卓别林|チャップリン
가로 크기|Width|宽度|横の大きさ
옆 귀|Side ears|侧耳|横の耳
머리 위 귀|Top ears|头顶耳|頭の上の耳
뿔 모양|Horn shape|角型|角の形
날개 모양|Wing shape|翅膀类型|翼の形
꼬리 모양|Tail shape|尾巴类型|しっぽの形
기본 의상|Basic outfit|基本服装|基本衣装
신발|Shoes|鞋子|靴
상의|Top|上衣|トップス
하의|Bottom|下装|ボトムス
장갑|Gloves|手套|手袋
모자|Hat|帽子|帽子
재킷|Jacket|外套|ジャケット
셔츠|Shirt|衬衫|シャツ
넥타이|Tie|领带|ネクタイ
단추|Buttons|纽扣|ボタン
바지|Pants|裤子|パンツ
치마|Skirt|裙子|スカート
상의 강철|Top steel|上衣钢甲|上半身の鋼
상의 안감|Top lining|上衣内衬|上半身の裏地
상의 장식|Top trim|上衣装饰|上半身の飾り
허리띠|Belt|腰带|ベルト
하의 강철|Bottom steel|下装钢甲|下半身の鋼
하의 안감|Bottom lining|下装内衬|下半身の裏地
하의 장식|Bottom trim|下装装饰|下半身の飾り
장갑 강철|Glove steel|手套钢甲|手袋の鋼
장갑 안감|Glove lining|手套内衬|手袋の裏地
장갑 장식|Glove trim|手套装饰|手袋の飾り
신발 강철|Shoe steel|鞋子钢甲|靴の鋼
신발 밑창|Shoe soles|鞋底|靴底
신발 장식|Shoe trim|鞋子装饰|靴の飾り
후드|Hoodie|连帽衫|パーカー
안감과 끝단|Lining and hem|内衬和下摆|裏地と裾
끈|Strings|系绳|ひも
티셔츠|T-shirt|T恤|Tシャツ
목과 소매 끝|Collar and cuffs|领口和袖口|襟と袖口
줄무늬|Stripe|条纹|ストライプ
청바지|Jeans|牛仔裤|ジーンズ
접은 밑단|Rolled hem|卷边|折り返し
박음질|Stitching|缝线|ステッチ
반바지|Shorts|短裤|ショートパンツ
핫팬츠|Hot pants|热裤|ホットパンツ
스커트|Skirt|裙子|スカート
밑단 줄|Hem stripe|下摆条纹|裾のライン
원피스|Dress|连衣裙|ワンピース
깃과 소매 끝|Collar and cuffs|衣领和袖口|襟と袖口
허리띠와 리본|Belt and ribbon|腰带和蝴蝶结|ベルトとリボン
돌핀팬츠|Dolphin shorts|运动热裤|ドルフィンパンツ
테두리|Trim|镶边|縁取り
펌프킨 팬츠|Pumpkin pants|南瓜裤|かぼちゃパンツ
밑단|Hem|下摆|裾
바탕|Base|底色|地の色
무늬 1|Pattern 1|花纹 1|模様 1
무늬 2|Pattern 2|花纹 2|模様 2
무늬 2와 버클|Pattern 2 and buckle|花纹 2 和带扣|模様 2 とバックル
이름표와 안쪽 티셔츠|Name tag and undershirt|名牌和内搭T恤|名札とインナーシャツ
방탄조끼|Ballistic vest|防弹背心|防弾ベスト
금색 테두리|Gold trim|金色镶边|金の縁取り
매듭과 꽃 자수|Knots and flower embroidery|盘扣和花卉刺绣|飾りボタンと花の刺繍
안감|Lining|里衬|裏地
셔츠와 약장|Shirt and ribbons|衬衫和勋略|シャツと略綬
넥타이, 견장, 이름표|Tie, epaulettes, name tag|领带、肩章、名牌|ネクタイ、肩章、名札
금단추|Gold buttons|金纽扣|金ボタン
양말|Socks|袜子|靴下
금단추와 배지|Gold buttons and badge|金纽扣和徽章|金ボタンとバッジ
바지와 양말 줄|Shorts and sock stripes|短裤和袜子条纹|パンツと靴下のライン
옆줄과 양말|Side stripe and socks|侧条纹和袜子|サイドラインと靴下
번호|Number|号码|背番号
유니폼|Jersey|球衣|ユニフォーム
깃, 소매 끝, 번호|Collar, cuffs, number|衣领、袖口、号码|襟、袖口、背番号
옆줄과 밑단 줄|Side and hem stripes|侧边和下摆条纹|サイドと裾のライン
테두리와 옆줄|Trim and side stripe|镶边和侧条纹|縁取りとサイドライン
버클|Buckle|带扣|バックル
속옷, 소매 줄, 번호|Undershirt, sleeve stripe, number|内衫、袖条纹、号码|アンダーシャツ、袖ライン、背番号
옆줄|Side stripe|侧条纹|サイドライン
줄과 지퍼|Stripes and zipper|条纹和拉链|ラインとファスナー
겉판|Outer plates|外装甲|外装パネル
안쪽 슈트|Inner suit|内层战衣|インナースーツ
빛나는 부분|Glowing parts|发光部分|発光部
관절과 테두리|Joints and trim|关节和镶边|関節と縁取り
겉껍질|Outer shell|外壳|外殻
바디슈트|Bodysuit|连体衣|ボディスーツ
빛나는 무늬|Glowing lines|发光纹路|光る模様
어두운 부분|Dark parts|深色部分|暗い部分
옆과 뒤|Sides and back|侧面和背面|横と後ろ
챙, 단추, 끈|Brim, button, strap|帽檐、扣子、带子|つば、ボタン、ひも
앞판|Front panel|前片|前面
기본|Default|默认|標準
긴 머리|Long hair|长发|ロングヘア
포니테일|Ponytail|马尾|ポニーテール
트윈테일|Twin tails|双马尾|ツインテール
양갈래 땋기|Twin braids|双麻花辫|二つ編み
옆 가닥 없음|No side strands|无侧发|横の毛束なし
일자|Straight|齐刘海|ぱっつん
가르마|Center part|中分|センター分け
짧은 커튼|Short curtain|短八字刘海|短めカーテン
위로 세움|Spiked up|竖起|立ち上げ
스포츠|Crew cut|平头|スポーツ刈り
턱선 단발|Chin bob|齐下巴短发|あごラインボブ
짧은 머리|Short hair|短发|ショートヘア
볼 길이|Cheek length|及脸颊|頬の長さ
가슴 길이|Chest length|及胸|胸の長さ
새싹|Sprout|嫩芽|若葉
고리|Loop|发圈|輪っか
아프로|Afro|爆炸头|アフロ
투블럭|Undercut|两侧铲短|ツーブロック
짧게 민 머리|Buzz cut|寸头|丸刈り
모히칸|Mohawk|莫西干|モヒカン
귀 뒤까지|Behind the ears|到耳后|耳の後ろまで
올백|Slicked back|大背头|オールバック
볼 감싸기|Cheek framing|包脸刘海|頬を包む
옆으로 넘김|Side swept|斜刘海|横流し
흐트러짐|Messy|凌乱|無造作
한쪽 눈 가림|One eye covered|遮单眼|片目隠れ
바가지|Bowl cut|锅盖头|マッシュ
옆 가르마|Side part|侧分|横分け
퐁파두르|Pompadour|飞机头|ポンパドール
곱슬|Curly|卷发|巻き毛
드레드|Dreadlocks|脏辫|ドレッド
세 갈래 일자|Three-part|三段齐刘海|三つ分けぱっつん
빗어 넘김|Side quiff|侧梳背头|かき上げ
짧은 올백|Short slicked back|短背头|短めオールバック
짧은 스포츠|Short crew cut|短平头|短めスポーツ刈り
둥근 앞머리|Round bangs|圆弧刘海|ラウンド前髪
웨이브|Wavy|波浪|ウェーブ
긴 옆머리|Long side locks|长鬓发|長い横髪
곱슬 단발|Curly bob|卷短发|巻き髪ボブ
뻗친 단발|Flared bob|外翘短发|外ハネボブ
긴 웨이브|Long wavy|长波浪|ロングウェーブ
긴 생머리|Long straight|长直发|ロングストレート
목덜미 꼬리|Nape tail|颈后小辫|襟足テール
어깨 웨이브|Shoulder wavy|及肩波浪|肩までウェーブ
뾰족 층머리|Spiky layers|尖层次发|とがったレイヤー
어깨 길이|Shoulder length|及肩|肩の長さ
목덜미 잔머리|Short nape hair|颈后碎发|短い襟足
볼륨 단발|Airy bob|蓬松短发|ふんわりボブ
긴 커튼|Long curtain|长八字刘海|長めカーテン
한쪽으로 길게|Long side sweep|长斜刘海|長めの片側流し
세 갈래 앞머리|Split bangs|三段刘海|三つ分け前髪
옆 날개 앞머리|Winged bangs|侧翼刘海|サイドウイング前髪
넓은 앞머리|Broad bangs|宽刘海|幅広前髪
톱니 올백|Jagged hairline|锯齿背头|ギザギザ生え際
뻗친 앞머리|Spiky bangs|刺猬刘海|ツンツン前髪
별 모양 앞머리|Star tuft|星形刘海|星形の前髪
짧은 두 층|Short two-layer|双层短发|短め二段レイヤー
뾰족한 양옆|Sharp sides|两侧尖翘|とがったサイド
뻗친 층단발|Flipped layers|外翘层次短发|外ハネレイヤーボブ
뒤가 뻗친 단발|Flicked bob|后翘短发|後ろハネボブ
뾰족 단발|Pointed bob|尖尾短发|とがり毛先ボブ
뾰족 짧은 머리|Short spikes|短刺头|短めツンツン
사방으로 뻗침|Spiky all over|四面翘发|四方にツンツン
가닥 뻗침|Wide flicks|缕缕外翘|毛束ハネ
높은 포니테일|High ponytail|高马尾|高めポニーテール
낮은 포니테일|Low ponytail|低马尾|低めポニーテール
옆 포니테일|Side ponytail|侧马尾|サイドテール
한 줄 땋기|Single braid|单麻花辫|一本三つ編み
낮은 당고|Low bun|低丸子头|低めお団子
상투|Topknot|发髻|ちょんまげ
양 당고|Twin buns|双丸子头|ツインお団子
당고와 꼬리|Buns with tails|丸子头加发尾|お団子とテール
만두머리|Ribbon buns|包子头|シニヨン
이마 한 가닥|Forehead strand|额前一缕|額のひと房
정수리 삐침|Crown cowlick|头顶呆毛|アホ毛
옆 삐침|Side tuft|侧边翘发|横ハネ
활발|Lively|活泼|元気
차분|Calm|沉静|落ち着き
날카로움|Sharp|锐利|鋭い
졸림|Sleepy|困倦|眠そう
온화|Gentle|温和|穏やか
소심|Timid|胆怯|内気
얀데레|Yandere|病娇|ヤンデレ
멘헤라|Menhera|地雷系|メンヘラ
메스가키|Bratty|小恶魔|生意気
동그란 홍조|Round|圆形|丸
빗금|Lines|斜线|斜線
코까지|Across the nose|横过鼻梁|鼻まで
은은하게|Soft|淡淡的|ほんのり
사람|Human|人类|人間
긴 엘프|Long elf|长精灵耳|長いエルフ
짧은 엘프|Short elf|短精灵耳|短いエルフ
올라간 엘프|Raised elf|上翘精灵耳|上向きエルフ
수평 엘프|Level elf|水平精灵耳|水平エルフ
안드로이드|Android|仿生人|アンドロイド
짧은 안테나|Short antenna|短天线|短いアンテナ
안테나 없음|No antenna|无天线|アンテナなし
고양이|Cat|猫|猫
멍멍이|Dog|狗狗|犬
토끼|Rabbit|兔子|うさぎ
쫑긋 토끼|Upright rabbit|竖耳兔|立ち耳うさぎ
접힌 토끼|Folded rabbit|折耳兔|折れ耳うさぎ
소|Cow|牛|牛
작은 악마|Small demon|小恶魔角|小さな悪魔
휘어진 악마|Curved demon|弯恶魔角|曲がった悪魔
오니 쌍뿔|Oni pair|鬼双角|鬼の二本角
오니 외뿔|Oni single|鬼独角|鬼の一本角
수평|Level|水平|水平
U자|U shape|U形|U字
양|Ram|绵羊|羊
염소|Goat|山羊|ヤギ
사슴|Deer|鹿|鹿
개|Dog|狗|犬
늑대|Wolf|狼|狼
여우|Fox|狐狸|狐
도마뱀|Lizard|蜥蜴|トカゲ
주름 스커트|Pleated skirt|百褶裙|プリーツスカート
파워슈트|Power suit|动力装甲|パワースーツ
파워슈트 헬멧|Power suit helmet|动力装甲头盔|パワースーツのヘルメット
안드로이드 슈트 헬멧|Android suit helmet|仿生人头盔|アンドロイドのヘルメット
헬멧 껍질|Helmet shell|头盔外壳|ヘルメットの外側
방탄 헬멧|Ballistic helmet|防弹头盔|防弾ヘルメット
검은 방탄 헬멧|Black ballistic helmet|黑色防弹头盔|黒い防弾ヘルメット
위장포 방탄 헬멧|Camo cover helmet|迷彩布防弹头盔|迷彩カバーのヘルメット
천|Fabric|布料|布
무늬와 테두리|Pattern and trim|花纹和镶边|模様と縁取り
이마 판과 끈|Front plate and straps|额板和系带|額プレートとひも
테두리와 레일|Trim and rails|镶边和导轨|縁取りとレール
옆판과 턱끈|Side plates and chin strap|侧板和下巴带|サイドプレートとあごひも
테두리와 목 고리|Trim and neck ring|镶边和颈环|縁取りと首リング
바이저 유리|Visor glass|面罩玻璃|バイザーのガラス
안드로이드 슈트|Android suit|仿生人战衣|アンドロイド服
군복 상의|Fatigue jacket|迷彩上衣|迷彩服の上着
군복 바지|Fatigue pants|迷彩裤|迷彩服のズボン
군복과 방탄조끼|Fatigues with vest|迷彩服和防弹背心|迷彩服と防弾ベスト
치파오|Qipao|旗袍|チャイナドレス
정복 바지|Formal pants|礼服裤|礼装パンツ
정복 치마|Formal skirt|礼服裙|礼装スカート
정복 재킷|Formal jacket|礼服外套|礼装ジャケット
교복 바지|School pants|校服裤|制服パンツ
교복 치마|School skirt|校服裙|制服スカート
교복 재킷|School jacket|校服外套|制服ジャケット
축구 바지|Soccer shorts|足球裤|サッカーパンツ
축구 상의|Soccer jersey|足球上衣|サッカーシャツ
농구 바지|Basketball shorts|篮球裤|バスケパンツ
농구 상의|Basketball jersey|篮球上衣|バスケシャツ
야구 바지|Baseball pants|棒球裤|野球パンツ
야구 상의|Baseball jersey|棒球上衣|野球シャツ
트레이닝 바지|Track pants|运动裤|ジャージ下
줄 스커트|Striped skirt|条纹裙|ラインスカート
넥타이 셔츠|Tie shirt|领带衬衫|ネクタイシャツ
네모 머리띠|Square ties|方形发饰|四角い髪留め
헤드셋|Headset|耳机|ヘッドセット
접힌 안쪽|Pleat inside|褶内侧|ひだの内側
접힌 안쪽 줄|Pleat stripe|褶内条纹|ひだの内側の線
깃과 단추|Collar and buttons|衣领和纽扣|襟とボタン
넥타이와 토시 줄|Tie and sleeve stripes|领带和袖套条纹|ネクタイと袖の線
팔 토시와 넥타이핀|Sleeves and tie pin|袖套和领带夹|アームカバーとタイピン
가운데 줄|Center stripe|中间条纹|中央の線
머리띠|Hair band|发带|髪留め
트레이닝 상의|Track jacket|运动上衣|ジャージ上
정장|Suit jacket|西装外套|スーツ
정장 바지|Suit pants|西裤|スーツパンツ
정장 치마|Suit skirt|西装裙|スーツスカート
판금갑옷|Plate armor|板甲|プレートアーマー
운동화|Sneakers|运动鞋|スニーカー
하이탑|High-tops|高帮鞋|ハイカット
단화|Flats|平底鞋|フラットシューズ
구두|Dress shoes|皮鞋|革靴
구두 힐|Heeled dress|高跟皮鞋|ヒール革靴
워커|Combat boots|工装靴|ワークブーツ
워커 힐|Heeled combat|高跟工装靴|ヒール作業靴
부츠|Boots|靴子|ブーツ
부츠 힐|Heeled boots|高跟靴|ヒールブーツ
하이힐|High heels|高跟鞋|ハイヒール
로퍼|Loafers|乐福鞋|ローファー
메리제인|Mary Janes|玛丽珍鞋|メリージェーン
갑옷 부츠|Armor boots|铠甲靴|鎧ブーツ
갑옷 부츠 힐|Heeled armor|高跟铠甲靴|ヒール鎧ブーツ
야구모자|Baseball cap|棒球帽|野球帽
베레모|Beret|贝雷帽|ベレー帽
수영복|Swimsuit|泳装|水着
팬티|Briefs|内裤|ブリーフ
천사|Angel|天使|天使
악마|Demon|恶魔|悪魔
새|Bird|鸟|鳥
나비 요정|Butterfly fairy|蝴蝶妖精|蝶の妖精
잠자리 요정|Dragonfly fairy|蜻蜓妖精|トンボの妖精
로봇|Robot|机器人|ロボット
드래곤|Dragon|龙|ドラゴン
뱀 (검은 동공)|Snake: black|蛇瞳（黑）|蛇（黒い瞳孔）
뱀 (금색 동공)|Snake: gold|蛇瞳（金）|蛇（金の瞳孔）
뱀 (흰색 동공)|Snake: white|蛇瞳（白）|蛇（白い瞳孔）
파랑|Blue|蓝色|青
하늘|Sky blue|天蓝|水色
청록|Teal|青绿|青緑
초록|Green|绿色|緑
연두|Yellow green|黄绿|黄緑
금색|Gold|金色|金色
주황|Orange|橙色|オレンジ
갈색|Brown|棕色|茶色
빨강|Red|红色|赤
분홍|Pink|粉色|ピンク
보라|Purple|紫色|紫
회색|Grey|灰色|灰色
길이|Length|长度|長さ
위아래 각도|Vertical angle|上下角度|上下の角度
뒤로 젖힘|Tilt back|后仰|後ろへの傾き
간격|Spacing|间距|間隔
높이|Height|高度|高さ
앞뒤|Front / back|前后|前後
두께|Thickness|厚度|厚み
최대 두께|Max thickness|最大厚度|最大の厚み
풍성함|Volume|蓬松度|ボリューム
앞뒤 각도|Swing angle|前后角度|前後の角度
위아래 휘어짐|Vertical curve|上下弯曲|上下の反り
위아래|Up / down|上下|上下
좌우 간격|Spacing|左右间距|左右の間隔
눈 전체 각도|Eye angle|眼睛整体角度|目全体の角度
윗속눈썹 각도|Upper lash angle|上睫毛角度|上まつげの角度
너비|Width|宽度|幅
세로 크기|Vertical size|纵向大小|縦の大きさ
각도|Angle|角度|角度
굵기|Thickness|粗细|太さ
휘어짐|Curve|弯曲|曲がり
어깨 너비|Shoulder width|肩宽|肩幅
가슴 볼륨|Chest volume|胸部体积|胸のボリューム
허리 너비|Waist width|腰宽|腰の幅
골반 너비|Hip width|臀宽|骨盤の幅
발목 바깥 각도|Ankle turnout|脚踝外张|足首の開き
저장|Save|保存|保存
폴리곤: {0}|Polygons: {0}|多边形: {0}|ポリゴン: {0}
머리|Head|头部|頭
바디|Body|身体|ボディ
의상|Outfit|服装|衣装
장비|Gear|装备|装備
동작|Motion|动作|動き
일상|Everyday|日常|日常
전투|Fight|战斗|戦闘
동작 재생|Play a motion|播放动作|動きを再生
정지|Stop|停止|停止
가만히 서기|Stand|站立|立つ
걷기|Walk|走路|歩く
뛰기|Run|跑步|走る
점프|Jump|跳跃|ジャンプ
댄스 1|Dance 1|舞蹈 1|ダンス 1
댄스 2|Dance 2|舞蹈 2|ダンス 2
손 흔들기|Wave|挥手|手を振る
검 자세|Sword stance|持剑姿势|剣の構え
베기|Slash|挥砍|斬る
찌르기|Thrust|突刺|突く
방패 막기|Shield block|盾牌格挡|盾で防ぐ
막다가 맞기|Block a hit|格挡受击|盾で受ける
맞기|Get hit|受击|被弾
권총 조준|Aim pistol|手枪瞄准|ピストルを構える
권총 쏘기|Shoot pistol|手枪射击|ピストルを撃つ
라이플 조준|Aim rifle|步枪瞄准|ライフルを構える
라이플 쏘기|Shoot rifle|步枪射击|ライフルを撃つ
이동|Moving|移动|移動
쉬기와 생활|Daily life|日常生活|休息と生活
인사와 감정|Greetings and feelings|问候和情绪|あいさつと感情
춤|Dances|舞蹈|ダンス
작업|Work|工作|作業
검과 방패|Sword and shield|剑和盾|剣と盾
도끼와 망치|Axe and hammer|斧和锤|斧とハンマー
창과 낫|Spear and scythe|长枪和镰刀|槍と大鎌
지팡이와 마법|Staff and magic|法杖和魔法|杖と魔法
활과 석궁|Bow and crossbow|弓和弩|弓とクロスボウ
권총과 서브머신건|Pistol and SMG|手枪和冲锋枪|ピストルとサブマシンガン
라이플과 샷건|Rifle and shotgun|步枪和霰弹枪|ライフルとショットガン
로켓과 수류탄|Rocket and grenade|火箭筒和手榴弹|ロケットと手榴弾
맨손|Bare hands|徒手|素手
피하기와 쓰러지기|Dodging and falling|闪避和倒地|回避と転倒
댄스|Dance|舞蹈|ダンス
뒤로 걷기|Walk backward|后退走|後ろ歩き
왼쪽으로 걷기|Walk left|向左走|左へ歩く
오른쪽으로 걷기|Walk right|向右走|右へ歩く
지친 걸음|Tired walk|疲惫行走|疲れた歩き
살금살금|Sneak|蹑手蹑脚|忍び足
깡충깡충 뛰기|Skip|蹦蹦跳跳|スキップ
전력 질주|Sprint|全力冲刺|全力疾走
닌자 달리기|Ninja run|忍者跑|忍者走り
숙이고 있기|Crouch|弯腰待机|かがんで待つ
숙여서 걷기|Crouch walk|弯腰行走|かがんで歩く
포복|Crawl|匍匐前进|ほふく前進
수영|Swim|游泳|泳ぐ
물에 떠 있기|Tread water|踩水|立ち泳ぎ
사다리 오르기|Climb a ladder|爬梯子|はしごを登る
밀기|Push|推|押す
슬라이딩|Slide|滑铲|スライディング
떨어지기|Fall|下落|落ちる
두리번거리기|Look around|四处张望|見回す
줍기|Pick up|捡东西|拾う
먹기|Eat|吃东西|食べる
마시기|Drink|喝东西|飲む
쪼그리기|Squat|蹲下|しゃがむ
바닥에 앉기|Sit on the ground|坐在地上|床に座る
의자에 앉기|Sit on a chair|坐椅子|椅子に座る
무릎 꿇고 앉기|Kneel|跪坐|正座
누워 자기|Sleep|躺着睡觉|寝る
기지개 켜기|Stretch|伸懒腰|伸びをする
허리 숙여 인사|Bow politely|鞠躬|おじぎ
경례|Salute|敬礼|敬礼
박수|Clap|鼓掌|拍手
환호|Cheer|欢呼|歓声をあげる
이야기하기|Chat|聊天|おしゃべり
끄덕이기|Nod|点头|うなずく
고개 젓기|Shake head|摇头|首を振る
어깨 으쓱|Shrug|耸肩|肩をすくめる
가리키기|Point|指向前方|指さす
이리 오라고 손짓|Beckon|招手叫人|手招き
생각하기|Think|思考|考える
웃기|Laugh|大笑|笑う
울기|Cry|哭泣|泣く
화내기|Get angry|生气|怒る
깜짝 놀라기|Jump in surprise|吓一跳|びっくりする
부끄러워하기|Be shy|害羞|照れる
싹싹 빌기|Beg|求饶|手を合わせて頼む
추위에 떨기|Shiver|冷得发抖|寒さに震える
허리에 손|Hands on hips|双手叉腰|腰に手
브이|V sign|比耶|ピース
손 하트|Heart hands|双手比心|手でハート
손 키스|Blow a kiss|飞吻|投げキッス
한 바퀴 돌기|Spin around|转一圈|くるっと回る
대장장이 망치질|Smithing|打铁|鍛冶
곡괭이질|Mining|挖矿|つるはしで掘る
나무 베기|Chop wood|砍树|木を切る
괭이질|Hoeing|锄地|くわで耕す
물 주기|Watering|浇水|水やり
씨 뿌리기|Sowing|播种|種まき
나물 캐기|Gathering|采集|山菜採り
낚싯대 던지기|Cast the line|抛竿|竿を振る
낚시하기|Fishing|钓鱼|釣りをする
낚아 올리기|Reel in|钓起来|釣り上げる
짐 들고 걷기|Carry a load|搬东西走|荷物を運ぶ
상자 열기|Open a chest|打开箱子|箱を開ける
3연속 베기|Three slashes|三连斩|三連斬り
내려치기|Overhead slash|下劈|振り下ろし
회전 베기|Spinning slash|回旋斩|回転斬り
검으로 막기|Sword block|用剑格挡|剣で防ぐ
쳐내고 반격|Parry and strike|弹开反击|弾いて反撃
방패 치기|Shield bash|盾击|盾で殴る
빔 세이버 켜기|Ignite beam saber|启动光束军刀|ビームサーベル起動
단검 자세|Dagger stance|匕首架势|短剣の構え
단검 찌르기|Dagger stab|匕首突刺|短剣で突く
단검 연속 공격|Dagger combo|匕首连击|短剣の連続攻撃
대검 자세|Greatsword stance|大剑架势|大剣の構え
대검 휘두르기|Greatsword swing|挥动大剑|大剣を振る
대검 내려찍기|Greatsword smash|大剑下劈|大剣を振り下ろす
대검 회전 베기|Greatsword spin|大剑回旋斩|大剣の回転斬り
카타나 자세|Katana stance|武士刀架势|刀の構え
카타나 베기|Katana slash|武士刀挥砍|刀で斬る
발도 베기|Draw and slash|拔刀斩|居合斬り
도끼 자세|Axe stance|斧头架势|斧の構え
도끼 내려찍기|Axe chop|斧头下劈|斧を振り下ろす
도끼 휘두르기|Axe swing|挥动斧头|斧を振る
망치 메기|Shoulder hammer|扛起战锤|ハンマーを担ぐ
망치 내려찍기|Hammer smash|战锤下砸|ハンマーを振り下ろす
망치 휘두르기|Hammer swing|挥动战锤|ハンマーを振る
창 자세|Spear stance|长枪架势|槍の構え
창 찌르기|Spear thrust|长枪突刺|槍で突く
창 휘두르기|Spear sweep|长枪横扫|槍を振る
창 돌리기|Spear spin|旋转长枪|槍を回す
큰 낫 베기|Scythe reap|镰刀收割|大鎌で刈る
지팡이 짚기|Lean on staff|拄着法杖|杖をつく
지팡이 마법|Staff magic|法杖施法|杖の魔法
지팡이 들어 올리기|Raise staff|高举法杖|杖を掲げる
요술봉 마법|Wand magic|魔法棒施法|ステッキの魔法
맨손 마법|Hand magic|徒手施法|素手の魔法
활 자세|Bow stance|持弓架势|弓の構え
활 겨누기|Aim bow|拉弓瞄准|弓を引く
활 쏘기|Shoot bow|射箭|弓を射る
석궁 조준|Aim crossbow|弩瞄准|クロスボウを構える
석궁 쏘기|Shoot crossbow|弩射击|クロスボウを撃つ
권총 장전|Reload pistol|手枪换弹|ピストルをリロード
라이플 내려 들기|Lower rifle|放低步枪|ライフルを下げる
라이플 연사|Rifle burst|步枪连射|ライフル連射
라이플 장전|Reload rifle|步枪换弹|ライフルをリロード
샷건 조준|Aim shotgun|霰弹枪瞄准|ショットガンを構える
샷건 쏘기|Shoot shotgun|霰弹枪射击|ショットガンを撃つ
서브머신건 조준|Aim SMG|冲锋枪瞄准|サブマシンガンを構える
서브머신건 연사|SMG burst|冲锋枪连射|サブマシンガン連射
서브머신건 장전|Reload SMG|冲锋枪换弹|サブマシンガンをリロード
로켓 조준|Aim launcher|火箭筒瞄准|ロケットを構える
로켓 쏘기|Fire launcher|火箭筒发射|ロケットを撃つ
수류탄 던지기|Throw grenade|投掷手榴弹|手榴弾を投げる
맨손 자세|Fist stance|徒手架势|素手の構え
원투 펀치|One-two punch|左右连拳|ワンツーパンチ
어퍼컷|Uppercut|上勾拳|アッパーカット
발차기|Front kick|前踢|前蹴り
돌려차기|Roundhouse kick|回旋踢|回し蹴り
맨손 막기|Arm block|徒手格挡|腕で防ぐ
구르기|Roll|翻滚|転がる
뒤로 피하기|Dodge back|后撤闪避|後ろに避ける
넘어졌다 일어나기|Fall and get up|倒地起身|倒れて起きる
뒤로 쓰러지기|Fall backward|向后倒下|後ろに倒れる
앞으로 쓰러지기|Fall forward|向前倒下|前に倒れる
어지러움|Dizzy|头晕|ふらふら
검|Sword|剑|剣
방패|Shield|盾牌|盾
권총|Pistol|手枪|ピストル
라이플|Rifle|步枪|ライフル
단검|Dagger|匕首|短剣
대검|Greatsword|大剑|大剣
카타나|Katana|武士刀|刀
도끼|Axe|斧头|斧
철퇴|Mace|钉头锤|メイス
전투 망치|War hammer|战锤|ウォーハンマー
창|Spear|长枪|槍
큰 낫|Scythe|镰刀|大鎌
지팡이|Staff|法杖|杖
요술봉|Magic wand|魔法棒|魔法のステッキ
활|Bow|弓|弓
화살|Arrow|箭|矢
석궁|Crossbow|弩|クロスボウ
둥근 방패|Round shield|圆盾|丸盾
어설트 라이플|Assault rifle|突击步枪|アサルトライフル
군용 라이플|Military rifle|军用步枪|軍用ライフル
카빈 라이플|Carbine|卡宾枪|カービン
불펍 라이플|Bullpup rifle|无托步枪|ブルパップライフル
불펍 서브머신건|Bullpup SMG|无托冲锋枪|ブルパップSMG
서브머신건|Submachine gun|冲锋枪|サブマシンガン
샷건|Shotgun|霰弹枪|ショットガン
RPG 런처|RPG launcher|RPG火箭筒|RPGランチャー
수류탄|Grenade|手榴弹|手榴弾
화살통|Quiver|箭袋|矢筒
빔 세이버|Beam saber|光束军刀|ビームサーベル
쌍날 빔 세이버|Double beam saber|双刃光束军刀|両刃ビームサーベル
빔 세이버 손잡이|Beam saber (off)|光束军刀（关闭）|ビームサーベル（オフ）
레이저 권총|Laser pistol|激光手枪|レーザーピストル
레이저 라이플|Laser rifle|激光步枪|レーザーライフル
빔 캐논|Beam cannon|光束炮|ビームキャノン
에너지 방패|Energy shield|能量盾|エネルギーシールド
플라즈마 수류탄|Plasma grenade|等离子手雷|プラズマグレネード
죽창|Bamboo spear|竹枪|竹槍
청룡언월도|Green Dragon glaive|青龙偃月刀|青龍偃月刀
방천화극|Crescent halberd|方天画戟|方天画戟
장팔사모|Serpent spear|丈八蛇矛|蛇矛
대장장이 망치|Smith's hammer|铁匠锤|鍛冶ハンマー
집게와 달군 쇠|Tongs and hot iron|铁钳和热铁|火ばさみと熱い鉄
곡괭이|Pickaxe|镐|つるはし
괭이|Hoe|锄头|くわ
낚싯대|Fishing rod|钓鱼竿|釣り竿
물뿌리개|Watering can|洒水壶|じょうろ
자루|Handle|柄|柄
쇠 부분|Iron parts|铁质部分|鉄の部分
손잡이 무늬|Grip pattern|握把花纹|グリップの模様
망치 머리|Hammer head|锤头|ハンマーの頭
창날|Spearhead|枪头|穂先
술|Tassel|枪缨|房飾り
이음쇠|Fitting|连接件|継ぎ手
별|Star|星星|星
활대|Limbs|弓臂|弓幹
시위|String|弓弦|弦
화살촉|Arrowhead|箭头|矢じり
화살대|Shaft|箭杆|矢柄
화살깃|Feathers|箭羽|矢羽
무늬|Pattern|花纹|模様
탄약|Shells|弹药|弾薬
탄창|Magazine|弹匣|マガジン
손잡이와 개머리판|Grips and stock|握把和枪托|グリップとストック
탄두|Warhead|弹头|弾頭
안전핀|Pin|保险销|安全ピン
광선|Beam|光束|ビーム
광선 가운데|Beam core|光束中心|ビームの芯
대나무|Bamboo|竹子|竹
마디|Joints|竹节|節
잘린 면|Cut end|切口|切り口
손잡이 끈|Grip cord|握把绳|握りのひも
자루와 용 무늬|Shaft and dragon|长柄和龙纹|柄と龍の模様
달군 쇠|Hot iron|烧红的铁|熱した鉄
찌|Float|浮漂|ウキ
몸통|Can body|壶身|本体
꼭지|Spout|喷头|注ぎ口
칼날|Blade|剑刃|刃
손잡이|Grip|握把|グリップ
장식|Ornament|装饰|飾り
보석|Gem|宝石|宝石
앞면|Front|正面|表面
뒷면|Back side|背面|裏面
몸체|Body|主体|本体
금속 부분|Metal parts|金属部分|金属部分
나무 부분|Wooden parts|木质部分|木の部分
렌즈|Lens|镜片|レンズ
왼손|Left hand|左手|左手
오른손|Right hand|右手|右手
등|Back|背部|背中
허리|Waist|腰部|腰
좌우 위치|Left / right|左右位置|左右の位置
위아래 위치|Height|上下位置|上下の位置
앞뒤 위치|Front / back|前后位置|前後の位置
앞뒤 기울기|Tilt front / back|前后倾斜|前後の傾き
좌우 기울기|Tilt sideways|左右倾斜|左右の傾き
돌리기|Turn|旋转|回転
크기|Size|大小|大きさ
헤어|Hair|头发|髪
눈|Eyes|眼睛|目
눈썹|Eyebrows|眉毛|眉
입|Mouth|嘴巴|口
홍조|Blush|腮红|チーク
귀|Ears|耳朵|耳
뿔|Horns|角|角
몸|Body|身体|体
날개|Wings|翅膀|翼
꼬리|Tail|尾巴|しっぽ
피부|Skin|皮肤|肌
머리카락|Hair|头发|髪
머리끈|Hair tie|发绳|ヘアゴム
기본 끈|Basic tie|基本发绳|基本のゴム
속눈썹|Eyelashes|睫毛|まつげ
흰자|Eye white|眼白|白目
뿔 포인트|Horn accent|角点缀|角のアクセント
기계 밝은 부분|Machine light parts|机械浅色部分|機械の明るい部分
기계 어두운 부분|Machine dark parts|机械深色部分|機械の暗い部分
램프|Lamp|灯|ランプ
귀 털|Ear fur|耳毛|耳の毛
귀 안쪽|Inner ear|耳内|耳の内側
귀 포인트|Ear accent|耳朵点缀|耳のアクセント
날개 보조|Wing secondary|翅膀辅色|翼のサブ
날개 선|Wing lines|翅膀线条|翼のライン
날개 막|Wing membrane|翼膜|翼の膜
날개 포인트|Wing accent|翅膀点缀|翼のアクセント
꼬리 보조|Tail secondary|尾巴辅色|しっぽのサブ
꼬리 포인트|Tail accent|尾巴点缀|しっぽのアクセント
신발 색1|Shoe color 1|鞋子颜色1|靴の色1
신발 색2|Shoe color 2|鞋子颜色2|靴の色2
신발 끈색|Shoelace color|鞋带颜色|靴ひもの色
웃음|Smile|微笑|笑顔
말하기|Talk|说话|話す
슬픔|Sad|悲伤|悲しみ
눈 감기|Eyes closed|闭眼|目を閉じる
놀람|Surprise|惊讶|驚き
내 캐릭터|My character|我的角色|マイキャラクター
캐릭터 꾸미기|Character maker|角色装扮|キャラクター作成
전신|Full body|全身|全身
얼굴|Face|脸部|顔
부드럽게|Soft look|柔和质感|ソフト
여자|Female|女|女性
남자|Male|男|男性
랜덤|Random|随机|ランダム
처음으로|Reset|重置|リセット
색 코드|Color code|颜色代码|カラーコード
{0} 조절|{0}: adjust|{0}调整|{0}の調整
조절 되돌리기|Undo adjustments|还原调整|調整を戻す
체형|Body shape|体型|体型
체형 되돌리기|Reset body shape|还原体型|体型を戻す
자세|Pose|姿势|ポーズ
목 길이|Neck length|脖子长度|首の長さ
팔 내리기|Lower arms|放下手臂|腕を下げる
이름|Name|名称|名前
캐릭터 이름|Character name|角色名称|キャラクター名
덮어쓰기|Overwrite|覆盖保存|上書き保存
저장하기|Save|保存|保存する
저장했습니다: {0}|Saved: {0}|已保存：{0}|保存しました：{0}
프리팹으로 저장|Save as prefab|保存为预制体|プレハブとして保存
합쳐서 프리팹으로 저장|Save as merged prefab|合并后保存为预制体|まとめてプレハブとして保存
프리팹: {0}|Prefab: {0}|预制体：{0}|プレハブ：{0}
FBX로 내보내기|Export as FBX|导出为FBX|FBXで書き出す
GLB로 내보내기|Export as GLB|导出为GLB|GLBで書き出す
내보낸 폴더 열기|Open export folder|打开导出文件夹|書き出しフォルダを開く
저장한 캐릭터|Saved characters|已保存的角色|保存したキャラクター
불러왔습니다: {0}|Loaded: {0}|已读取：{0}|読み込みました：{0}
정말 삭제할까요? 한 번 더 누르면 지워집니다|Really delete? Press once more to delete|确定删除吗？再按一次即删除|本当に削除しますか？もう一度押すと消えます
'{0}' 삭제|Delete '{0}'|删除“{0}”|「{0}」を削除
삭제했습니다: {0}|Deleted: {0}|已删除：{0}|削除しました：{0}
실패했습니다: {0}|Failed: {0}|失败：{0}|失敗しました：{0}
{0} (모자를 쓴 동안 숨김)|{0} (hidden under the hat)|{0}（戴帽时隐藏）|{0}（帽子の着用中は非表示）
없음|None|无|なし
눈동자 좌우|Look sideways|视线左右|視線 左右
눈동자 위아래|Look up/down|视线上下|視線 上下
눈동자 모양|Pupil shape|瞳孔形状|瞳の形
눈동자 색|Iris color|瞳色|瞳の色
{0} 색|{0} color|{0}颜色|{0}の色
원래|Original|原色|元の色
마족|Demon|魔族|魔族
직접|Custom|自定义|指定
색상|Hue|色相|色相
진하기|Saturation|饱和度|彩度
밝기|Brightness|亮度|明るさ
무희|Dancer|舞姬|踊り子
마녀|Witch|女巫|魔女
엘프|Elf|精灵|エルフ
민소매 엘프|Elf vest|无袖精灵|袖なしエルフ
마녀 모자|Witch hat|女巫帽|魔女帽
버클 마녀 모자|Buckle witch|带扣女巫帽|バックル魔女帽
띠|Band|帽带|リボン
조끼|Vest|马甲|ベスト
윗옷|Top|上衣|上着
금장식|Gold trim|金饰|金の飾り
바지와 보석|Pants and gem|裤子和宝石|パンツと宝石
허리띠와 천|Belt and cloth|腰带和布|ベルトと布
팔찌 가운데|Bracelet center|手镯中部|腕輪の中央
깃과 프릴|Collar and frills|衣领和荷叶边|襟とフリル
망토|Cape|披风|マント
속치마|Petticoat|衬裙|ペチコート
프릴|Frills|荷叶边|フリル
양말 줄|Sock stripes|袜子条纹|靴下のしま
접힌 단과 양말|Cuffs and socks|翻边和袜子|折り返しと靴下
허리띠와 끈|Belt and laces|腰带和系带|ベルトとひも
깃|Collar|衣领|襟
풀비어드|Full beard|络腮胡|フルビアード
근육량|Muscles|肌肉量|筋肉量
좀비|Zombie|僵尸|ゾンビ
좀비로 만들기|Make a zombie|变成僵尸|ゾンビにする
원래대로|Back to normal|恢复原样|元に戻す
헤진 옷|Worn-out clothes|破旧衣服|ボロボロの服
헤진 정도|Wear|破旧程度|ボロボロ具合
풀린 눈|Dead eyes|呆滞的眼睛|うつろな目
눈동자 따로 보기|Eyes apart|双眼分离|目の向きのずれ
좀비 서기|Zombie stand|僵尸站立|ゾンビ立ち
좀비 걷기|Zombie walk|僵尸行走|ゾンビ歩き
좀비 할퀴기|Zombie claw|僵尸抓击|ゾンビひっかき
좀비 달려들기|Zombie lunge|僵尸扑咬|ゾンビ飛びかかり
눈꺼풀 선|Eyelid crease|双眼皮线|まぶたの線
스틸 회색|Steel grey|钢灰色|スチールグレー
원시인 사냥꾼|Stone Age hunter|原始猎人|原始の狩人
가죽옷|Hide clothes|皮衣|革の服
얼룩|Spots|斑点|まだら
가죽 끝|Hide edges|皮边|革の端
가죽 치마|Hide skirt|皮裙|革のスカート
얼룩과 속천|Spots and lining|斑点和里布|まだらと裏地
가죽끈|Leather cords|皮绳|革ひも
가죽신|Hide shoes|皮鞋|革の靴
발목 털|Ankle fur|脚踝毛|足首の毛皮
빙하기 사냥꾼|Ice Age hunter|冰河猎人|氷河期の狩人
가죽|Leather|皮革|革
검은 털|Black fur|黑毛皮|黒い毛皮
소매|Sleeves|袖子|袖
힘줄 실밥|Sinew stitching|筋线缝|腱の縫い目
털 자락|Fur hem|毛边|毛皮のすそ
가죽 바지|Hide pants|皮裤|革のズボン
묶은 끈|Tied cords|绑绳|結びひも
털|Fur|毛皮|毛皮
밑창|Soles|鞋底|靴底
검은 털모자|Black fur hat|黑毛帽|黒い毛皮帽
앞 털|Front fur|前毛|前の毛皮
붉은 끈|Red cord|红绳|赤いひも
빙하기 사냥꾼 모자|Ice Age hunter hat|冰河猎人帽子|氷河期の狩人の帽子
원시인 원피스|Stone Age dress|原始连衣裙|原始のワンピース
어깨 털|Shoulder fur|肩毛|肩の毛皮
짐승 이빨|Animal teeth|兽牙|獣の牙
목걸이 끈|Necklace cord|项链绳|首飾りのひも
속천|Lining|里布|裏地
꼰 가죽끈|Braided leather|编皮绳|編んだ革ひも
원시인 족장|Stone Age chief|原始酋长|原始の族長
털 망토와 덧댄 가죽|Fur cape, patches|毛披风和皮补丁|毛皮マントと当て革
뼈|Bone|骨|骨
원시인 족장 머리띠|Stone Age chief headband|原始酋长头带|原始の族長の鉢巻き
원시인 투피스|Stone Age two-piece|原始两件套|原始のツーピース
가죽 윗도리|Hide top|皮上衣|革の上着
손목 끈|Wrist cords|腕绳|手首のひも
샌들|Sandals|凉鞋|サンダル
로마 군단병|Roman legionary|罗马军团兵|ローマ軍団兵
옷|Clothes|衣服|服
띠 사이 선|Band lines|甲带线|帯の間の線
판갑|Plate armour|板条甲|板の鎧
가죽 띠와 허리띠|Straps and belt|皮带和腰带|革帯とベルト
징|Rivets|铆钉|鋲
투구|Helmet|头盔|兜
어두운 선|Dark lines|深色线|暗い線
로마 군단병 투구|Roman legionary helmet|罗马军团兵头盔|ローマ軍団兵の兜
붉은 깃|Red crest|红盔缨|赤い飾り羽
깃 달린 군단병 투구|Crested legionary helmet|羽饰军团兵头盔|羽飾りの軍団兵の兜
로마 사슬 갑옷|Roman mail|罗马锁甲|ローマの鎖鎧
사슬 바탕과 어깨판|Mail and shoulders|锁甲和肩甲|鎖と肩当て
사슬|Chainmail|锁甲|鎖
금테|Gold rim|金边|金の縁
로마 사슬 갑옷 투구|Roman mail helmet|罗马锁甲头盔|ローマの鎖鎧の兜
파랑 군단병|Blue legionary|蓝衣军团兵|青い軍団兵
쇠 띠와 버클|Metal belt, buckle|铁带和扣|鉄帯とバックル
로마 장군|Roman general|罗马将军|ローマ将軍
보라 단|Purple hem|紫边|紫の縁
근육 갑옷|Muscle armour|肌肉甲|筋肉鎧
치마와 흰 띠|Skirt, white sash|裙和白带|スカートと白帯
쇠 띠|Metal bands|铁带|鉄の帯
백인대장|Centurion|百夫长|百人隊長
비늘 바탕과 등 띠|Scale base, straps|鳞甲底和背带|鱗の下地と背帯
비늘과 어깨판|Scales, shoulders|鳞片和肩甲|鱗と肩当て
금 징|Gold rivets|金铆钉|金の鋲
정강이받이|Shin guards|护胫|すね当て
백인대장 투구|Centurion helmet|百夫长头盔|百人隊長の兜
금빛 장군|Golden general|金甲将军|金の将軍
등의 흰 띠|White back sash|背部白带|背の白帯
금 갑옷|Gold armour|金甲|金の鎧
가죽 띠|Leather strap|皮带|革帯
흰 허리천|White waist cloth|白腰布|白い腰布
금 투구|Gold helmet|金盔|金の兜
어두운 금 무늬|Dark gold pattern|暗金花纹|暗い金の模様
금빛 장군 투구|Golden general helmet|金甲将军头盔|金の将軍の兜
검은 갑옷 장군|Black general|黑甲将军|黒い将軍
근육 줄|Muscle lines|肌肉线|筋肉の線
검은 갑옷|Black armour|黑甲|黒い鎧
검은 띠|Black sash|黑带|黒い帯
망토 장군|Cloaked general|披风将军|マントの将軍
옷과 망토|Clothes and cape|衣服和披风|服とマント
망토 안쪽|Cape lining|披风内里|マントの裏
망토 장군 투구|Cloaked general helmet|披风将军头盔|マントの将軍の兜
초록 장수|Green general|绿袍将军|緑の武将
깃과 어두운 선|Collar, dark lines|衣领和深色线|襟と暗い線
갑옷|Armour|铠甲|鎧
미늘|Scale plates|甲片|小札板
미늘 사이 선|Plate lines|甲片线|小札の間の線
장화|Boots|长靴|長靴
금 장식과 미늘|Gold trim, plates|金饰和甲片|金飾りと小札
초록 장수 투구|Green general helmet|绿袍将军头盔|緑の武将の兜
파랑 장수|Blue general|蓝袍将军|青の武将
투구와 미늘|Helmet, plates|头盔和甲片|兜と小札
미늘 사이 선과 안쪽|Plate lines, lining|甲片线和内里|小札の線と裏
파랑 장수 투구|Blue general helmet|蓝袍将军头盔|青の武将の兜
빨강 장수|Red general|红袍将军|赤の武将
술 과 테두리|Tassel and trim|流苏和边|房と縁
빨강 장수 투구|Red general helmet|红袍将军头盔|赤の武将の兜
흰 옷 장수|White general|白袍将军|白の武将
흰 옷 장수 투구|White general helmet|白袍将军头盔|白の武将の兜
짐승 어깨 장수|Beast general|兽肩将军|獣肩の武将
둥근 쇠판 장수|Disc armour|明光铠|円板の鎧
삼국지 병사|Three Kingdoms soldier|三国士兵|三国志の兵士
은빛 여장수|Silver lady general|银甲女将|銀の女武将
농부|Farmer|农夫|農夫
저고리|Jacket top|短袄|上着の衣
깃과 허리띠|Collar and belt|衣领和腰带|襟と帯
허리띠 줄|Belt stripes|腰带条纹|帯の線
속옷|Undergarment|内衣|下着
짚신|Straw sandals|草鞋|わらじ
마을 처녀|Village girl|村姑|村娘
끈과 안쪽 깃|Cords, inner collar|绳和内领|ひもと内襟
버선|Socks|布袜|足袋
선비|Scholar|书生|書生
도포|Robe|道袍|道袍
소매 안쪽과 허리띠 줄|Sleeve lining, belt|袖里和腰带纹|袖の裏と帯の線
두건|Hood|头巾|頭巾
주름과 안쪽|Pleats and lining|褶和内里|ひだと裏
선비 두건|Scholar hood|书生头巾|書生の頭巾
귀부인|Noble lady|贵妇|貴婦人
겉옷|Coat|外袍|上衣
어깨 덮개와 허리띠|Shawl and belt|披肩和腰带|肩掛けと帯
금 단|Gold hem|金边饰|金の縁取り
흰 속옷|White undergarment|白内衣|白い下着
흰 치마|White skirt|白裙|白いスカート
올린 머리|Updo|盘发|結い髪
구슬|Beads|珠子|玉
귀부인 머리 장식|Noble lady hairpiece|贵妇发饰|貴婦人の髪飾り
상인|Merchant|商人|商人
관|Crown cap|冠帽|冠
상인 모자|Merchant hat|商人帽子|商人の帽子
검은 맹장|Fierce general|黑甲猛将|黒い猛将
붉은 옷|Red clothes|红衣|赤い服
띠 장식과 비늘|Belt trim, scales|带饰和鳞片|帯飾りと鱗
붉은 치마|Red skirt|红裙|赤いスカート
비늘|Scales|鳞片|鱗
금관|Gold crown|金冠|金冠
붉은 보석과 깃 끝|Red gem, plume tips|红宝石和羽尖|赤い宝石と羽先
흰 깃|White plume|白羽|白い羽
검은 맹장 관|Fierce general crown|黑甲猛将冠|黒い猛将の冠
분홍 궁중 옷|Pink court dress|粉色宫装|桃色の宮廷服
깃과 소매 안쪽|Collar, sleeve lining|衣领和袖里|襟と袖の裏
소매 끝|Cuffs|袖口|袖口
주름 선|Pleat lines|褶线|ひだの線
붉은 여장수|Red lady general|红衣女将|赤い女武将
허리띠와 팔 보호대|Belt, arm guards|腰带和护臂|帯と腕当て
버클과 안쪽 깃|Buckle, inner collar|扣和内领|バックルと内襟
남쪽 부족 왕|Tribal king|南蛮王|南方の王
털가죽|Fur pelt|兽皮|毛皮の皮
뼈 장식|Bone trim|骨饰|骨飾り
눈구멍|Eye holes|眼孔|目の穴
남쪽 부족 왕 머리띠|Tribal king headband|南蛮王头带|南方の王の鉢巻き
재상|Chancellor|丞相|宰相
앞 천|Front cloth|前布|前布
재상 관|Chancellor crown|丞相冠|宰相の冠
의원|Physician|医师|医者
병|Gourd|葫芦|瓶
병 띠|Gourd strap|葫芦带|瓶の帯
의원 두건|Physician hood|医师头巾|医者の頭巾
검은 곤룡포|Black emperor robe|黑色龙袍|黒い龍袍
곤룡포|Emperor robe|衮服|袞服
금 단과 무늬|Gold hem, pattern|金边和花纹|金の縁と模様
붉은 속치마|Red underskirt|红衬裙|赤い下スカート
금테와 금판|Gold rim, plate|金边和金板|金の縁と金板
구슬 줄|Bead strings|旒珠|玉すだれ
검은 곤룡포 관|Black emperor robe crown|黑色龙袍冠|黒い龍袍の冠
노란 용포|Yellow emperor robe|黄色龙袍|黄色い龍袍
용포|Dragon robe|龙袍|龍袍
구름 줄|Cloud lines|云纹线|雲の線
구름 바탕|Cloud base|云纹底|雲の下地
흰 줄|White lines|白线|白い線
노란 용포 관|Yellow emperor robe crown|黄色龙袍冠|黄色い龍袍の冠
노란 도사|Yellow taoist|黄袍道士|黄衣の道士
깃과 단|Collar and hem|衣领和边|襟と縁
단|Hem|边|縁取り
노란 도사 두건|Yellow taoist hood|黄袍道士头巾|黄衣の道士の頭巾
흰 도사|White taoist|白袍道士|白衣の道士
어깨에 두른 천|Shoulder cloth|披肩布|肩の布
흰 도사 두건|White taoist hood|白袍道士头巾|白衣の道士の頭巾
흰 책사|White strategist|白衣谋士|白衣の軍師
학창의|Crane robe|鹤氅|鶴氅
옆 천|Side cloth|侧布|脇の布
하늘색 띠|Sky blue sash|天蓝带|空色の帯
별 장식|Star trim|星饰|星飾り
흰 책사 관|White strategist crown|白衣谋士冠|白衣の軍師の冠
옥색 책사|Teal strategist|青衣谋士|青緑の軍師
옥색 소매|Teal sleeves|青绿袖|青緑の袖
붉은 보석|Red jewel|红玉石|紅玉
옥색 책사 관|Teal strategist crown|青衣谋士冠|青緑の軍師の冠
황건적 농민|Turban farmer|黄巾农民|黄巾の農民
속옷 줄|Undergarment lines|内衣线|下着の線
감개 천|Wrap cloth|缠布|巻き布
감개 줄|Wrap stripes|缠布线|巻き布の線
황건적 농민 두건|Turban farmer hood|黄巾农民头巾|黄巾の農民の頭巾
갈색 황건적|Brown turban rebel|褐衣黄巾|茶色の黄巾兵
깃과 소매 끝, 허리띠|Collar, cuffs, belt|领、袖口和腰带|襟と袖口と帯
가슴 천|Chest cloth|胸布|胸当て布
갈색 황건적 두건|Brown turban rebel hood|褐衣黄巾头巾|茶色の黄巾兵の頭巾
황건적 두목|Turban leader|黄巾头目|黄巾の頭目
어깨 가죽과 허리띠|Shoulder hide, belt|肩皮和腰带|肩革と帯
황건적 두목 두건|Turban leader hood|黄巾头目头巾|黄巾の頭目の頭巾
갈색 등갑병|Brown rattan soldier|褐色藤甲兵|茶色の藤甲兵
등나무 틈과 허리띠|Rattan gaps, belt|藤缝和腰带|藤の隙間と帯
등나무 줄기|Rattan|藤条|藤
등나무 틈|Rattan gaps|藤缝|藤の隙間
테|Rim|框|枠
갈색 등갑병 투구|Brown rattan soldier helmet|褐色藤甲兵头盔|茶色の藤甲兵の兜
금빛 등갑병|Golden rattan soldier|金色藤甲兵|金色の藤甲兵
허리띠와 매듭|Belt and knot|腰带和结|帯と結び目
등나무 틈과 안쪽|Rattan gaps, lining|藤缝和内里|藤の隙間と裏
테와 살|Rim and ribs|框和骨|枠と骨
금빛 등갑병 투구|Golden rattan soldier helmet|金色藤甲兵头盔|金色の藤甲兵の兜
등갑병 대장|Rattan captain|藤甲兵队长|藤甲兵の隊長
등나무 줄기와 어깨|Rattan, shoulders|藤条和肩|藤と肩
짚 허리띠|Straw belt|草腰带|わらの帯
등나무 줄기와 장식|Rattan and trim|藤条和饰|藤と飾り
등갑병 대장 투구|Rattan captain helmet|藤甲兵队长头盔|藤甲兵の隊長の兜
흰 겉옷 기사|White knight|白袍骑士|白い騎士
흰 겉옷|White surcoat|白罩袍|白いサーコート
사슬 무늬와 선|Mail pattern, lines|锁纹和线|鎖模様と線
사슬 장갑|Mail gloves|锁甲手套|鎖の手袋
가죽 끈|Leather cord|皮绳|革ひも
사슬 신발|Mail shoes|锁甲鞋|鎖の靴
흰 겉옷 기사 투구|White knight helmet|白袍骑士头盔|白い騎士の兜
빨강 노랑 병사|Two-colour soldier|红黄士兵|赤黄の兵士
빨강 겉옷|Red surcoat|红罩袍|赤いサーコート
노랑 겉옷|Yellow surcoat|黄罩袍|黄色いサーコート
사슬 두건|Mail hood|锁甲头巾|鎖頭巾
사슬 무늬|Mail pattern|锁纹|鎖模様
얼굴 테|Face rim|面部边框|顔の縁
빨강 노랑 병사 투구|Two-colour soldier helmet|红黄士兵头盔|赤黄の兵士の兜
노르만 병사|Norman soldier|诺曼士兵|ノルマン兵
노르만 병사 투구|Norman soldier helmet|诺曼士兵头盔|ノルマン兵の兜
누비 갑옷 보병|Gambeson soldier|棉甲步兵|ギャンベソン兵
누비 천|Quilted cloth|绗缝布|刺し子
바느질 선|Stitching|缝线|縫い目
쇠 어깨판|Metal shoulders|铁肩甲|鉄の肩当て
누비 천과 버클|Quilting and buckles|绗缝布和扣|刺し子とバックル
장화 목|Boot tops|靴筒|長靴の筒
투구와 두건|Helmet and hood|头盔和头巾|兜と頭巾
턱끈|Chin strap|下巴带|あごひも
누비 갑옷 보병 투구|Gambeson soldier helmet|棉甲步兵头盔|ギャンベソン兵の兜
브리건딘 병사|Brigandine soldier|布面甲士兵|ブリガンダイン兵
파랑 기사|Blue knight|蓝袍骑士|青い騎士
파랑 겉옷|Blue surcoat|蓝罩袍|青いサーコート
사슬과 어두운 선|Mail and dark lines|锁甲和深色线|鎖と暗い線
쇠|Metal|铁甲|鉄
짙은 쇠|Dark metal|深色铁|濃い鉄
쇠 장갑|Metal gloves|铁手套|鉄の手袋
쇠 신발|Metal shoes|铁鞋|鉄の靴
파랑 기사 투구|Blue knight helmet|蓝袍骑士头盔|青い騎士の兜
고딕 판금|Gothic plate|哥特板甲|ゴシック板金
판금|Plate|板甲|板金
검은 속옷|Black undergarment|黑内衣|黒い下着
고딕 판금 투구|Gothic plate helmet|哥特板甲头盔|ゴシック板金の兜
밀라노 판금|Milanese plate|米兰板甲|ミラノ板金
밀라노 판금 투구|Milanese plate helmet|米兰板甲头盔|ミラノ板金の兜
붉은 십자 기사|Red cross knight|红十字骑士|赤十字の騎士
십자와 줄|Cross and stripes|十字和条纹|十字と線
사슬과 쇠|Mail and metal|锁甲和铁|鎖と鉄
붉은 십자 기사 투구|Red cross knight helmet|红十字骑士头盔|赤十字の騎士の兜
검은 망토 기사|Black cloak knight|黑袍骑士|黒衣の騎士
가장자리|Edges|边缘|縁
천 두건|Cloth hood|布头巾|布の頭巾
검은 망토 기사 투구|Black cloak knight helmet|黑袍骑士头盔|黒衣の騎士の兜
검은 십자 기사|Black cross knight|黑十字骑士|黒十字の騎士
검은 십자 기사 투구|Black cross knight helmet|黑十字骑士头盔|黒十字の騎士の兜
십자군 종자|Squire|侍从|従者
십자군 종자 두건|Squire hood|侍从头巾|従者の頭巾
녹색 외투 전사|Green coat warrior|绿袍战士|緑衣の戦士
외투|Overcoat|外套|外套
갑옷 속|Under armour|甲内衬|鎧の内側
작은 쇠판|Small plates|小铁片|小札
허리천|Waist cloth|腰布|腰布
터번|Turban|缠头巾|ターバン
천 주름|Cloth folds|布褶|布のひだ
가운데 쇠 투구|Metal cap|中央铁盔|中央の鉄兜
녹색 외투 전사 투구|Green coat warrior helmet|绿袍战士头盔|緑衣の戦士の兜
노란 외투 호위병|Yellow coat guard|黄袍护卫|黄衣の護衛
붉은 띠|Red sash|红带|赤い帯
흰 목도리|White scarf|白围巾|白い襟巻き
무늬와 선|Pattern and lines|花纹和线|模様と線
붉은 허리천|Red waist cloth|红腰布|赤い腰布
붉은 모자|Red cap|红帽|赤い帽子
노란 외투 호위병 터번|Yellow coat guard turban|黄袍护卫头巾帽|黄衣の護衛のターバン
남색 누비 전사|Navy quilt warrior|藏青棉甲战士|紺の刺し子戦士
소매 끝과 고리|Cuffs and rings|袖口和环|袖口と輪
남색 누비 전사 투구|Navy quilt warrior helmet|藏青棉甲战士头盔|紺の刺し子戦士の兜
붉은 외투 지휘관|Red coat commander|红袍指挥官|赤衣の指揮官
작은 금판|Small gold plates|小金片|小さな金板
사슬 드림과 선|Mail drape, lines|锁甲垂帘和线|鎖のしころと線
붉은 외투 지휘관 투구|Red coat commander helmet|红袍指挥官头盔|赤衣の指揮官の兜
남색 사무라이|Navy samurai|藏青武士|紺の侍
어두운 선과 가죽|Dark lines, leather|深色线和皮革|暗い線と革
쇠판|Metal plates|铁片|鉄板
정강이받이와 신발|Shin guards, shoes|护胫和鞋|すね当てと靴
짚신 바닥|Straw soles|草鞋底|わらじの底
남색 사무라이 투구|Navy samurai helmet|藏青武士头盔|紺の侍の兜
검은 사무라이|Black samurai|黑甲武士|黒の侍
검은 사무라이 투구|Black samurai helmet|黑甲武士头盔|黒の侍の兜
초록 사무라이|Green samurai|绿甲武士|緑の侍
평상복 사무라이|Kimono samurai|和服武士|着物の侍
기모노|Kimono|和服|着物
기모노 선과 안쪽|Kimono lines, lining|和服线和内里|着物の線と裏
속깃|Inner collar|内领|半襟
하카마|Hakama|袴|袴
옆트임 속 옷|Side slit lining|侧衩内衣|脇あきの中着
나무 바닥|Wooden soles|木底|木の底
버선 선|Sock lines|布袜线|足袋の線
붉은 두정갑|Red Joseon armour|朝鲜红甲|朝鮮の赤い鎧
허리띠와 소매 안|Belt and cuffs|腰带和袖里|帯と袖の内側
못과 쇠 장식|Studs, metal trim|铆钉和铁饰|鋲と金具
겉옷 자락|Coat skirt|外袍下摆|上衣のすそ
못|Studs|铆钉|鋲
드림과 상모|Neck guard, plume|护颈和缨|しころと房
붉은 두정갑 투구|Red Joseon armour helmet|朝鲜红甲头盔|朝鮮の赤い鎧の兜
남색 두정갑|Navy Joseon armour|朝鲜蓝甲|朝鮮の紺の鎧
못과 팔 가리개|Studs, arm guards|铆钉和护臂|鋲と腕当て
조선 미늘 갑옷|Joseon lamellar|朝鲜札甲|朝鮮の小札鎧
속옷과 허리띠|Undergarment, belt|内衣和腰带|下着と帯
쇠판 바탕|Plate base|铁片底|鉄板の下地
끈과 테두리|Cords and trim|绳和边|ひもと縁
주름치마|Pleated skirt|百褶裙|ひだスカート
쇠판 바탕과 바지|Plate base, pants|铁片底和裤|鉄板の下地とパンツ
상모와 끈|Plume and cords|缨和绳|房とひも
쇠 장식과 쇠판|Metal trim, plates|铁饰和铁片|金具と鉄板
조선 미늘 갑옷 투구|Joseon lamellar helmet|朝鲜札甲头盔|朝鮮の小札鎧の兜
푸른 철릭|Blue cheollik|蓝色帖里|青いチョルリク
철릭|Cheollik|帖里|チョルリク
선과 고름|Lines and ties|线和衣带|線と結びひも
실띠|Cord belt|丝绦|組ひも帯
철릭 치마|Cheollik skirt|帖里裙|チョルリクのすそ
주름 선과 바지|Pleats and pants|褶线和裤|ひだの線とパンツ
전립|Felt hat|毡帽|戦笠
상모와 테두리|Plume and trim|缨和边|房と縁
구슬과 금띠|Beads, gold band|珠和金带|玉と金帯
푸른 철릭 전립|Blue cheollik felt hat|蓝色帖里毡帽|青いチョルリクの戦笠
남색 닌자|Navy ninja|藏青忍者|紺の忍者
허리띠와 선|Belt and lines|腰带和线|帯と線
손등 가리개 끈|Hand guard cords|护手绳|手甲のひも
각반과 버선|Leg wraps, socks|绑腿和布袜|脚絆と足袋
감은 선|Wrap lines|缠绕线|巻き線
눈 테와 주름|Eye rim, folds|眼框和褶|目元の縁とひだ
남색 닌자 두건|Navy ninja hood|藏青忍者头巾|紺の忍者の頭巾
검은 닌자|Black ninja|黑忍者|黒の忍者
조끼와 사슬 무늬|Vest, mail pattern|背心和锁纹|ベストと鎖模様
사슬 옷 바탕과 선|Mail base, lines|锁衣底和线|鎖着の下地と線
가죽 어깨판과 끈|Leather shoulders|皮肩甲和绳|革の肩当てとひも
허리띠와 팔 끈|Belt, arm cords|腰带和臂绳|帯と腕のひも
선과 못|Lines and studs|线和铆钉|線と鋲
검은 닌자 머리띠|Black ninja headband|黑忍者头带|黒の忍者の鉢巻き
보라 쿠노이치|Purple kunoichi|紫色女忍者|紫のくノ一
겹옷|Wrap top|交领衣|重ね着
망사와 속옷|Mesh, underwear|网纱和内衣|網と下着
손등 가리개|Hand guards|护手|手甲
치마 자락|Skirt hem|裙摆|スカートのすそ
망사와 속바지|Mesh, shorts|网纱和短裤|網と短パン
각반|Leg wraps|绑腿|脚絆
버선과 선|Socks and lines|布袜和线|足袋と線
붉은 띠 쿠노이치|Red sash kunoichi|红带女忍者|赤帯のくノ一
치마의 띠|Skirt sash|裙带|スカートの帯
국왕|King|国王|国王
망토 안과 깃|Cape lining, crest|披风内里和缨|マント裏と飾り
흰 털|White fur|白毛皮|白い毛皮
옷자락|Coat tails|衣摆|すそ
왕관|Crown|王冠|王冠
빨간 보석|Red gem|红宝石|赤い宝石
청록 보석|Teal gem|青色宝石|青緑の宝石
국왕 왕관|King crown|国王王冠|国王の王冠
왕비|Queen|王后|王妃
드레스|Dress|礼裙|ドレス
어깨 망토|Shoulder cape|短披肩|肩マント
드레스 치마|Dress skirt|礼裙裙摆|ドレスのスカート
작은 왕관|Small crown|小王冠|小さな王冠
왕비 왕관|Queen crown|王后王冠|王妃の王冠
공주|Princess|公主|姫
드레스 몸판|Bodice|礼裙上身|ドレスの身頃
리본과 깃|Ribbon and collar|丝带和衣领|リボンと襟
볼록 소매|Puff sleeves|泡泡袖|パフスリーブ
브로치 테|Brooch rim|胸针边|ブローチの縁
치마 선|Skirt lines|裙线|スカートの線
겉자락|Overskirt|外裙摆|オーバースカート
티아라|Tiara|小头冠|ティアラ
하트 보석|Heart gem|心形宝石|ハートの宝石
공주 티아라|Princess tiara|公主头冠|姫のティアラ
왕자|Prince|王子|王子
예복|Formal wear|礼服|礼服
파란 천과 망토|Blue cloth, cape|蓝布和披风|青い布とマント
바지와 옷자락|Pants and tails|裤子和衣摆|パンツとすそ
파란 선|Blue lines|蓝线|青い線
금 머리띠|Gold circlet|金发箍|金の額飾り
왕자 머리띠|Prince headband|王子头带|王子の鉢巻き
돌창|Stone spear|石矛|石槍
로마 투창|Roman javelin|罗马标枪|ローマの投げ槍
로마 사각방패|Roman shield|罗马方盾|ローマの大盾
돌날|Stone blade|石刃|石の刃
사막 유목민|Desert nomad|沙漠游牧民|砂漠の遊牧民
사막 유목민 두건|Desert nomad hood|沙漠游牧民兜帽|砂漠の遊牧民のフード
물지기|Water keeper|守水人|水守り
물지기 터번|Water keeper turban|守水人缠头巾|水守りのターバン
모래바람 라이더|Dust rider|沙尘骑手|砂嵐ライダー
모래바람 라이더 머릿수건|Dust rider headscarf|沙尘骑手头巾|砂嵐ライダーのスカーフ
유물 사제|Relic priest|遗物祭司|遺物の司祭
유물 사제 머리띠|Relic priest headband|遗物祭司头环|遺物の司祭のヘッドバンド
사막 정찰병|Desert scout|沙漠侦察兵|砂漠の斥候
사막 정찰병 모자|Desert scout hat|沙漠侦察兵帽子|砂漠の斥候の帽子
신호 사냥꾼|Signal hunter|信号猎人|信号ハンター
신호 사냥꾼 헤드셋|Signal hunter headset|信号猎人耳机|信号ハンターのヘッドセット
기계팔 용병|Metal-arm mercenary|机械臂佣兵|機械腕の傭兵
기계팔 용병 고글|Metal-arm mercenary visor|机械臂佣兵护目镜|機械腕の傭兵のバイザー
거리의 의무관|Street medic|街头医官|街の衛生兵
거리의 의무관 두건|Street medic hood|街头医官兜帽|街の衛生兵のフード
폐허 배달꾼|Ruins courier|废墟快递员|廃墟の配達人
폐허 배달꾼 헬멧|Ruins courier helmet|废墟快递员头盔|廃墟の配達人のヘルメット
폐허 해커|Ruins hacker|废墟黑客|廃墟のハッカー
폐허 해커 후드|Ruins hacker hood|废墟黑客兜帽|廃墟のハッカーのフード
황무지 운전사|Wasteland driver|荒野司机|荒野の運転手
황무지 운전사 고글|Wasteland driver goggles|荒野司机护目镜|荒野の運転手のゴーグル
마을 경비|Town guard|村镇守卫|村の警備兵
마을 경비 투구|Town guard helmet|村镇守卫头盔|村の警備兵の兜
고철 정비사|Scrap mechanic|废铁机械师|スクラップ整備士
고철 정비사 용접 가면|Scrap mechanic welding mask|废铁机械师焊接面罩|スクラップ整備士の溶接面
황무지 바이커|Wasteland biker|荒野机车手|荒野のバイカー
황무지 바이커 헬멧|Wasteland biker helmet|荒野机车手头盔|荒野のバイカーのヘルメット
무리의 두목|Gang boss|帮派头目|一味の頭目
무리의 두목 왕관|Gang boss crown|帮派头目王冠|一味の頭目の王冠
마스크와 누비 선|Mask and quilting|面罩和绗缝线|マスクとキルト線
허리띠와 누비 선|Belt and quilting|腰带和绗缝线|ベルトとキルト線
팔에 감은 천|Arm wraps|缠臂布|腕の巻き布
물통과 선|Water tank and trim|水箱和镶边|水タンクと縁取り
목도리|Scarf|围巾|マフラー
허리띠와 계기|Belt and gauge|腰带和仪表|ベルトと計器
태양광 판 테두리|Solar panel frame|太阳能板边框|ソーラーパネルの枠
태양광 판|Solar panel|太阳能板|ソーラーパネル
허리띠와 가방|Belt and bag|腰带和包|ベルトとバッグ
가죽 판|Leather plates|皮甲片|革の当て板
팔 띠|Arm bands|臂带|腕の帯
머릿수건|Headscarf|头巾|スカーフ
고글|Goggles|护目镜|ゴーグル
놋쇠 깃|Brass collar|黄铜领|真鍮の襟
목도리와 담요|Scarf and blanket|围巾和毯子|マフラーと毛布
배낭과 고리|Pack and rings|背包和扣环|リュックと留め具
손목 장치|Wrist device|腕部装置|腕の端末
안감과 주름|Lining and folds|里衬和褶皱|裏地としわ
덧댄 천|Patches|补丁|当て布
목도리와 무전기 판|Scarf and radio panel|围巾和电台面板|マフラーと無線機の板
코트|Coat|大衣|コート
속옷과 안감|Undershirt and lining|内衣和里衬|インナーと裏地
기계팔|Mechanical arm|机械臂|機械の腕
관절|Joints|关节|関節
방호복|Protective suit|防护服|防護服
마스크와 허리띠|Mask and belt|面罩和腰带|マスクとベルト
약병|Vials|药瓶|薬瓶
단과 주머니 선|Hem and pocket lines|下摆和口袋线|裾とポケットの線
가방과 끈|Bag and straps|背包和背带|バッグとベルト
버클과 이름표|Buckles and tags|搭扣和标签|バックルとタグ
무릎 보호대|Knee pads|护膝|膝当て
주머니 덮개|Pocket flaps|口袋盖|ポケットの蓋
긁힌 자국|Scratches|划痕|引っかき傷
지퍼와 쇠 장식|Zipper and metal|拉链和金属件|ジッパーと金具
허벅지 띠|Thigh straps|大腿绑带|太ももの帯
해진 자국|Frayed marks|磨破痕迹|擦り切れ
마스크와 안감|Mask and lining|面罩和里衬|マスクと裏地
가죽 재킷|Leather jacket|皮夹克|革ジャケット
어깨 가죽 띠|Leather shoulder strap|肩部皮带|肩の革帯
사슬과 버클|Chain and buckle|链条和搭扣|鎖とバックル
무릎 가죽|Leather knee patches|膝部皮革|膝の革
팔 보호대|Arm guards|护臂|腕当て
쇠 앞코|Steel toe caps|钢鞋头|鉄のつま先
고글 테|Goggle frames|护目镜框|ゴーグルの枠
등불과 징|Lantern and studs|提灯和铆钉|ランタンと鋲
표지판 갑옷|Road sign armor|路牌铠甲|標識の鎧
밧줄|Rope|绳子|縄
밧줄 꼬임|Rope strands|绳股|縄のより目
녹|Rust|锈迹|錆
작업복|Overalls|工装|作業着
끈과 선|Straps and lines|绑带和线|ベルトと線
공구와 덧댄 천|Tools and patches|工具和补丁|工具と当て布
공구 주머니|Tool pouch|工具包|工具袋
용접 가면|Welding mask|焊接面罩|溶接面
끈과 안쪽|Strap and inside|绑带和内侧|ベルトと内側
창 테두리|Window frame|视窗边框|窓の枠
안감과 지퍼|Lining and zipper|里衬和拉链|裏地とジッパー
털 깃|Fur collar|毛领|毛皮の襟
쇠 장식|Metal trim|金属装饰|金具
안쪽과 녹|Inside and rust|内侧和锈迹|内側と錆
볏과 등|Crest and lamp|冠饰和灯|とさかとランプ
등 유리|Lamp glass|灯罩玻璃|ランプのガラス
털 깃과 톱니|Fur collar and gears|毛领和齿轮|毛皮の襟と歯車
팔과 어깨 보호대|Arm and shoulder guards|护臂和护肩|腕と肩の当て板
손등 쇠판|Hand plates|手背铁板|手の甲の鉄板
";
    }
}
