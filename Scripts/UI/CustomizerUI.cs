using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SDCharacterBuilder
{
    /// <summary>Fills the Canvas from the catalog. Layout and looks live in the scene objects and templates.</summary>
    public class CustomizerUI : MonoBehaviour
    {
        class Tab
        {
            public int group; public string label; public SlotId[] slots; public CharacterView.Shot shot;
            public Tab(int g, string l, CharacterView.Shot s, params SlotId[] ids) { group = g; label = l; shot = s; slots = ids; }
        }

        /// <summary>The number of this tool, shown at the bottom left. Keep it the same as on the store page.</summary>
        public const string Version = "0.2.6";

        const string SaveTab = "저장", FightTab = "전투";
        const float TailYaw = 125f;        // tails are hidden behind the body from the front

        static readonly string[] Groups = { "머리", "바디", "의상", "장비", "동작" };
        const int Head = 0, Body = 1, Clothes = 2, Gear = 3, Act = 4, NoGroup = -1;

        static readonly Tab[] AllTabs =
        {
            new Tab(Head, "헤어", CharacterView.Shot.Body, SlotId.HairFront, SlotId.HairSide, SlotId.HairBack, SlotId.HairTail, SlotId.HairTie, SlotId.HairExtra, SlotId.HairBase),
            new Tab(Head, "눈", CharacterView.Shot.Face, SlotId.Eyes),
            new Tab(Head, "눈썹", CharacterView.Shot.Face, SlotId.EyeBrow),
            new Tab(Head, "입", CharacterView.Shot.Face, SlotId.Mouth),
            new Tab(Head, "홍조", CharacterView.Shot.Face, SlotId.Blush),
            new Tab(Head, "수염", CharacterView.Shot.Face, SlotId.Mustache, SlotId.Beard),
            new Tab(Head, "귀", CharacterView.Shot.Body, SlotId.EarSide, SlotId.EarTop),
            new Tab(Head, "뿔", CharacterView.Shot.Body, SlotId.Horn),
            new Tab(Body, "몸", CharacterView.Shot.Body),
            new Tab(Body, "날개", CharacterView.Shot.Body, SlotId.Wing),
            new Tab(Body, "꼬리", CharacterView.Shot.Body, SlotId.Tail),
            new Tab(Clothes, "모자", CharacterView.Shot.Body, SlotId.Hat),
            new Tab(Clothes, "상의", CharacterView.Shot.Body, SlotId.Upper),
            new Tab(Clothes, "하의", CharacterView.Shot.Body, SlotId.Lower),
            new Tab(Clothes, "장갑", CharacterView.Shot.Body, SlotId.Hands),
            new Tab(Clothes, "신발", CharacterView.Shot.Feet, SlotId.Shoes),
            new Tab(Clothes, "기본", CharacterView.Shot.Body, SlotId.Inner),
            // These stay in sight while they have no parts yet.
            new Tab(Gear, "왼손", CharacterView.Shot.Body, SlotId.HandLeft),
            new Tab(Gear, "오른손", CharacterView.Shot.Body, SlotId.HandRight),
            new Tab(Gear, "등", CharacterView.Shot.Body, SlotId.Back),
            new Tab(Gear, "허리", CharacterView.Shot.Body, SlotId.Waist),
            new Tab(Act, "일상", CharacterView.Shot.Body),
            new Tab(Act, FightTab, CharacterView.Shot.Body),
            new Tab(NoGroup, SaveTab, CharacterView.Shot.Body),
        };

        static readonly Dictionary<string, string> ChannelLabels = new Dictionary<string, string>
        {
            {"Face","피부"},{"Swimsuit","기본 의상"},{"Hair","머리카락"},{"HairTie","머리끈"},{"EyeBrowAndlash","속눈썹"},{"EyeBrow","눈썹"},{"EyelidLine","눈꺼풀 선"},
            {"Sclera","흰자"},{CharacterCustomizer.Mustache,"콧수염"},{CharacterCustomizer.Beard,"턱수염"},{"BeardTie","수염 끈"},{"Blush","홍조"},{"Horn","뿔"},{"HornAccent","뿔 포인트"},{"MechLight","기계 밝은 부분"},{"MechDark","기계 어두운 부분"},
            {"MechLamp","램프"},{"EarFur","귀 털"},{"EarInner","귀 안쪽"},{"EarAccent","귀 포인트"},{"WingMain","날개"},{"WingSub","날개 보조"},
            {"WingLine","날개 선"},{"WingMembrane","날개 막"},{"WingAccent","날개 포인트"},{"TailMain","꼬리"},{"TailSub","꼬리 보조"},{"TailAccent","꼬리 포인트"},
            {"ShoeMain","신발 색1"},{"ShoeSub","신발 색2"},{"ShoeLace","신발 끈색"},
        };

        static readonly string[] SkinColors = { "#FFE9DC", "#FBD9C6", "#F0C2A6", "#DDA27F", "#B97C5A", "#8A573D", "#C9D6F2", "#BFE3C4", "#BCCBA9" };
        static readonly string[] HairColors = { "#2B2630", "#6B4433", "#B97A45", "#F7CD63", "#F4EDE4", "#A9B0C2", "#E8587A", "#FF9FC2", "#8E6AD8", "#4C7BE8", "#55C7DE", "#5DBB7A" };
        static readonly string[] AnyColors = { "#FFFFFF", "#9AA0B0", "#2B2A3A", "#E5484D", "#FF8A3D", "#FFC93D", "#5DBB7A", "#3FC1C9", "#4C7BE8", "#8E6AD8", "#FF8FB8", "#7A4B35" };
        const string DemonWhite = "#17101C";
        static readonly string[] BlushColors = { "#FF8A8A", "#FF6B7F", "#FF9FB8", "#FF9A6B", "#E0707F", "#C98AE0" };
        static readonly string[] ExpressionLabels = { "기본", "웃음", "말하기", "슬픔", "눈 감기", "> <", "놀람" };

        [SerializeField] CharacterCustomizer character;
        [SerializeField] CharacterView view;
        [SerializeField] RectTransform tabBar, content, expressionBar, viewBar, genderBar, groupBar, languageBar;
        [SerializeField] ScrollRect scroll;
        [SerializeField] Text polygonText;
        [SerializeField] Button randomButton, resetButton, saveButton;
        [Header("Templates (inactive)")]
        [SerializeField] Button tabTemplate;
        [SerializeField] Button chipTemplate;
        [SerializeField] Text titleTemplate;
        [SerializeField] RectTransform gridTemplate;
        [SerializeField] Button cardTemplate;
        [SerializeField] RectTransform swatchRowTemplate;
        [SerializeField] Button swatchTemplate;
        [SerializeField] RectTransform sliderTemplate;
        [SerializeField] RectTransform hexTemplate;
        [SerializeField] Button buttonTemplate;
        [Header("Fonts for languages the usual ones cannot write")]
        [SerializeField] Font chineseFont;
        [SerializeField] Font japaneseFont;
        [Header("Colours")]
        [SerializeField] Color accent = new Color(0.36f, 0.48f, 0.98f);
        [SerializeField] Color ink = new Color(0.18f, 0.21f, 0.33f);
        [SerializeField] Color plain = Color.white;

        readonly List<Tab> tabs = new List<Tab>();
        int current;
        readonly int[] lastOf = { -1, -1, -1, -1, -1 };      // the page each group was left on
        int shownGroup;
        string openPicker;
        bool dirty;
        const string DefaultName = "내 캐릭터";
        string fileName, message = "";
        bool askDelete;
        readonly Dictionary<Text, string> fixedTexts = new Dictionary<Text, string>();      // texts that stay, with their Korean
        Font medium, bold;
        bool languagesOpen;

        void Start()
        {
            medium = tabTemplate.GetComponentInChildren<Text>(true).font;
            bold = titleTemplate.font;
            fileName = Words.T(DefaultName);
            foreach (var t in AllTexts()) if (Words.Has(t.text)) fixedTexts[t] = t.text;
            foreach (var t in AllTabs)
            {
                bool any = t.slots.Length == 0;
                foreach (var s in t.slots) { var d = character.Catalog.Find(s); any |= d != null && (d.modules.Count > 0 || t.group == Gear); }
                if (any) tabs.Add(t);
            }
            for (int i = 0; i < tabs.Count; i++)
            {
                int n = i;
                if (tabs[i].group == NoGroup) { saveButton.onClick.AddListener(() => Open(n)); continue; }
                Fixed(tabTemplate, tabBar, tabs[i].label).onClick.AddListener(() => Open(n));
                if (lastOf[tabs[i].group] < 0) lastOf[tabs[i].group] = n;
            }
            for (int i = 0; i < Groups.Length; i++)
            {
                int n = i;
                Fixed(tabTemplate, groupBar, Groups[i]).onClick.AddListener(() => Open(lastOf[n]));
            }
            for (int i = 0; i < ExpressionLabels.Length; i++)
            {
                string shape = CharacterCustomizer.ExpressionShapes[i];
                Fixed(chipTemplate, expressionBar, ExpressionLabels[i]).onClick.AddListener(() => character.SetExpression(shape));
            }
            Fixed(chipTemplate, viewBar, "전신").onClick.AddListener(() => Look(CharacterView.Shot.Body));
            Fixed(chipTemplate, viewBar, "얼굴").onClick.AddListener(() => Look(CharacterView.Shot.Face));
            if (character.Catalog.vinylShader)
            {
                Fixed(chipTemplate, viewBar, "부드럽게").onClick.AddListener(() => character.Vinyl = !character.Vinyl);
                viewBar.offsetMin += Vector2.left * 116;      // room for the third button
            }
            Fixed(chipTemplate, genderBar, "여자").onClick.AddListener(() => character.Male = false);
            Fixed(chipTemplate, genderBar, "남자").onClick.AddListener(() => character.Male = true);
            Spawn(chipTemplate, languageBar, "").onClick.AddListener(() => { languagesOpen = !languagesOpen; ShowLanguages(); });
            for (int i = 0; i < Words.Names.Length; i++)
            {
                var l = (Language)i;
                Spawn(chipTemplate, languageBar, Words.Names[i]).onClick.AddListener(() => SetLanguage(l));
            }
            ShowVersion();
            Relabel();
            randomButton.onClick.AddListener(character.Randomize);
            resetButton.onClick.AddListener(() => { openPicker = null; view.Yaw = 0; character.ResetAll(); });
            character.Changed += MarkDirty;
            Open(0);
        }

        void OnDestroy() { if (character) character.Changed -= MarkDirty; }

        void MarkDirty() => dirty = true;

        // ---------------------------------------------------------------- language

        public void SetLanguage(Language l)
        {
            bool unnamed = fileName == Words.T(DefaultName);
            Words.Current = l;
            if (unnamed) fileName = Words.T(DefaultName);
            languagesOpen = false; message = ""; askDelete = false;
            Relabel();
            dirty = true;
        }

        Text[] AllTexts() => content.GetComponentInParent<Canvas>().rootCanvas.GetComponentsInChildren<Text>(true);

        Button Fixed(Button template, Transform parent, string korean)
        {
            var b = Spawn(template, parent, korean);
            fixedTexts[b.GetComponentInChildren<Text>(true)] = korean;
            return b;
        }

        // Everything that is not built anew with each page: bars, buttons and the templates.
        void Relabel()
        {
            var other = Words.Current == Language.Chinese ? chineseFont : Words.Current == Language.Japanese ? japaneseFont : null;
            foreach (var t in AllTexts())
            {
                bool heavy = t.font == bold || t.fontStyle == FontStyle.Bold;
                t.font = other ? other : heavy ? bold : medium;
                t.fontStyle = other && heavy ? FontStyle.Bold : FontStyle.Normal;
                if (fixedTexts.TryGetValue(t, out var korean)) { t.text = Words.T(korean); Fit(t); }
            }
            ShowLanguages();
        }

        void ShowLanguages()
        {
            for (int i = 0; i < languageBar.childCount; i++)
            {
                var b = languageBar.GetChild(i).GetComponent<Button>();
                b.gameObject.SetActive(i == 0 || languagesOpen);
                if (i == 0) b.GetComponentInChildren<Text>().text = Words.Names[(int)Words.Current] + (languagesOpen ? " ▲" : " ▼");
                Paint(b, i > 0 && i - 1 == (int)Words.Current);
            }
        }

        // Korean fits as drawn, except on the cards. Longer words get smaller, or break into two lines, inside buttons and slider rows.
        static void Fit(Text t, bool card = false)
        {
            if (!t.GetComponentInParent<Button>(true) && t.alignment != TextAnchor.MiddleLeft) return;
            bool on = card || Words.Current != Language.Korean;
            t.resizeTextForBestFit = on;
            t.resizeTextMinSize = 12; t.resizeTextMaxSize = t.fontSize;
            t.horizontalOverflow = on ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = on ? VerticalWrapMode.Truncate : VerticalWrapMode.Overflow;
        }

        // Not Application.version: in the project of someone who uses this tool that is the number of their own game.
        void ShowVersion()
        {
            if (!polygonText) return;
            var t = Spawn(polygonText, polygonText.transform.parent);
            t.name = "Version";
            t.text = "v" + Version;
            t.fontSize = 18;
            t.alignment = TextAnchor.LowerLeft;
            t.color = new Color(ink.r, ink.g, ink.b, 0.75f);
            var r = t.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
            r.anchoredPosition = new Vector2(48f, 8f);      // in line with the title, under the expression buttons
            r.sizeDelta = new Vector2(200f, 26f);
        }

        void LateUpdate()
        {
            if (!dirty) return;
            dirty = false;
            Rebuild();
        }

        void Look(CharacterView.Shot shot) { view.Focus(shot); dirty = true; }

        public int TabCount => tabs.Count;

        public void Open(int index)
        {
            bool wasTail = Array.IndexOf(tabs[current].slots, SlotId.Tail) >= 0, isTail = Array.IndexOf(tabs[index].slots, SlotId.Tail) >= 0;
            if (isTail && !wasTail && view.Yaw == 0) view.Yaw = TailYaw;
            else if (wasTail && !isTail && view.Yaw == TailYaw) view.Yaw = 0;
            current = index;
            if (tabs[index].group == NoGroup && lent.Count > 0) Play(null);      // save what was chosen, not what a motion borrowed
            if (tabs[index].group != NoGroup) lastOf[tabs[index].group] = index;
            openPicker = null; message = ""; askDelete = false;
            view.Focus(tabs[index].shot);
            Rebuild();
            scroll.verticalNormalizedPosition = 1f;
        }

        // ---------------------------------------------------------------- content

        void Rebuild()
        {
            // While saving, the pages of the last group stay in reach.
            int group = tabs[current].group;
            if (group != NoGroup) shownGroup = group;
            for (int i = 0; i < tabBar.childCount; i++)
            {
                tabBar.GetChild(i).gameObject.SetActive(tabs[i].group == shownGroup);
                Paint(tabBar.GetChild(i).GetComponent<Button>(), i == current);
            }
            for (int i = 0; i < groupBar.childCount; i++) Paint(groupBar.GetChild(i).GetComponent<Button>(), i == group);
            saveButton.image.color = group == NoGroup ? accent : resetButton.image.color;
            saveButton.GetComponentInChildren<Text>().color = group == NoGroup ? Color.white : ink;
            for (int i = 0; i < expressionBar.childCount; i++)
                Paint(expressionBar.GetChild(i).GetComponent<Button>(), CharacterCustomizer.ExpressionShapes[i] == character.Expression);

            for (int i = 0; i < viewBar.childCount; i++) Paint(viewBar.GetChild(i).GetComponent<Button>(), i == 2 ? character.Vinyl : i == (int)view.Current);

            for (int i = 0; i < genderBar.childCount; i++) Paint(genderBar.GetChild(i).GetComponent<Button>(), i == (character.Male ? 1 : 0));

            if (polygonText) polygonText.text = Words.T("폴리곤: {0}", character.TriangleCount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture));

            for (int i = content.childCount - 1; i >= 0; i--)
            {
                var c = content.GetChild(i).gameObject;
                c.SetActive(false);
                c.transform.SetParent(null);
                Destroy(c);
            }

            var tab = tabs[current];
            if (tab.label == SaveTab) { Saves(); return; }
            if (tab.group == Act) { Motions(tab.label == FightTab); return; }
            bool hairTab = Array.IndexOf(tab.slots, SlotId.HairFront) >= 0;
            // The main colour of these tabs sits on top, the horn accent under the cards so that they stay in place.
            var shown = new List<string>();
            var hornChannels = Array.IndexOf(tab.slots, SlotId.Horn) >= 0 ? character.ChannelsOf(SlotId.Horn) : shown;
            if (hairTab) { Colors(CharacterCustomizer.Hair); shown.Add(CharacterCustomizer.Hair); }
            if (hornChannels.Contains("Horn")) { Colors("Horn"); shown.Add("Horn"); }
            if (Array.IndexOf(tab.slots, SlotId.Upper) >= 0 || Array.IndexOf(tab.slots, SlotId.Lower) >= 0) WornSlider();
            foreach (var id in tab.slots) Modules(id);
            if (hornChannels.Contains("HornAccent")) { Colors("HornAccent"); shown.Add("HornAccent"); }
            foreach (var id in tab.slots)
            {
                var sliders = character.SlidersOf(id);
                if (sliders.Count == 0) continue;
                Heading("{0} 조절", tab.slots.Length == 1 ? tab.label : character.Catalog.Find(id).label);
                foreach (var p in sliders) ShapeSlider(id, p);
                Spawn(buttonTemplate, content, "조절 되돌리기").onClick.AddListener(() => character.ClearShapes(id));
            }

            if (tab.slots.Length == 0)
            {
                Title("체형");
                foreach (var b in CharacterCustomizer.BodySliders) Slider(b.label, b.min, 1, character.GetBody(b.key), x => character.SetBody(b.key, x));
                Spawn(buttonTemplate, content, "체형 되돌리기").onClick.AddListener(character.ClearBody);
                Title("좀비");
                Spawn(buttonTemplate, content, "좀비로 만들기").onClick.AddListener(() => character.MakeZombie());
                Spawn(buttonTemplate, content, "원래대로").onClick.AddListener(() => character.MakeZombie(false));
                WornSlider();
                Title("자세");
                Slider("목 길이", 0, 1, character.Neck, x => character.Neck = x);
                Slider("팔 내리기", 0, 1, character.ArmsDown, x => character.ArmsDown = x);
            }

            if (Array.IndexOf(tab.slots, SlotId.Eyes) >= 0) Irises();

            var channels = new List<string>();
            if (tab.slots.Length == 0) channels = character.ChannelsOf(null);
            foreach (var id in tab.slots)
                foreach (var c in character.ChannelsOf(id)) if (!channels.Contains(c)) channels.Add(c);
            // Files list their materials in any order: main colour first, then the second, then the laces.
            int Order(string c) => c.EndsWith("Main") ? 0 : c.EndsWith("Sub") ? 1 : c.EndsWith("Accent") ? 2 : 3;
            if (channels.Exists(c => c.Contains("/"))) channels.Sort((a, b) => Order(a).CompareTo(Order(b)));
            if (channels.Remove(CharacterCustomizer.EyeWhite)) channels.Insert(0, CharacterCustomizer.EyeWhite);
            if (channels.Contains("ShoeMain")) { channels.Remove("ShoeMain"); channels.Insert(0, "ShoeMain"); }
            foreach (var c in channels)
            {
                // Skin belongs to the body tab.
                if (shown.Contains(c)) continue;
                if ((!ChannelLabels.ContainsKey(c) && character.OutfitColorName(c) == null) || (c == CharacterCustomizer.Skin && tab.slots.Length > 0)) continue;
                Colors(c);
            }
        }

        // Two buttons side by side below each heading; pressing the one that plays now stops it.
        void Motions(bool fight)
        {
            Title("동작 재생");
            var stop = Spawn(buttonTemplate, content, "정지");
            stop.interactable = character.Motion != "";
            stop.onClick.AddListener(() => Play(null));
            float width = content.rect.width - content.GetComponent<LayoutGroup>().padding.horizontal;
            GridLayoutGroup grid = null; string group = "";
            foreach (var m in character.Catalog.motions)
            {
                if (m.fight != fight) continue;
                if (!grid || m.group != group)
                {
                    group = m.group;
                    if (group != "") Title(group);
                    grid = new GameObject("Motions", typeof(RectTransform), typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
                    grid.transform.SetParent(content, false);
                    grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 2;
                    grid.spacing = new Vector2(14, 14);
                    grid.cellSize = new Vector2((width - 14) / 2, 68);
                }
                var b = Spawn(buttonTemplate, grid.transform, m.label);
                bool on = character.Motion == m.id;
                b.image.color = on ? accent : b.image.color;
                b.GetComponentInChildren<Text>().color = on ? Color.white : ink;
                b.onClick.AddListener(() => Play(on ? null : m));
            }
        }

        readonly Dictionary<SlotId, (int now, int before)> lent = new Dictionary<SlotId, (int now, int before)>();      // what the hands hold only for the motion

        // A motion with a weapon or tool gets it if the character holds nothing like it; afterwards the hands get their own things back.
        void Play(ModuleCatalog.Motion m)
        {
            foreach (var l in lent) if (character.GetEquipped(l.Key) == l.Value.now) character.Equip(l.Key, l.Value.before);
            lent.Clear();
            void Lend(SlotId hand, string item)
            {
                int i = item == "" ? -1 : character.Catalog.Find(hand).modules.FindIndex(x => x.id == item);
                if (i < 0) return;
                lent[hand] = (i, character.GetEquipped(hand));
                character.Equip(hand, i);
            }
            if (m != null && m.item != "")
            {
                var other = m.hand == SlotId.HandRight ? SlotId.HandLeft : SlotId.HandRight;
                if (!character.Holds(m.hand, m.item) && !character.Holds(other, m.item)) { Lend(m.hand, m.item); Lend(other, m.other); }
            }
            character.PlayMotion(m == null ? "" : m.id);
        }

        void Saves()
        {
            Title("이름");
            var row = Spawn(hexTemplate, content);
            row.Find("Preview").gameObject.SetActive(false);
            Say(row.GetComponentInChildren<Text>(), "캐릭터 이름");
            var box = row.GetComponentInChildren<InputField>();
            box.characterLimit = 20;
            box.SetTextWithoutNotify(fileName);
            box.onEndEdit.AddListener(x =>
            {
                x = CharacterPreset.CleanName(x);
                if (x != "") fileName = x;
                askDelete = false; dirty = true;
            });

            bool exists = CharacterPreset.Exists(fileName);
            Command(exists ? "덮어쓰기" : "저장하기", true, () =>
            {
                character.ToPreset().Save(fileName, view.Snapshot(256));
                return Words.T("저장했습니다: {0}", fileName);
            });
            if (Export.CharacterExport.PrefabSaver != null)
                Command("프리팹으로 저장", false, () => Words.T("프리팹: {0}", Export.CharacterExport.PrefabSaver(character, fileName)));
            if (Export.CharacterExport.MergedPrefabSaver != null)
                Command("합쳐서 프리팹으로 저장", false, () => Words.T("프리팹: {0}", Export.CharacterExport.MergedPrefabSaver(character, fileName)));
            Command("FBX로 내보내기", false, () => "FBX: " + Export.CharacterExport.Fbx(character, fileName));
            Command("GLB로 내보내기", false, () => "GLB: " + Export.CharacterExport.Glb(character, fileName));
            Command("내보낸 폴더 열기", false, () =>
            {
                System.IO.Directory.CreateDirectory(Export.CharacterExport.Folder);
                Application.OpenURL("file:///" + Export.CharacterExport.Folder.Replace('\\', '/').Replace(" ", "%20"));
                return "";
            });
            if (message != "")
            {
                var t = Spawn(titleTemplate, content);
                t.text = message; t.fontSize = 19; t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.GetComponent<LayoutElement>().preferredHeight = -1;
            }

            var names = CharacterPreset.Names();
            if (names.Count == 0) return;
            Title("저장한 캐릭터");
            var grid = Spawn(gridTemplate, content);
            foreach (var n in names)
            {
                Texture2D picture = null;
                if (System.IO.File.Exists(CharacterPreset.PictureOf(n)))
                {
                    picture = new Texture2D(2, 2) { hideFlags = HideFlags.HideAndDontSave };
                    picture.LoadImage(System.IO.File.ReadAllBytes(CharacterPreset.PictureOf(n)));
                    grid.gameObject.AddComponent<OwnedTexture>().texture = picture;
                }
                Card(grid, null, picture, n == fileName, () =>
                {
                    fileName = n; askDelete = false;
                    Run(() => { character.Apply(CharacterPreset.Load(n)); return Words.T("불러왔습니다: {0}", n); });
                }).GetComponentInChildren<Text>().text = n;
            }
            if (exists)
                Command(askDelete ? "정말 삭제할까요? 한 번 더 누르면 지워집니다" : "'{0}' 삭제", false, () =>
                {
                    if (!askDelete) { askDelete = true; return ""; }
                    askDelete = false;
                    CharacterPreset.Delete(fileName);
                    return Words.T("삭제했습니다: {0}", fileName);
                }, true, fileName);
        }

        void Command(string label, bool main, Func<string> run, bool keepAsk = false, string inside = "")
        {
            var b = Spawn(buttonTemplate, content, label);
            var t = b.GetComponentInChildren<Text>(); t.text = t.text.Replace("{0}", inside);
            if (main) { b.image.color = accent; b.GetComponentInChildren<Text>().color = Color.white; }
            b.onClick.AddListener(() => { if (!keepAsk) askDelete = false; Run(run); });
        }

        void Run(Func<string> run)
        {
            try { message = run(); }
            catch (Exception e) { Debug.LogException(e); message = Words.T("실패했습니다: {0}", e.Message); }
            dirty = true;
        }

        void Modules(SlotId id)
        {
            var slot = character.Catalog.Find(id);
            if (slot == null || slot.modules.Count == 0 && tabs[current].group != Gear) return;
            if (id == SlotId.HairTie && character.GetEquipped(SlotId.HairTail) < 0) return;
            Heading(character.HiddenByHat(id) ? "{0} (모자를 쓴 동안 숨김)" : "{0}", slot.label);
            var grid = Spawn(gridTemplate, content);
            int worn = character.GetEquipped(id);
            if (id == SlotId.HairTie && worn > 0 && !character.TieFits(worn)) worn = 0;
            if (slot.optional) Card(grid, "없음", null, worn < 0, () => character.Equip(id, -1));
            for (int i = 0; i < slot.modules.Count; i++)
            {
                int n = i;
                if (!slot.modules[i].FitsFor(character.Male) || id == SlotId.HairTie && !character.TieFits(i)) continue;
                Card(grid, slot.modules[i].label, slot.modules[i].ThumbnailFor(character.Male), worn == i, () => character.Equip(id, n));
            }
        }

        Button Card(RectTransform grid, string label, Texture2D picture, bool selected, Action click)
        {
            var b = Spawn(cardTemplate, grid, label);
            Fit(b.GetComponentInChildren<Text>(true), true);
            b.image.color = selected ? accent : plain;
            b.GetComponentInChildren<Text>().color = selected ? Color.white : ink;
            var raw = b.GetComponentInChildren<RawImage>();
            raw.texture = picture;
            raw.enabled = picture;
            b.onClick.AddListener(() => click());
            return b;
        }

        void WornSlider()
        {
            Title("헤진 옷");
            Slider("헤진 정도", 0, 1, character.Worn, x => character.Worn = x);
        }

        void Irises()
        {
            var pupils = character.Catalog.pupils;
            if (pupils.Count > 0)
            {
                Title("눈동자 모양");
                var grid = Spawn(gridTemplate, content);
                Card(grid, "기본", character.IrisPicture(-1), character.Pupil < 0, () => character.SetPupil(-1));
                for (int i = 0; i < pupils.Count; i++)
                {
                    int n = i;
                    Card(grid, pupils[i].label, character.IrisPicture(i), character.Pupil == i, () => character.SetPupil(n));
                }
            }
            IrisColors();
        }

        void IrisColors()
        {
            if (!character.CanChangeIris) return;
            Title("눈동자 색");
            var row = Spawn(swatchRowTemplate, content);
            var list = character.Catalog.irises;
            for (int i = 0; i < list.Count; i++)
            {
                int n = i;
                Swatch(row, list[i].swatch, "", i == character.Iris, () => character.SetIris(n));
            }
        }

        void Colors(string channel)
        {
            string name = character.OutfitColorName(channel) ?? ChannelLabels[channel];
            Heading(channel.StartsWith("Shoe") ? "{0}" : "{0} 색", name);
            var row = Spawn(swatchRowTemplate, content);
            bool custom = character.HasCustomColor(channel);
            Color now = character.GetColor(channel);
            Swatch(row, plain, "원래", !custom, () => { openPicker = null; character.ClearColor(channel); });

            if (channel == CharacterCustomizer.EyeWhite)
            {
                ColorUtility.TryParseHtmlString(DemonWhite, out var black);
                Swatch(row, black, "마족", custom && Near(now, black), () => character.SetColor(channel, black));
            }
            var set = channel == CharacterCustomizer.EyeWhite ? new string[0]
                : channel == CharacterCustomizer.Skin ? SkinColors
                : channel == CharacterCustomizer.Hair || channel == CharacterCustomizer.Brow || channel == CharacterCustomizer.Mustache || channel == CharacterCustomizer.Beard || channel == "EarFur" ? HairColors
                : channel == "Blush" ? BlushColors : AnyColors;
            foreach (var hex in set)
            {
                ColorUtility.TryParseHtmlString(hex, out var c);
                Swatch(row, c, "", custom && Near(now, c), () => character.SetColor(channel, c));
            }
            Swatch(row, plain, "직접", openPicker == channel, () => { openPicker = openPicker == channel ? null : channel; dirty = true; });

            if (openPicker != channel) return;
            Picker(channel, now);
        }

        // Hue, strength and brightness bars plus a colour code box, all kept in step.
        void Picker(string channel, Color now)
        {
            Color.RGBToHSV(now, out float h, out float s, out float v);
            var row = Spawn(hexTemplate, content);
            var preview = row.Find("Preview").GetComponent<Image>();
            var box = row.GetComponentInChildren<InputField>();
            Slider hue = null, strength = null, bright = null;

            Action show = () =>
            {
                Color c = Color.HSVToRGB(h, s, v);
                preview.color = c;
                if (!box.isFocused) box.SetTextWithoutNotify("#" + ColorUtility.ToHtmlStringRGB(c));
                Gradient(hue, t => Color.HSVToRGB(t, 1, 1));
                Gradient(strength, t => Color.HSVToRGB(h, t, v));
                Gradient(bright, t => Color.HSVToRGB(h, s, t));
            };
            Action apply = () =>
            {
                character.Changed -= MarkDirty;       // keep the slider under the pointer alive
                character.SetColor(channel, Color.HSVToRGB(h, s, v));
                character.Changed += MarkDirty;
                show();
            };
            hue = Slider("색상", 0, 1, h, x => { h = x; apply(); });
            strength = Slider("진하기", 0, 1, s, x => { s = x; apply(); });
            bright = Slider("밝기", 0, 1, v, x => { v = x; apply(); });
            box.onEndEdit.AddListener(text =>
            {
                text = text.Trim();
                if (!text.StartsWith("#")) text = "#" + text;
                if (text.Length == 7 && ColorUtility.TryParseHtmlString(text, out var c)) character.SetColor(channel, c);
                else dirty = true;                    // not a colour code: show the current one again
            });
            show();
        }

        static void Gradient(Slider slider, Func<float, Color> at)
        {
            var raw = slider.transform.Find("Gradient").GetComponent<RawImage>();
            var t = raw.texture as Texture2D;
            if (!t)
            {
                raw.texture = t = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                raw.gameObject.AddComponent<OwnedTexture>().texture = t;
                raw.gameObject.SetActive(true);
            }
            for (int i = 0; i < 64; i++) t.SetPixel(i, 0, at(i / 63f));
            t.Apply();
        }

        void ShapeSlider(SlotId id, CharacterCustomizer.ShapePair p) =>
            Slider(p.label, -1, 1, character.GetShape(id, p), x => character.SetShape(id, p, x));

        // ---------------------------------------------------------------- pieces

        void Title(string korean) => Spawn(titleTemplate, content).text = Words.T(korean);

        void Heading(string korean, string inside) => Spawn(titleTemplate, content).text = Words.T(korean, Words.T(inside));

        void Swatch(RectTransform row, Color c, string text, bool selected, Action click)
        {
            var b = Spawn(swatchTemplate, row, text);
            b.image.color = selected ? accent : new Color(0.80f, 0.84f, 0.91f);
            b.transform.GetChild(0).GetComponent<Image>().color = c;
            b.onClick.AddListener(() => click());
        }

        Slider Slider(string label, float min, float max, float value, Action<float> changed)
        {
            var r = Spawn(sliderTemplate, content);
            Say(r.GetComponentInChildren<Text>(), label);
            var s = r.GetComponentInChildren<Slider>();
            s.minValue = min; s.maxValue = max; s.SetValueWithoutNotify(value);
            s.onValueChanged.AddListener(x => changed(x));
            return s;
        }

        void Paint(Button b, bool on)
        {
            b.image.color = on ? accent : plain;
            b.GetComponentInChildren<Text>().color = on ? Color.white : ink;
        }

        static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.02f;

        static T Spawn<T>(T template, Transform parent, string label = null) where T : Component
        {
            var o = Instantiate(template, parent);
            o.gameObject.SetActive(true);
            if (label != null) Say(o.GetComponentInChildren<Text>(true), label);
            return o;
        }

        static void Say(Text t, string korean) { t.text = Words.T(korean); Fit(t); }
    }
}
