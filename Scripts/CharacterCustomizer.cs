using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Builds one character from the catalog: swaps modules, colours, shape sliders and expressions.
    /// Works in play mode and from editor code.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("SD Character Builder/Character Customizer")]
    public class CharacterCustomizer : MonoBehaviour
    {
        /// <summary>A slider made of two opposite blend shapes.</summary>
        public struct ShapePair
        {
            public string label, positive, negative;
            public ShapePair(string l, string p, string n) { label = l; positive = p; negative = n; }
        }

        public static readonly ShapePair[] ShapePairs =
        {
            new ShapePair("길이", "Ear_Longer", "Ear_Shorter"),
            new ShapePair("위아래 각도", "Ear_Up", "Ear_Down"),
            new ShapePair("뒤로 젖힘", "Ear_Back", "Ear_Forward"),
            new ShapePair("간격", "SpacingWide", "SpacingNarrow"),
            new ShapePair("높이", "HeightUp", "HeightDown"),
            new ShapePair("앞뒤", "DepthBack", "DepthFront"),
            new ShapePair("두께", "ThicknessUp", "ThicknessDown"),
            new ShapePair("최대 두께", "MaxThicknessUp", "MaxThicknessDown"),
            new ShapePair("길이", "LengthUp", "LengthDown"),
            new ShapePair("풍성함", "VolumeUp", "VolumeDown"),
            // Beards and moustaches; their files hold them as shapes that follow the skin.
            new ShapePair("위아래 위치", "MoveUp", "MoveDown"), new ShapePair("앞뒤 위치", "MoveFront", "MoveBack"),
            new ShapePair("가로 크기", "WidthUp", "WidthDown"), new ShapePair("세로 크기", "TallUp", "TallDown"), new ShapePair("두께", "ThickUp", "ThickDown"),
        };

        static readonly ShapePair WingSwing = new ShapePair("앞뒤 각도", WingPose.Angle, null);

        // Done by turning the tail bones, see TailPose.
        static readonly ShapePair[] TailBends =
        {
            new ShapePair("위아래 각도", TailPose.Angle, null), new ShapePair("위아래 휘어짐", TailPose.Curve, null),
        };

        // Done by moving the holder of the item, see GearPose.
        static readonly ShapePair[] GearMoves =
        {
            new ShapePair("좌우 위치", GearPose.MoveX, null), new ShapePair("위아래 위치", GearPose.MoveY, null), new ShapePair("앞뒤 위치", GearPose.MoveZ, null),
            new ShapePair("앞뒤 기울기", GearPose.Tilt, null), new ShapePair("좌우 기울기", GearPose.Roll, null), new ShapePair("돌리기", GearPose.Turn, null), new ShapePair("크기", GearPose.Size, null),
        };

        // Move the irises, see Look.
        static readonly ShapePair[] Gaze = { new ShapePair("눈동자 좌우", "Gaze_X", null), new ShapePair("눈동자 위아래", "Gaze_Y", null), new ShapePair("눈동자 따로 보기", "Gaze_Apart", null) };

        // These move the part itself along the skin; the file needs no blend shapes for them.
        static readonly ShapePair[] EyeWarps =
        {
            new ShapePair("위아래", "Warp_Up", null), new ShapePair("좌우 간격", "Warp_Spacing", null),
            new ShapePair("눈 전체 각도", "Warp_Angle", null), new ShapePair("윗속눈썹 각도", "Warp_Lid", null),
            new ShapePair("너비", "Warp_Length", null), new ShapePair("세로 크기", "Warp_Thickness", null),
        };
        static readonly ShapePair[] BrowWarps =
        {
            new ShapePair("위아래", "Warp_Up", null), new ShapePair("좌우 간격", "Warp_Spacing", null), new ShapePair("각도", "Warp_Angle", null),
            new ShapePair("길이", "Warp_Length", null), new ShapePair("굵기", "Warp_Thickness", null), new ShapePair("휘어짐", "Warp_Arch", null),
        };

        /// <summary>One build slider. Male characters start from another build with the slider in the middle.</summary>
        public class BodySlider
        {
            public string label, key; public float male, min;
            public BodySlider(string l, string k, float m, float least = -1) { label = l; key = k; male = m; min = least; }
        }

        public static readonly BodySlider[] BodySliders =
        {
            new BodySlider("어깨 너비", "Body_Shoulders", 0.6f), new BodySlider("가슴 볼륨", "Body_Chest", -0.8f), new BodySlider("허리 너비", "Body_Waist", 0.6f),
            new BodySlider("골반 너비", "Body_Hips", -0.7f), new BodySlider("발목 바깥 각도", "Body_Ankles", 0.7f), new BodySlider("근육량", "Body_Muscle", 0, 0),
        };

        static ShapePair[] WarpsOf(SlotId slot) => slot == SlotId.Eyes ? EyeWarps : slot == SlotId.EyeBrow ? BrowWarps : new ShapePair[0];

        public static readonly string[] ExpressionShapes = { "", "Smile", "Talk", "Sad", "Blink", "><", "O_O" };

        public const string Skin = "Face", Hair = "Hair", IrisMaterial = "Eye", EyeWhite = "Sclera", Brow = "EyeBrow", Lash = "EyeBrowAndlash", Mustache = "Mustache", Beard = "Beard";

        class Equipped
        {
            public int index = -1;
            public GameObject container;
            public readonly List<Renderer> renderers = new List<Renderer>();
            public readonly List<GameObject> extraBones = new List<GameObject>();
            public SkinnedMeshRenderer warped;
            public FaceWarp warp;
            public TailPose tail;
            public WingPose wings;
            public GearPose gear;
            public BodyShape fitted;      // clothes that follow the build of the body
            public Mesh warpedMesh;       // made here, null while every slider is 0
            public Mesh original;
            public Mesh wholeEyes, movingEyes;      // made here: with whole irises, without and with the shapes that move them
            public readonly List<Mesh> strung = new List<Mesh>();      // made here: hair that got bones to swing
            public readonly List<Refit> refits = new List<Refit>();
        }

        /// <summary>Mesh changed because of the hat: hair tucked under it, or the hat itself grown.</summary>
        class Refit { public Renderer renderer; public Mesh full, made; }

        class Tinted { public Material material; public string channel; public Color original; public VinylLook.Kind kind; }

        [SerializeField] ModuleCatalog catalog;
        [SerializeField, Range(0, 1)] float armsDown = DefaultArms;
        [SerializeField, Range(0, 1)] float neck = DefaultNeck;

        bool male;
        const float DefaultArms = 0.8f, DefaultNeck = 0.5f, MaxArmAngle = 78f, MaxNeck = 0.07f;
        readonly Dictionary<Transform, Pose> restPose = new Dictionary<Transform, Pose>();

        readonly Dictionary<SlotId, Equipped> equipped = new Dictionary<SlotId, Equipped>();
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        readonly Dictionary<string, Color> colors = new Dictionary<string, Color>();
        readonly Dictionary<string, float> shapes = new Dictionary<string, float>();
        readonly List<Tinted> tinted = new List<Tinted>();
        readonly Dictionary<string, Color> bodyColors = new Dictionary<string, Color>();
        Dictionary<SlotId, GearPose.Place> gearPlaces = new Dictionary<SlotId, GearPose.Place>();
        GameObject body;
        HeadSurface headSurface;
        Matrix4x4 restFromHead;
        const float ShoulderStep = 0.009f;      // skin and joint each move this far
        SkinnedMeshRenderer torso;
        BodyShape torsoShape;
        Vector3 bodyRest;
        float lift;             // how far the soles raise the body now, in metres
        int iris, pupil = -1;   // pupil -1 = the usual one
        string expression = "";
        bool cutIrises;         // for files: other programs cannot hide the iris behind the lids

        public event Action Changed;
        public ModuleCatalog Catalog { get => catalog; set => catalog = value; }
        public bool IsBuilt => body;
        public int Iris => iris;
        public int Pupil => pupil;
        public string Expression => expression;

        /// <summary>Swaps every worn module that has a male version; colours and sliders stay.</summary>
        public bool Male
        {
            get => male;
            set
            {
                if (male == value) return;
                male = value;
                if (!body) return;
                foreach (var s in catalog.slots)
                {
                    int i = GetEquipped(s.id);
                    if (s.id == SlotId.Inner && i == s.DefaultFor(!male)) Attach(s.id, s.DefaultFor(male));
                    else if (i >= 0 && (s.modules[i].malePrefab || !s.modules[i].FitsFor(male))) Attach(s.id, i);
                }
                ApplyBody();
                ApplyColors();
                Changed?.Invoke();
            }
        }

        void Awake() { if (catalog) Build(); }

        void OnDestroy()
        {
            player?.Pause();
            foreach (var t in tinted) Kill(t.material);
            tinted.Clear();
            foreach (var e in equipped.Values) KillMeshes(e);
            Kill(torsoShape?.mesh);
        }

        static void KillMeshes(Equipped e)
        {
            foreach (var m in e.strung) Kill(m);
            Kill(e.warpedMesh); Kill(e.wholeEyes); Kill(e.movingEyes);
            Kill(e.fitted?.mesh);
            KillRefits(e);
        }

        /// <summary>Triangles drawn now: hidden skin and hair cut off by a hat do not count.</summary>
        public int TriangleCount
        {
            get
            {
                long corners = 0;
                foreach (var r in GetComponentsInChildren<Renderer>())      // active ones only
                {
                    var mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null;
                    if (!mesh || !r.enabled) continue;
                    for (int i = 0; i < mesh.subMeshCount; i++) corners += mesh.GetIndexCount(i);
                }
                return (int)(corners / 3);
            }
        }

        // ---------------------------------------------------------------- build

        public void Build()
        {
            Clear();
            body = Instantiate(catalog.body, transform);
            body.name = "Body";
            player = new MotionPlayer(body);
            bodyRest = body.transform.localPosition; lift = 0;
            foreach (var t in body.GetComponentsInChildren<Transform>()) bones[t.name] = t;
            foreach (var r in body.GetComponentsInChildren<Renderer>())
            {
                SetupMaterials(r);
                if (r is SkinnedMeshRenderer s) s.updateWhenOffscreen = true;
            }
            foreach (var t in tinted) bodyColors[t.channel] = t.original;
            restPose.Clear();
            foreach (var n in new[] { "Head", "Left_UpperArm", "Right_UpperArm", "Left_Foot", "Right_Foot" })
                if (bones.TryGetValue(n, out var t)) restPose[t] = new Pose(t.localPosition, t.localRotation);
            gearPlaces = GearPose.Places(transform, bones, MaxArmAngle);
            torso = null; torsoShape = null;
            foreach (var s in body.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                torso = s;
                torsoShape = ShapeOf(s);
                torsoShape.MapMuscles();
                break;
            }
            if (!TryGetComponent(out swing)) swing = gameObject.AddComponent<HairSwing>();
            swing.SetBalls(HairBones.Balls(transform, bones));
            headSurface = null;
            foreach (var r in body.GetComponentsInChildren<MeshFilter>())
                if (r.name == "Head_Base" && bones.TryGetValue("Head", out var head))
                {
                    restFromHead = transform.worldToLocalMatrix * head.localToWorldMatrix;
                    headSurface = new HeadSurface(r.sharedMesh, RestMatrix(r.transform));
                }
            ResetAll();
        }

        // From a part's own space to the character standing in its modelled pose, wherever the head is now.
        Matrix4x4 RestMatrix(Transform part) => restFromHead * bones["Head"].worldToLocalMatrix * part.localToWorldMatrix;

        void Clear()
        {
            player?.Pause(); player = null; motion = "";
            foreach (var t in tinted) Kill(t.material);
            foreach (var e in equipped.Values) KillMeshes(e);
            Kill(torsoShape?.mesh);
            tinted.Clear(); equipped.Clear(); bones.Clear(); bodyColors.Clear();
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var c = transform.GetChild(i).gameObject;
                c.transform.SetParent(null);
                Kill(c);
            }
            body = null;
        }

        /// <summary>0 = chin on the shoulders, 1 = longest neck.</summary>
        public float Neck { get => neck; set { neck = Mathf.Clamp01(value); ApplyPose(); } }

        /// <summary>0 = arms straight out, 1 = arms at the sides.</summary>
        public float ArmsDown { get => armsDown; set { armsDown = Mathf.Clamp01(value); ApplyPose(); } }

        // Always starts from the modelled T-pose, so it can be called any number of times.
        void ApplyPose()
        {
            if (!body) return;
            player.Pause();
            swing.Rest();
            foreach (var p in restPose) { p.Key.localPosition = p.Value.position; p.Key.localRotation = p.Value.rotation; }
            int worn = GetEquipped(SlotId.Shoes);
            var shoes = worn < 0 ? null : catalog.Find(SlotId.Shoes).modules[worn];
            lift = shoes?.lift ?? 0;
            body.transform.localPosition = bodyRest + Vector3.up * lift;
            if (bones.TryGetValue("Head", out var head)) head.position += transform.up * (neck * MaxNeck * transform.lossyScale.y);
            foreach (var side in new[] { "Left_", "Right_" })
            {
                float x = side == "Left_" ? -1 : 1;
                if (bones.TryGetValue(side + "UpperArm", out var arm)) arm.position += transform.right * (x * (BodyValue("Body_Shoulders") * ShoulderStep + armsDown * 0.008f) * transform.lossyScale.x);
                if (bones.TryGetValue(side + "Foot", out var foot))
                    // Heels first, then outward: the other way round the soles would tilt.
                    foot.rotation = Quaternion.AngleAxis(x * BodyValue("Body_Ankles") * 25f, transform.up) * Quaternion.AngleAxis(shoes?.footPitch ?? 0, transform.right) * foot.rotation;
            }
            Lower("Left_UpperArm", "Left_LowerArm");
            Lower("Right_UpperArm", "Right_LowerArm");
        }

        // ---------------------------------------------------------------- motions

        MotionPlayer player;
        HairSwing swing;
        string motion = "";

        /// <summary>The motion played now, empty while the character stands still.</summary>
        public string Motion => motion;

        /// <summary>Plays a motion of the catalog again and again; an empty name stops it.</summary>
        public void PlayMotion(string id)
        {
            var m = catalog.motions.Find(x => x.id == id);
            motion = m != null && m.clip ? id : "";
            if (motion == "") player.Stop(); else player.Play(m.clip);
            Changed?.Invoke();
        }

        /// <summary>Stands in the usual pose for the rest of this frame, for example to be saved.</summary>
        public void StandStill() { player.Pause(); swing.Rest(); }

        void LateUpdate()
        {
            if (vinyl && looksOld && Time.unscaledTime > nextLook) { nextLook = Time.unscaledTime + 0.15f; RefreshLook(); }      // not in every frame while a slider moves
            if (player == null) return;
            if (player.Waiting)
            {
                swing.Rest();
                // The avatar is made from the T-pose with open hands.
                float arms = armsDown;
                armsDown = 0; ApplyPose();
                foreach (var e in equipped.Values) e.gear?.Release();
                var avatar = MotionPlayer.MakeAvatar(body);
                openHands[SlotId.HandLeft] = Quaternion.Inverse(body.transform.rotation) * bones["Left_Hand"].rotation;
                openHands[SlotId.HandRight] = Quaternion.Inverse(body.transform.rotation) * bones["Right_Hand"].rotation;
                foreach (var e in equipped.Values) e.gear?.Close();
                armsDown = arms; ApplyPose();
                foreach (var e in equipped.Values) e.wings?.BeginFlap(body.transform);
                if (avatar.isValid) player.Resume(avatar); else { Destroy(avatar); player.Stop(); motion = ""; }
            }
            player.Tick();
            if (!player.Running) return;
            var m = catalog.motions.Find(x => x.id == motion);
            var other = m.hand == SlotId.HandRight ? SlotId.HandLeft : SlotId.HandRight;
            bool flip = !Holds(m.hand, m.item) && Holds(other, m.item);
            if (flip) player.Mirror();
            wingBeat += Time.deltaTime / Mathf.Max(0.1f, m.flapTime);
            foreach (var e in equipped.Values) e.wings?.Flap(wingBeat, m.flapAngle);
            foreach (var e in equipped.Values) e.gear?.Close();      // hands keep hold of their items
            if (m.twoHands && Holds(flip ? other : m.hand, m.item)) Support(m, flip ? other : m.hand, flip ? m.hand : other, flip);
        }

        float wingBeat;

        /// <summary>Whether that hand holds the item, or one that is held in the same way.</summary>
        public bool Holds(SlotId hand, string item)
        {
            int worn = string.IsNullOrEmpty(item) ? -1 : GetEquipped(hand);
            if (worn < 0) return false;
            var m = catalog.Find(hand).modules[worn];
            return m.id == item || m.motionsOf == item;      // one rifle is held like another
        }

        readonly Dictionary<SlotId, Quaternion> openHands = new Dictionary<SlotId, Quaternion>();      // in the T-pose

        /// <summary>Two-handed motions: the free hand follows the gun, wherever the sliders put it and however large it is.</summary>
        void Support(ModuleCatalog.Motion m, SlotId holds, SlotId free, bool flip)
        {
            if (GetEquipped(free) >= 0) return;
            var gun = equipped[holds].gear.holder;
            string side = free == SlotId.HandLeft ? "Left_" : "Right_";
            var hand = bones[side + "Hand"];
            Vector3 move = m.supportMove; var lie = Quaternion.Euler(m.supportTurn);
            if (flip) { move.x = -move.x; lie = MotionPlayer.Flip(lie); }
            var turn = gun.rotation * lie * openHands[free];
            hand.rotation = turn;
            MotionPlayer.Reach(bones[side + "UpperArm"], bones[side + "LowerArm"], hand, gun.TransformPoint(move) - (gearPlaces[free].Point - hand.position));
            hand.rotation = turn;
        }

        // ---------------------------------------------------------------- build of the body

        float BodyValue(string key) => GetBody(key) + (male ? Array.Find(BodySliders, s => s.key == key).male : 0);

        public float GetBody(string key) => shapes.TryGetValue(key, out var v) ? v : 0f;

        /// <summary>-1 to 1, 0 is the usual build of the chosen sex. Muscles start at 0.</summary>
        public void SetBody(string key, float value)
        {
            shapes[key] = Mathf.Clamp(value, Array.Find(BodySliders, s => s.key == key)?.min ?? -1f, 1f);
            ApplyBody();
        }

        public void ClearBody()
        {
            foreach (var s in BodySliders) shapes.Remove(s.key);
            ApplyBody();
            Changed?.Invoke();
        }

        // The hips never move, so this also works while the character is posed.
        BodyShape ShapeOf(SkinnedMeshRenderer s)
        {
            int hips = Array.FindIndex(s.bones, b => b && b.name == "Hips");
            var shape = new BodyShape(s.sharedMesh, Matrix4x4.Translate(Vector3.down * lift) * transform.worldToLocalMatrix * s.bones[hips].localToWorldMatrix * s.sharedMesh.bindposes[hips]);
            s.sharedMesh = shape.mesh;
            return shape;
        }

        // ---------------------------------------------------------------- worn-out clothes

        const string WornKey = "Cloth_Worn";
        static bool Tears(SlotId slot) => slot == SlotId.Upper || slot == SlotId.Lower;

        /// <summary>0 = new clothes, 1 = rags: frayed hems, tears and dirt on whatever is worn.</summary>
        public float Worn
        {
            get => shapes.TryGetValue(WornKey, out var v) ? v : 0f;
            set
            {
                if (value > 0) shapes[WornKey] = Mathf.Clamp01(value); else shapes.Remove(WornKey);
                foreach (var e in equipped) WearOut(e.Key, e.Value);
                HideSkin();
            }
        }

        CharacterPreset alive;      // what the character looked like before it became a zombie

        /// <summary>Pale green skin, clouded eyes that look past each other and ragged clothes on the character as it is; false gives it its own face, colours and clothes back.</summary>
        public void MakeZombie(bool dead = true)
        {
            int clouded = catalog.pupils.FindIndex(p => p.id == "dead");
            var tints = new[] { (Skin, "#BCCBA9"), (EyeWhite, "#E9E6C8"), ("Blush", "#6F6A78") };
            var moves = new[] { (SlotId.Eyes + "Gaze_Apart", 1f), (SlotId.Eyes + "Gaze_Y", 0.2f) };
            // Without clothes there is nothing to tear: then a T-shirt and jeans.
            const string shirt = "Modern_03_Tshirt_Upper", jeans = "Modern_04_Jeans_Lower";
            var parts = new List<(SlotId, string)> { (SlotId.Eyes, "Eyes_08_Menhera"), (SlotId.Blush, "Blush_03_Band") };
            bool plain = GetEquipped(SlotId.Upper) < 0 && GetEquipped(SlotId.Lower) < 0;
            if (dead ? plain : alive != null && (WornId(SlotId.Upper) == shirt || WornId(SlotId.Lower) == jeans)) { parts.Add((SlotId.Upper, shirt)); parts.Add((SlotId.Lower, jeans)); }
            if (dead && (alive == null || pupil != clouded)) alive = ToPreset();
            var was = alive ?? new CharacterPreset();
            foreach (var (channel, hex) in tints)
                if (ColorUtility.TryParseHtmlString(dead ? hex : "#" + was.colors.Find(c => c.channel == channel)?.color, out var tint)) colors[channel] = tint; else colors.Remove(channel);
            foreach (var (key, value) in moves)
            {
                var old = was.shapes.Find(x => x.key == key);
                if (dead) shapes[key] = value; else if (old != null) shapes[key] = old.value; else shapes.Remove(key);
            }
            foreach (var (slot, id) in parts)
            {
                var s = catalog.Find(slot);
                if (dead) Attach(slot, s.modules.FindIndex(m => m.id == id));
                else if (WornId(slot) == id) { var old = was.modules.Find(m => m.slot == slot.ToString()); Attach(slot, old == null ? s.DefaultFor(male) : s.modules.FindIndex(m => m.id == old.module)); }
            }
            pupil = dead ? clouded : catalog.pupils.FindIndex(p => p.id == was.pupil);
            Worn = dead ? 0.8f : was.shapes.Find(x => x.key == WornKey)?.value ?? 0;
            if (!dead) alive = null;
            ApplyColors();
            SetExpression(dead ? "Talk" : was.expression);
        }

        void WearOut(SlotId slot, Equipped e)
        {
            if (e.fitted == null || !(Tears(slot) || slot == SlotId.Shoes)) return;
            float worn = Worn;
            if (worn > 0) e.fitted.MarkCloth(Tears(slot));
            foreach (var r in e.renderers)
            {
                bool marked = r is SkinnedMeshRenderer s && s.sharedMesh == e.fitted.mesh;
                foreach (var m in r.sharedMaterials)
                {
                    m.SetFloat("_Wear", marked && worn > 0 ? 1 : 0); m.SetFloat("_Worn", worn);
                    if (marked && worn > 0) m.EnableKeyword("_WORN"); else m.DisableKeyword("_WORN");
                }
            }
        }

        // Skin under clothes is left out, so it can never show through them. Only behind the holes of worn-out ones it stays, a little deeper.
        void HideSkin()
        {
            if (torsoShape == null) return;
            var zones = new List<ModuleCatalog.Zone>();
            // The basic clothes are left out above this height under a top, and below that one under trousers or a skirt.
            float from = float.MaxValue, to = float.MinValue;
            foreach (var e in equipped)
            {
                if (e.Value.index < 0) continue;
                var hides = catalog.Find(e.Key).modules[e.Value.index].hides;
                zones.AddRange(hides);
                foreach (var z in hides)
                    if (e.Key == SlotId.Upper) from = Mathf.Min(from, z.bottom);
                    else if (e.Key == SlotId.Lower) to = Mathf.Max(to, z.top);
            }
            if (from < float.MaxValue && to > float.MinValue && from > to && from - to < 0.06f)
            {
                // Only a sliver of the basic clothes would be left between the two. The halves of one outfit close there; others show the skin.
                string Set(SlotId s) { string id = WornId(s); return id.Substring(0, id.LastIndexOf('_')); }
                if (Set(SlotId.Upper) == Set(SlotId.Lower)) zones.Add(new ModuleCatalog.Zone(0, 0.15f, to - 0.001f, from + 0.001f));
                from = to;
            }
            bool Bare(Vector3 p) => p.y > from || p.y < to;

            var covered = new bool[torsoShape.VertexCount];
            var basic = new bool[covered.Length];      // under the basic clothes
            foreach (var e in equipped)
                if (e.Value.index >= 0)
                    foreach (int i in catalog.Find(e.Key).modules[e.Value.index].covers)
                        if (i < covered.Length && !(e.Key == SlotId.Inner && Bare(torsoShape.RestPoint(i)))) { covered[i] = true; basic[i] |= e.Key == SlotId.Inner; }
            if (zones.Count > 0)
                for (int i = 0; i < covered.Length; i++)
                    if (!covered[i]) { var p = torsoShape.RestPoint(i); covered[i] = zones.Exists(z => z.Contains(p)); }
            if (Worn > 0)
                foreach (var slot in new[] { SlotId.Upper, SlotId.Lower })
                    if (equipped.TryGetValue(slot, out var rag) && rag.fitted != null)
                    {
                        var ends = rag.fitted.Ends();
                        for (int i = 0; i < covered.Length; i++)
                            if (covered[i] && BodyShape.Bared(torsoShape.RestPoint(i), ends)) { covered[i] = false; basic[i] = true; }
                    }
            torsoShape.Hide(covered);
            if (equipped.TryGetValue(SlotId.Inner, out var inner) && inner.fitted != null)
            {
                var under = new bool[inner.fitted.VertexCount];
                for (int i = 0; i < under.Length; i++) under[i] = Bare(inner.fitted.RestPoint(i));
                inner.fitted.Hide(under);
                float waist = to > float.MinValue ? to : 0;
                if (inner.fitted.waistAt != waist) { inner.fitted.waistAt = waist; inner.fitted.Apply(CurrentBuild()); }
            }
            if (equipped.TryGetValue(SlotId.Upper, out var top) && top.fitted != null)
            {
                int legs = GetEquipped(SlotId.Lower);
                float belt = legs >= 0 && catalog.Find(SlotId.Upper).modules[top.index].canTuck ? catalog.Find(SlotId.Lower).modules[legs].tuckTop : 0;
                if (top.fitted.TuckedInto != belt) { top.fitted.TuckInto(belt, torsoShape); top.fitted.Apply(CurrentBuild()); }
            }
            if (equipped.TryGetValue(SlotId.Shoes, out var pair) && pair.fitted != null)
            {
                // The shaft of a boot goes away inside long trousers.
                int legs = GetEquipped(SlotId.Lower);
                float hem = legs < 0 ? 0 : catalog.Find(SlotId.Lower).modules[legs].hem;
                var inside = new bool[pair.fitted.VertexCount];
                if (hem > 0) for (int i = 0; i < inside.Length; i++) inside[i] = pair.fitted.RestPoint(i).y > hem;
                pair.fitted.Hide(inside);
                // Faces that cross the hem stay, their upper ends go in.
                pair.fitted.PullIn(inside, 0.014f);
                pair.fitted.Apply(CurrentBuild());
            }
            int shoes = GetEquipped(SlotId.Shoes);
            float shaft = shoes < 0 ? 0 : catalog.Find(SlotId.Shoes).modules[shoes].hideBelow;
            if (shaft < 0.05f) shaft = 0;      // low shoes end below the ankle
            if (!torsoShape.Sink(basic) && torsoShape.tuckAt == shaft) return;
            torsoShape.tuckAt = shaft;
            torsoShape.Apply(CurrentBuild());
        }

        void ApplyBody()
        {
            ApplyPose();
            if (!torso) return;
            var build = CurrentBuild();
            torsoShape.Apply(build);
            foreach (var e in equipped.Values) e.fitted?.Apply(build);
            // Without muscles there is no picture at all: a merged character then needs no draw call of its own for the skin.
            foreach (var m in torso.sharedMaterials)
                if (m && m.name == Skin)
                {
                    m.SetTexture("_BaseMap", build.muscle > 0 ? catalog.muscleShade : null);
                    m.SetFloat("_MapStrength", build.muscle > 0 ? build.muscle : 1);
                }
        }

        BodyShape.Settings CurrentBuild()
        {
            float chest = Mathf.Max(BodyValue("Body_Chest"), -1.2f);      // flatter than this caves in
            return new BodyShape.Settings
            {
                shoulders = BodyValue("Body_Shoulders") * ShoulderStep, chest = chest * (chest < 0 ? 0.32f : 0.022f),
                waist = BodyValue("Body_Waist") * 0.14f, hips = BodyValue("Body_Hips") * 0.16f, muscle = Mathf.Clamp01(BodyValue("Body_Muscle"))
            };
        }

        void Lower(string upper, string lower)
        {
            if (!bones.TryGetValue(upper, out var u) || !bones.TryGetValue(lower, out var l)) return;
            float side = Mathf.Sign(transform.InverseTransformDirection(l.position - u.position).x);
            u.rotation = Quaternion.AngleAxis(-side * armsDown * MaxArmAngle, transform.forward) * u.rotation;
        }

        /// <summary>Default modules, original colours, neutral face. Male or female stays as chosen.</summary>
        public void ResetAll()
        {
            colors.Clear(); shapes.Clear(); iris = 0; pupil = -1; expression = "";
            neck = DefaultNeck; armsDown = DefaultArms;
            ApplyBody();
            foreach (var s in catalog.slots) Attach(s.id, s.DefaultFor(male));
            ApplyColors();
            Changed?.Invoke();
        }

        public CharacterPreset ToPreset()
        {
            var p = new CharacterPreset { expression = expression, neck = neck, armsDown = armsDown, male = male };
            foreach (var s in catalog.slots)
            {
                int i = GetEquipped(s.id);
                p.modules.Add(new CharacterPreset.Worn { slot = s.id.ToString(), module = i < 0 ? "" : s.modules[i].id });
            }
            foreach (var c in colors) p.colors.Add(new CharacterPreset.Tint { channel = c.Key, color = ColorUtility.ToHtmlStringRGB(c.Value) });
            foreach (var s in shapes) p.shapes.Add(new CharacterPreset.Shape { key = s.Key, value = s.Value });
            if (iris < catalog.irises.Count) p.iris = catalog.irises[iris].label;
            if (pupil >= 0) p.pupil = catalog.pupils[pupil].id;
            return p;
        }

        /// <summary>Modules that no longer exist fall back to the default of their slot.</summary>
        public void Apply(CharacterPreset p)
        {
            colors.Clear(); shapes.Clear();
            foreach (var c in p.colors) if (ColorUtility.TryParseHtmlString("#" + c.color, out var x)) colors[c.channel] = x;
            foreach (var s in p.shapes) shapes[s.key] = s.value;
            iris = Mathf.Max(0, catalog.irises.FindIndex(x => x.label == p.iris));
            pupil = catalog.pupils.FindIndex(x => x.id == p.pupil);
            expression = p.expression; neck = p.neck; armsDown = p.armsDown; male = p.male;
            foreach (var s in catalog.slots)
            {
                var worn = p.modules.Find(x => x.slot == s.id.ToString());
                if (worn == null && s.id == SlotId.EyeBrow) worn = BrowsOfOldFile(p);
                int i = worn == null ? s.DefaultFor(male) : worn.module == "" ? -1 : s.modules.FindIndex(x => x.id == worn.module);
                if (worn != null && worn.module != "" && i < 0) { Debug.LogWarning("저장된 모듈이 없습니다: " + worn.module); i = s.DefaultFor(male); }
                Attach(s.id, i);
            }
            ApplyBody();
            ApplyColors();
            Changed?.Invoke();
        }

        // Files saved while eyebrows were still part of the eyes.
        CharacterPreset.Worn BrowsOfOldFile(CharacterPreset p)
        {
            if (colors.TryGetValue(Lash, out var c)) colors[Brow] = c;
            var eyes = p.modules.Find(x => x.slot == SlotId.Eyes.ToString());
            return eyes == null || eyes.module == "" ? null : new CharacterPreset.Worn { slot = SlotId.EyeBrow.ToString(), module = eyes.module.Replace("Eyes_", "Brows_") };
        }

        public void Randomize()
        {
            foreach (var s in catalog.slots)
            {
                if (s.modules.Count == 0 || s.id == SlotId.HairBase || s.id == SlotId.Hat || IsGarment(s.id) || GearPose.Is(s.id)) continue;
                if (IsBeard(s.id) && !male) { Attach(s.id, -1); continue; }      // still there to choose by hand
                bool none = s.optional && UnityEngine.Random.value < (s.id == SlotId.EarSide || s.id == SlotId.EyeBrow || s.id == SlotId.HairTie ? 0f : 0.5f);
                Attach(s.id, none ? -1 : UnityEngine.Random.Range(0, s.modules.Count));
            }
            if (catalog.irises.Count > 0) iris = UnityEngine.Random.Range(0, catalog.irises.Count);
            colors[Hair] = Color.HSVToRGB(UnityEngine.Random.value, UnityEngine.Random.Range(0.15f, 0.7f), UnityEngine.Random.Range(0.45f, 1f));
            ApplyColors();
            Changed?.Invoke();
        }

        // ---------------------------------------------------------------- modules

        public int GetEquipped(SlotId slot) => equipped.TryGetValue(slot, out var e) ? e.index : -1;

        /// <summary>Wears module number <paramref name="index"/> of the slot, -1 takes it off.</summary>
        public void Equip(SlotId slot, int index)
        {
            Attach(slot, index);
            // A one-piece takes both places, so it and trousers or skirts replace each other.
            int top = GetEquipped(SlotId.Upper);
            if (top >= 0 && catalog.Find(SlotId.Upper).modules[top].fullBody)
            {
                if (slot == SlotId.Upper) Attach(SlotId.Lower, -1);
                else if (slot == SlotId.Lower && index >= 0) Attach(SlotId.Upper, -1);
            }
            ApplyColors();
            Changed?.Invoke();
        }

        /// <summary>Some hair ties are made for one tied hairstyle only; on the others the basic one is worn.</summary>
        public bool TieFits(int index)
        {
            string hair = WornId(SlotId.HairTail);
            return catalog.Find(SlotId.HairTie).modules[index].fits.Exists(f => f.hair == hair);
        }

        // Clothes that follow the build of the body.
        static bool IsGarment(SlotId slot) => slot == SlotId.Inner || slot == SlotId.Upper || slot == SlotId.Lower || slot == SlotId.Hands;

        void Attach(SlotId slot, int index)
        {
            player.Pause();
            swing.Rest();
            Detach(slot);
            var def = catalog.Find(slot);
            if (def != null && index >= 0 && index < def.modules.Count && !def.modules[index].FitsFor(male)) index = def.DefaultFor(male);
            if (def == null || index < 0 || index >= def.modules.Count)
            {
                if (IsGarment(slot) || slot == SlotId.Shoes) HideSkin();      // nothing covers the plain body any more
                if (slot == SlotId.Shoes) ApplyPose();
                RefitTie(slot);
                FitHat(slot);
                return;
            }
            var prefab = def.modules[index].PrefabFor(male);
            if (slot == SlotId.HairTie)
            {
                // Without tied hair there is nothing to put it on, but the choice is remembered.
                string hair = WornId(SlotId.HairTail);
                prefab = (TieFits(index) ? def.modules[index] : def.modules[0]).fits.Find(f => f.hair == hair)?.prefab;
            }
            else if (!prefab) return;

            var e = new Equipped { index = index, container = new GameObject(slot.ToString()) };
            e.container.transform.SetParent(transform, false);
            if (!prefab) { equipped[slot] = e; return; }
            var source = Instantiate(prefab, transform);
            if (gearPlaces.TryGetValue(slot, out var place))
            {
                e.gear = new GearPose(slot, place, def.modules[index].gearMove, Quaternion.Euler(def.modules[index].gearTurn));
                e.extraBones.Add(e.gear.holder.gameObject);
                source.transform.SetPositionAndRotation(e.gear.holder.position, e.gear.holder.rotation);
            }

            foreach (var part in source.GetComponentsInChildren<Renderer>())
            {
                var r = part;
                var skinned = r as SkinnedMeshRenderer;
                if (e.gear != null) r.transform.SetParent(e.gear.holder, true);
                else if (skinned && skinned.bones.Length > 0)
                {
                    var from = skinned.bones;
                    var to = new Transform[from.Length];
                    for (int i = 0; i < from.Length; i++) to[i] = FindOrAdopt(from[i], e);
                    skinned.bones = to;
                    skinned.rootBone = skinned.rootBone ? FindOrAdopt(skinned.rootBone, e) : null;
                    skinned.transform.SetParent(e.container.transform, true);
                }
                else
                {
                    // Not skinned: hang the mesh on the bone it was attached to.
                    var p = r.transform.parent;
                    while (p && !bones.ContainsKey(p.name)) p = p.parent;
                    r.transform.SetParent(p ? bones[p.name] : e.container.transform, p == null);
                    e.extraBones.Add(r.gameObject);
                }
                if (HairBones.Swings(slot)) r = skinned = Hang(slot, e, r);
                if (skinned) skinned.updateWhenOffscreen = true;
                e.renderers.Add(r);
                SetupMaterials(r, slot, def.modules[index].id);
                if (def.modules[index].glows)
                    foreach (var m in r.sharedMaterials) if (m.name == "ClothAccent" || m.name == "HatAccent") m.SetFloat("_Unlit", 1);
            }
            Kill(source);
            equipped[slot] = e;
            if (WarpsOf(slot).Length > 0 && headSurface != null)
                foreach (var r in e.renderers)
                    if (r is SkinnedMeshRenderer s) { e.warped = s; e.original = s.sharedMesh; break; }
            if (slot == SlotId.Wing)
                foreach (var r in e.renderers)
                    if (r is SkinnedMeshRenderer s) { e.wings = new WingPose(s); break; }
            if (slot == SlotId.Tail)
                foreach (var r in e.renderers)
                    if (r is SkinnedMeshRenderer s) { e.tail = new TailPose(s); break; }
            if (IsGarment(slot) || slot == SlotId.Shoes)
            {
                foreach (var r in e.renderers)
                    if (r is SkinnedMeshRenderer s) { e.fitted = ShapeOf(s); e.fitted.Apply(CurrentBuild()); break; }
                WearOut(slot, e);
                HideSkin();
            }
            if (slot == SlotId.Shoes) ApplyPose();
            ApplyShapes(slot);
            RefitTie(slot);
            FitHat(slot);
        }

        // Ears, tails and hair swing. Uses the bones of the part, or gives it some when its hair hangs long enough.
        SkinnedMeshRenderer Hang(SlotId slot, Equipped e, Renderer r)
        {
            var s = r as SkinnedMeshRenderer;
            if (!s)
            {
                var go = r.gameObject; var mesh = MeshOf(r); var materials = r.sharedMaterials;
                DestroyImmediate(r); DestroyImmediate(go.GetComponent<MeshFilter>());
                s = go.AddComponent<SkinnedMeshRenderer>();
                s.sharedMesh = mesh; s.sharedMaterials = materials;
                s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var chains = HairBones.Own(slot, s, bones);
            if (chains.Count == 0)
            {
                var made = HairBones.Make(slot, s, s.sharedMesh, ModelledPose(s), bones["Head"].localToWorldMatrix * restFromHead.inverse, bones["Head"], e.extraBones, chains);
                if (made) e.strung.Add(made);
            }
            foreach (var c in chains) swing.Add(c, IsBeard(slot) ? 0.035f : 0);      // a beard is thick and hangs over clothes
            return s;
        }

        // ---------------------------------------------------------------- hats

        static bool IsCutByHat(SlotId s) => s == SlotId.HairBase || s == SlotId.HairFront || s == SlotId.HairSide || s == SlotId.HairBack;
        static bool IsHair(SlotId s) => IsCutByHat(s) || s == SlotId.HairTail || s == SlotId.HairTie || s == SlotId.HairExtra;
        static bool IsBeard(SlotId s) => s == SlotId.Mustache || s == SlotId.Beard;
        static bool IsNearHat(SlotId s) => IsHair(s) || IsBeard(s) || s == SlotId.Horn || s == SlotId.EarSide || s == SlotId.EarTop;

        ModuleCatalog.Module WornHat { get { int i = GetEquipped(SlotId.Hat); return i < 0 ? null : catalog.Find(SlotId.Hat).modules[i]; } }

        /// <summary>The hat has no room for the module worn here. It stays chosen and comes back without the hat.</summary>
        public bool HiddenByHat(SlotId slot)
        {
            var hat = WornHat;
            return hat != null && IsNearHat(slot) && hat.hideModules.Contains(WornId(slot == SlotId.HairTie ? SlotId.HairTail : slot));
        }

        // Called after a slot changed: everything near a new hat, or only the new part under the old one.
        void FitHat(SlotId changed)
        {
            if (changed != SlotId.Hat && !IsNearHat(changed)) return;
            var hat = WornHat;
            bool room = hat != null && hat.room.side > 0;       // a closed helmet cuts all hair to its room, other hats tuck the loose hair in
            bool open = room && hat.hairAbove.w < 5;            // a crown or a strap does both: it tucks the loose hair in where it sits, and its room counts only above its edge
            var rim = hat == null || (room && !open) ? null : RimOf(hat);
            bool deep = hat != null && hat.earRoom.side > 0;    // comes down over the ears, so tied hair is tucked in too
            var lips = deep && !room ? LipsOf(hat, rim, false) : null;
            var tops = open ? LipsOf(hat, rim, true) : null;
            var inside = room ? hat.room : default;
            if (open) inside.from = hat.hairAbove;
            foreach (var e in equipped)
            {
                if (!IsNearHat(e.Key) || (changed != SlotId.Hat && changed != e.Key)) continue;
                bool hidden = HiddenByHat(e.Key);
                foreach (var r in e.Value.renderers) if (r) r.gameObject.SetActive(!hidden);
                bool ears = e.Key == SlotId.EarSide;
                if (!IsHair(e.Key) && !IsBeard(e.Key) && !ears) continue;
                KillRefits(e.Value);
                if (ears && deep && !hidden)
                    foreach (var r in e.Value.renderers)
                        Remake(e.Value, r, full => HairInside.Cut(full, ModelledPose(r), hat.earRoom));
                if (!ears && (room || (hat != null && !IsBeard(e.Key) && (deep || IsCutByHat(e.Key)))) && !(open && IsBeard(e.Key)))      // only a closed helmet cuts beards
                    foreach (var r in e.Value.renderers)
                        Remake(e.Value, r, full =>
                        {
                            if (room && !(open && IsCutByHat(e.Key))) return HairInside.Cut(full, ModelledPose(r), inside);
                            var tucked = HatFit.Tuck(full, ModelledPose(r), hat.hairAbove, hat.pivot, rim, lips, tops);
                            if (!open) return tucked;
                            var cut = HairInside.Cut(tucked, ModelledPose(r), inside);
                            Kill(tucked);
                            return cut;
                        });
                ApplyShapes(e.Key, false);
            }
            GrowHat();
        }

        // Fuller hair needs a bigger hat.
        void GrowHat()
        {
            var hat = WornHat;
            if (hat == null) return;
            float full = 0;
            foreach (var e in equipped)
                if (IsHair(e.Key) && !HiddenByHat(e.Key) && shapes.TryGetValue(e.Key + "VolumeUp", out var v)) full = Mathf.Max(full, v);
            var worn = equipped[SlotId.Hat];
            KillRefits(worn);
            if (full <= 0 || hat.grow <= 0) return;
            float size = 1 + hat.grow * full;
            foreach (var r in worn.renderers)
                Remake(worn, r, mesh =>
                {
                    var made = Instantiate(mesh);
                    Vector3 from = ModelledPose(r).inverse.MultiplyPoint3x4(hat.pivot);
                    var points = made.vertices;
                    for (int i = 0; i < points.Length; i++) points[i] = from + (points[i] - from) * size;
                    made.vertices = points;
                    made.RecalculateBounds();
                    return made;
                });
        }

        // From a mesh to the character standing in its modelled pose.
        Matrix4x4 ModelledPose(Renderer r)
        {
            if (r is SkinnedMeshRenderer s && s.bones.Length > 0)
            {
                int head = Array.FindIndex(s.bones, b => b == bones["Head"]);
                if (head >= 0) return restFromHead * s.sharedMesh.bindposes[head];
            }
            return RestMatrix(r.transform);
        }

        // The inside of the worn hat all the way round, from its shape before it grew.
        float[] RimOf(ModuleCatalog.Module hat)
        {
            var r = equipped[SlotId.Hat].renderers[0];
            return HatFit.Rim(UngrownHat(r), ModelledPose(r), hat.hairAbove, hat.pivot);
        }

        float[] LipsOf(ModuleCatalog.Module hat, float[] rim, bool above)
        {
            var r = equipped[SlotId.Hat].renderers[0];
            return HatFit.Lips(UngrownHat(r), rim, ModelledPose(r), hat.hairAbove, hat.pivot, above);
        }

        Mesh UngrownHat(Renderer r)
        {
            var grown = equipped[SlotId.Hat].refits.Find(x => x.renderer == r);
            return grown != null ? grown.full : MeshOf(r);
        }

        static Mesh MeshOf(Renderer r) => r is SkinnedMeshRenderer s ? s.sharedMesh : r.GetComponent<MeshFilter>().sharedMesh;
        static void SetMesh(Renderer r, Mesh m) { if (r is SkinnedMeshRenderer s) s.sharedMesh = m; else r.GetComponent<MeshFilter>().sharedMesh = m; }

        static void Remake(Equipped e, Renderer r, Func<Mesh, Mesh> change)
        {
            var full = MeshOf(r);
            var made = change(full);
            made.name = full.name;
            SetMesh(r, made);
            e.refits.Add(new Refit { renderer = r, full = full, made = made });
        }

        static void KillRefits(Equipped e)
        {
            foreach (var x in e.refits) { if (x.renderer) SetMesh(x.renderer, x.full); Kill(x.made); }
            e.refits.Clear();
        }

        string WornId(SlotId slot)
        {
            int i = GetEquipped(slot);
            return i < 0 ? "" : catalog.Find(slot).modules[i].id;
        }

        // The hair tie sits somewhere else on every tied hairstyle.
        void RefitTie(SlotId changed)
        {
            if (changed == SlotId.HairTail && GetEquipped(SlotId.HairTie) >= 0) Attach(SlotId.HairTie, GetEquipped(SlotId.HairTie));
        }

        // Body bone of the same name, or the module's own bone moved onto the body skeleton.
        Transform FindOrAdopt(Transform bone, Equipped e)
        {
            if (!bone) return null;
            if (bones.TryGetValue(bone.name, out var own)) return own;
            foreach (var g in e.extraBones)
                if (g && bone.IsChildOf(g.transform)) return bone;
            var top = bone;
            while (top.parent && !bones.ContainsKey(top.parent.name)) top = top.parent;
            if (!top.parent) return bone;
            top.SetParent(bones[top.parent.name], false);
            e.extraBones.Add(top.gameObject);
            return bone;
        }

        void Detach(SlotId slot)
        {
            if (!equipped.TryGetValue(slot, out var e)) return;
            equipped.Remove(slot);
            swing.Remove(slot);
            e.gear?.Release();
            foreach (var r in e.renderers)
                foreach (var m in r.sharedMaterials)
                {
                    tinted.RemoveAll(t => t.material == m);
                    Kill(m);
                }
            foreach (var g in e.extraBones) Kill(g);
            KillMeshes(e);
            Kill(e.container);
        }

        // ---------------------------------------------------------------- colours

        static string CleanName(string n)
        {
            n = n.Replace(" (Instance)", "");
            int dot = n.LastIndexOf('.');
            return dot > 0 && int.TryParse(n.Substring(dot + 1), out _) ? n.Substring(0, dot) : n;
        }

        // Every outfit and hat uses the same material names, so their colours are kept per slot: "Upper/ClothMain".
        static string ChannelOf(string material, SlotId? slot) =>
            material.StartsWith("Blush") ? "Blush" : slot != null && (material.StartsWith("Cloth") || material.StartsWith("Gear") || slot == SlotId.Hat) ? slot + "/" + material : material;

        /// <summary>What an outfit colour is on the piece worn now, null for every other colour.</summary>
        public string OutfitColorName(string channel)
        {
            int cut = channel.IndexOf('/');
            if (cut < 0 || !Enum.TryParse(channel.Substring(0, cut), out SlotId slot)) return null;
            int i = GetEquipped(slot);
            string material = channel.Substring(cut + 1);
            return (i < 0 ? null : catalog.Find(slot).modules[i].colorNames.Find(n => n.material == material)?.label) ?? material;
        }

        void SetupMaterials(Renderer r, SlotId? slot = null, string module = "")
        {
            var src = r.sharedMaterials;
            var dst = new Material[src.Length];
            for (int i = 0; i < src.Length; i++)
            {
                string name = src[i] ? CleanName(src[i].name) : "Default";
                // Blender writes linear values into the FBX, Unity reads them as sRGB.
                Color c = src[i] ? src[i].color.gamma : Color.white;
                var m = new Material(catalog.shader) { name = name };
                bool isEye = IsIris(name);
                bool clear = name.StartsWith("Blush") || name == "WingMembrane" || name == "HatVisor";
                bool white = name == EyeWhite;
                bool unlit = isEye || clear || name == EyeWhite || name == Lash || name == Brow || name == "EyelidLine" || name.StartsWith("Mouth") || name.StartsWith("GearGlow");

                var tex = catalog.textures.Find(t => t.material == name);
                if (tex != null) m.SetTexture("_BaseMap", tex.texture);
                if (isEye) c = Color.white;
                if (name.StartsWith("Blush")) c.a = 0.62f;
                if (name == "WingMembrane") c.a = 0.6f;
                if (name == "HatVisor") c.a = 0.17f;
                m.SetFloat("_Unlit", unlit ? 1 : 0);
                if (white) m.SetFloat("_Stencil", 1);
                if (isEye)
                {
                    // After everything solid, so that lids and hair in front can hide it.
                    m.SetFloat("_Stencil", 1);
                    m.SetFloat("_StencilComp", (float)UnityEngine.Rendering.CompareFunction.Equal);
                    m.SetFloat("_StencilPass", (float)UnityEngine.Rendering.StencilOp.Keep);
                    m.SetFloat("_ZWrite", 0);
                    m.SetFloat("_Nearer", 0.006f);
                    m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent - 10;
                }
                if (clear)
                {
                    m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    m.SetFloat("_ZWrite", 0);
                    m.SetOverrideTag("RenderType", "Transparent");
                    m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent + (name == "HatVisor" ? 1 : 0);     // the glass lies over the blush
                }
                dst[i] = m;
                var t = new Tinted { material = m, channel = ChannelOf(name, slot), original = c, kind = VinylLook.KindOf(name, module) };
                tinted.Add(t);
                if (vinyl) Dress(t);
            }
            r.sharedMaterials = dst;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // ---------------------------------------------------------------- look

        bool vinyl, looksOld;
        float nextLook;

        /// <summary>Off = flat toon shades, on = a soft vinyl figure.</summary>
        public bool Vinyl
        {
            get => vinyl;
            set
            {
                if (vinyl == value || value && !catalog.vinylShader) return;
                vinyl = value;
                foreach (var t in tinted) Dress(t);
                if (!vinyl && TryGetComponent<VinylLook>(out var look)) Kill(look);
                Changed?.Invoke();
                looksOld = true;
            }
        }

        void Dress(Tinted t)
        {
            var m = t.material;
            int queue = m.renderQueue;
            m.shader = vinyl ? catalog.vinylShader : catalog.shader;
            m.renderQueue = queue;
            if (vinyl) m.SetFloat("_Kind", (float)t.kind);
            looksOld = true;
        }

        /// <summary>Works out anew what hair, hat and chin throw their shade on. Happens by itself while playing; null in the toon look.</summary>
        public VinylLook RefreshLook()
        {
            looksOld = false;
            if (!vinyl || !body) return null;
            if (!TryGetComponent<VinylLook>(out var look)) look = gameObject.AddComponent<VinylLook>();
            var skin = new List<Renderer>(); var around = new List<Renderer>(); var all = new List<Material>();
            foreach (var r in body.GetComponentsInChildren<MeshFilter>()) if (r.name == "Head_Base") skin.Add(r.GetComponent<Renderer>());
            foreach (var e in equipped) if (IsHair(e.Key) || e.Key == SlotId.Hat) around.AddRange(e.Value.renderers);
            // Hats and hair ties would lie in the shade they throw themselves.
            foreach (var t in tinted) if (!t.channel.StartsWith("Hat/") && t.channel != "HairTie") all.Add(t.material);
            var eyes = equipped.TryGetValue(SlotId.Eyes, out var seen) && seen.renderers.Count > 0 ? seen.renderers[0] : null;
            look.Refresh(bones["Head"], restFromHead, skin, around, eyes, all);
            return look;
        }

        /// <summary>Colour channels (material names) used by a slot; null = the body itself.</summary>
        public List<string> ChannelsOf(SlotId? slot)
        {
            var list = new List<string>();
            IEnumerable<Renderer> rs;
            if (slot == null) rs = body.GetComponentsInChildren<Renderer>();
            else if (equipped.TryGetValue(slot.Value, out var e)) rs = e.renderers;
            else return list;
            foreach (var r in rs)
            {
                if (slot == null && !IsBodyRenderer(r)) continue;
                foreach (var m in r.sharedMaterials)
                {
                    string c = ChannelOf(m.name, slot);
                    if (!list.Contains(c)) list.Add(c);
                }
            }
            return list;
        }

        bool IsBodyRenderer(Renderer r)
        {
            foreach (var e in equipped.Values) if (e.renderers.Contains(r)) return false;
            return true;
        }

        public Color GetColor(string channel)
        {
            var t = tinted.Find(x => x.channel == channel);
            return t != null ? Resolve(t) : Color.white;
        }

        public bool HasCustomColor(string channel) => colors.ContainsKey(channel);

        public void SetColor(string channel, Color c)
        {
            colors[channel] = c;
            ApplyColors();
            Changed?.Invoke();
        }

        public void ClearColor(string channel)
        {
            colors.Remove(channel);
            ApplyColors();
            Changed?.Invoke();
        }

        Color Resolve(Tinted t)
        {
            Color c = t.original;
            if (colors.TryGetValue(t.channel, out var own)) c = own;
            else if ((t.channel == Mustache || t.channel == Beard) && colors.TryGetValue(Hair, out var head)) c = head;
            // Parts modelled in the skin or hair colour (horn roots, animal fur) follow it.
            else if (colors.TryGetValue(Skin, out var skin) && Same(t.original, Skin)) c = skin;
            else if (t.channel.IndexOf('/') < 0 && colors.TryGetValue(Hair, out var hair) && Same(t.original, Hair)) c = hair;     // not gold on hats, clothes and gear
            c.a = t.original.a;
            return c;
        }

        bool Same(Color c, string channel)
        {
            Color o;
            if (!bodyColors.TryGetValue(channel, out o))
            {
                var t = tinted.Find(x => x.channel == channel);
                if (t == null) return false;
                o = t.original;
            }
            return Mathf.Abs(c.r - o.r) + Mathf.Abs(c.g - o.g) + Mathf.Abs(c.b - o.b) < 0.03f;
        }

        void ApplyColors()
        {
            foreach (var t in tinted)
            {
                t.material.SetColor("_BaseColor", Resolve(t));
                if (IsIris(t.channel)) t.material.SetTexture("_BaseMap", IrisPicture(t.channel, pupil));
            }
        }

        public void SetIris(int index)
        {
            iris = Mathf.Clamp(index, 0, Mathf.Max(0, catalog.irises.Count - 1));
            ApplyColors();
            Changed?.Invoke();
        }

        /// <summary>-1 = the usual pupil of the eyes.</summary>
        public void SetPupil(int index)
        {
            pupil = Mathf.Clamp(index, -1, catalog.pupils.Count - 1);
            ApplyColors();
            Changed?.Invoke();
        }

        static bool IsIris(string material) => material == IrisMaterial || material.StartsWith("Eye_");

        Texture2D IrisPicture(string material, int pupilIndex) =>
            pupilIndex >= 0 && iris < catalog.pupils[pupilIndex].textures.Count ? catalog.pupils[pupilIndex].textures[iris]
            : material == IrisMaterial && iris < catalog.irises.Count ? catalog.irises[iris].texture
            : catalog.textures.Find(t => t.material == material)?.texture;

        /// <summary>The iris as it looks on the eyes worn now with pupil number <paramref name="pupilIndex"/>.</summary>
        public Texture2D IrisPicture(int pupilIndex) => IrisPicture(ChannelsOf(SlotId.Eyes).Find(IsIris) ?? IrisMaterial, pupilIndex);

        /// <summary>Yandere and menhera eyes have their own iris picture unless another pupil is chosen.</summary>
        public bool CanChangeIris => pupil >= 0 || ChannelsOf(SlotId.Eyes).Contains(IrisMaterial);

        // ---------------------------------------------------------------- shapes

        static int ShapeIndex(Mesh mesh, string shape)
        {
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string n = mesh.GetBlendShapeName(i);
                if (n == shape || n.EndsWith("." + shape)) return i;
            }
            return -1;
        }

        public List<ShapePair> SlidersOf(SlotId slot)
        {
            var list = new List<ShapePair>();
            if (slot == SlotId.HairTie || !equipped.TryGetValue(slot, out var e)) return list;      // ties follow the hair
            if (slot == SlotId.Eyes) list.AddRange(Gaze);
            if (e.warped) list.AddRange(WarpsOf(slot));
            if (e.tail != null && e.tail.HasBones) list.AddRange(TailBends);
            if (e.wings != null && e.wings.HasBones) list.Add(WingSwing);
            if (e.gear != null) list.AddRange(GearMoves);
            foreach (var p in ShapePairs)
                foreach (var r in e.renderers)
                    if (r is SkinnedMeshRenderer s && ShapeIndex(s.sharedMesh, p.positive) >= 0) { list.Add(p); break; }
            return list;
        }

        public float GetShape(SlotId slot, ShapePair p) => shapes.TryGetValue(slot + p.positive, out var v) ? v : 0f;

        /// <summary>-1 to 1, 0 is the modelled shape.</summary>
        public void SetShape(SlotId slot, ShapePair p, float value)
        {
            shapes[slot + p.positive] = Mathf.Clamp(value, -1f, 1f);
            ApplyShapes(slot, !p.positive.StartsWith("Gaze_"));
            if (IsHair(slot)) GrowHat();
        }

        /// <summary>Moves the irises: x from -1 (to the right of the character) to 1 (to its left), y from -1 (down) to 1 (up). Can be called every frame.</summary>
        public void Look(Vector2 to)
        {
            shapes[SlotId.Eyes + "Gaze_X"] = Mathf.Clamp(to.x, -1f, 1f);
            shapes[SlotId.Eyes + "Gaze_Y"] = Mathf.Clamp(to.y, -1f, 1f);
            ShowLook();
        }

        /// <summary>Where the irises look now.</summary>
        public Vector2 LooksAt => new Vector2(WarpValue(SlotId.Eyes, "Gaze_X"), WarpValue(SlotId.Eyes, "Gaze_Y"));

        void ShowLook()
        {
            if (equipped.TryGetValue(SlotId.Eyes, out var e) && e.warped) IrisDisc.Look(e.warped, LooksAt, Mathf.Max(0, WarpValue(SlotId.Eyes, "Gaze_Apart")));
        }

        /// <summary>For files: irises cut off at the lids as modelled, because other programs show a whole disc over the face.</summary>
        internal void CutIrises(bool cut)
        {
            cutIrises = cut;
            if (!equipped.TryGetValue(SlotId.Eyes, out var e)) return;
            e.warp = null;
            ApplyShapes(SlotId.Eyes);
        }

        public void ClearShapes(SlotId slot)
        {
            foreach (var p in SlidersOf(slot)) shapes.Remove(slot + p.positive);
            ApplyShapes(slot);
            if (IsHair(slot)) GrowHat();
            Changed?.Invoke();
        }

        float WarpValue(SlotId slot, string key) => shapes.TryGetValue(slot + key, out var v) ? v : 0f;

        static int SubmeshOf(Renderer r, bool iris) => Array.FindIndex(r.sharedMaterials,
            m => iris ? IsIris(m.name) : m.name == EyeWhite);

        void ApplyWarp(SlotId slot, Equipped e)
        {
            if (!e.warped) return;
            bool brow = slot == SlotId.EyeBrow, any = false;
            int irisMesh = SubmeshOf(e.warped, true), whiteMesh = SubmeshOf(e.warped, false);
            bool whole = irisMesh >= 0 && whiteMesh >= 0 && !cutIrises;
            var toRest = RestMatrix(e.warped.transform);
            if (whole && !e.wholeEyes)
            {
                e.wholeEyes = IrisDisc.Whole(e.original, irisMesh, toRest, headSurface);
                e.movingEyes = Instantiate(e.wholeEyes);
                e.movingEyes.name = e.original.name;
                IrisDisc.AddLooks(e.movingEyes, irisMesh, toRest, headSurface);
            }
            foreach (var p in WarpsOf(slot)) any |= WarpValue(slot, p.positive) != 0;
            var old = e.warpedMesh;
            e.warpedMesh = null;
            if (any)
            {
                if (e.warp == null) e.warp = new FaceWarp(whole ? e.wholeEyes : e.original, toRest, headSurface, brow, irisMesh, whiteMesh, whole);
                e.warpedMesh = e.warp.Create(new FaceWarp.Settings
                {
                    up = WarpValue(slot, "Warp_Up") * (!brow ? 0.02f : WarpValue(slot, "Warp_Up") > 0 ? 0.035f : 0.015f),
                    spacing = WarpValue(slot, "Warp_Spacing") * (brow ? 0.025f : 0.02f),
                    angle = WarpValue(slot, "Warp_Angle") * (brow ? 30f : 15f),
                    lid = Mathf.Tan(WarpValue(slot, "Warp_Lid") * 17f * Mathf.Deg2Rad),
                    length = Mathf.Pow(brow ? 1.7f : 1.25f, WarpValue(slot, "Warp_Length")),
                    thickness = Mathf.Pow(brow ? 3f : 1.3f, WarpValue(slot, "Warp_Thickness")),
                    arch = 1 + WarpValue(slot, "Warp_Arch") * 2f,
                });
            }
            e.warped.sharedMesh = any ? e.warpedMesh : whole ? e.movingEyes : e.original;
            Kill(old);
        }

        public void SetExpression(string shape)
        {
            expression = shape;
            ApplyShapes(SlotId.Eyes, false);
            ApplyShapes(SlotId.EyeBrow, false);
            ApplyShapes(SlotId.Mouth, false);
            Changed?.Invoke();
        }

        void ApplyShapes(SlotId slot, bool reshape = true)
        {
            player.Pause();
            if (slot == SlotId.HairTail) ApplyShapes(SlotId.HairTie, reshape);
            if (!equipped.TryGetValue(slot, out var e)) return;
            if (reshape) ApplyWarp(slot, e);
            e.gear?.Apply(new Vector3(WarpValue(slot, GearPose.MoveX), WarpValue(slot, GearPose.MoveY), WarpValue(slot, GearPose.MoveZ)),
                new Vector3(WarpValue(slot, GearPose.Tilt), WarpValue(slot, GearPose.Roll), WarpValue(slot, GearPose.Turn)), WarpValue(slot, GearPose.Size));
            e.wings?.Apply(WarpValue(slot, WingPose.Angle), transform.up);
            e.tail?.Apply(WarpValue(slot, TailPose.Angle), WarpValue(slot, TailPose.Curve), transform.right);
            foreach (var r in e.renderers)
            {
                var s = r as SkinnedMeshRenderer;
                if (!s) continue;
                foreach (var p in ShapePairs)
                {
                    float v = GetShape(slot == SlotId.HairTie ? SlotId.HairTail : slot, p);
                    SetWeight(s, p.positive, Mathf.Max(0, v));
                    SetWeight(s, p.negative, Mathf.Max(0, -v));
                }
                foreach (var x in ExpressionShapes)
                    if (x != "") SetWeight(s, x, x == expression ? 1 : 0);
            }
            if (slot == SlotId.Eyes) ShowLook();
            looksOld = true;
        }

        static void SetWeight(SkinnedMeshRenderer s, string shape, float value)
        {
            int i = ShapeIndex(s.sharedMesh, shape);
            if (i >= 0) s.SetBlendShapeWeight(i, value * 100f);
        }

        static void Kill(UnityEngine.Object o)
        {
            if (!o) return;
            if (Application.isPlaying)
            {
                if (o is GameObject g) g.SetActive(false);
                Destroy(o);
            }
            else DestroyImmediate(o);
        }
    }
}
