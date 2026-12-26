using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    public enum SlotId { HairBase, HairFront, HairBack, HairTail, Eyes, Mouth, Blush, EarSide, EarTop, Horn, Wing, EyeBrow, Tail, HairTie, Inner, Shoes, HairSide, HairExtra, Upper, Lower, Hands, Hat, HandLeft, HandRight, Back, Waist, Mustache, Beard }

    /// <summary>List of every swappable module. Filled by "Tools/SD Character Builder/Import Modules".</summary>
    public class ModuleCatalog : ScriptableObject
    {
        /// <summary>Version of a hair tie made for one tied hairstyle.</summary>
        [Serializable] public class Fit { public string hair; public GameObject prefab; }

        [Serializable] public class Module
        {
            public string id;
            public string label;
            public GameObject prefab;
            public Texture2D thumbnail;
            [Tooltip("Worn instead by male characters; empty = the same for both")] public GameObject malePrefab;
            public Texture2D maleThumbnail;
            [Tooltip("Hair ties only: one version per tied hairstyle")] public List<Fit> fits = new List<Fit>();

            [Tooltip("Clothes and shoes only: vertices of the body that lie under them")] public int[] covers = new int[0];
            [Tooltip("Not offered to female characters")] public bool maleOnly;
            [Tooltip("Not offered to male characters")] public bool femaleOnly;

            [Tooltip("Shoes only: the toes point down by this many degrees")] public float footPitch;
            [Tooltip("Shoes only: the soles lift the character by this many metres")] public float lift;
            [Tooltip("Shoes only: the skin is left out below this height, in metres")] public float hideBelow;

            [Tooltip("Gear only: how it lies in the slot before the sliders, in metres")] public Vector3 gearMove;
            [Tooltip("Gear only: the same in degrees")] public Vector3 gearTurn;
            [Tooltip("Gear only: the item whose motions fit this one too, empty = none")] public string motionsOf = "";

            [Tooltip("Outfits only: parts of the body that lie under this piece")] public List<Zone> hides = new List<Zone>();
            [Tooltip("Long trousers only: shoes are left out above this height, in metres")] public float hem;
            [Tooltip("Tops only: the hem may be tucked into trousers or a skirt")] public bool canTuck;
            [Tooltip("Trousers and skirts with a thick belt only: such tops are tucked in at this height, in metres")] public float tuckTop;
            [Tooltip("One-piece clothes: worn as a top, takes the place of trousers and skirts too")] public bool fullBody;
            [Tooltip("Outfits only: the accent colour glows, so it gets no shade")] public bool glows;
            [Tooltip("Outfits and hats only: what each material is on this piece, for the colour titles")] public List<ColorName> colorNames = new List<ColorName>();

            [Tooltip("Hats only: other modules that stay out of sight while it is worn")] public List<string> hideModules = new List<string>();
            [Tooltip("Hats only: hair above this plane is left out; direction and distance in the modelled pose")] public Vector4 hairAbove;
            [Tooltip("Hats only: the point it grows from")] public Vector3 pivot;
            [Tooltip("Hats only: how much bigger it gets on the fullest hair, 0.07 = 7 %")] public float grow;
            [Tooltip("Closed helmets only: the room for hair inside, the helmet cuts off the rest; side 0 = none")] public HairRoom room;
            [Tooltip("Hats over the ears only: ears are cut off where they would come through this room; side 0 = none")] public HairRoom earRoom;

            public bool FitsFor(bool male) => male ? !femaleOnly : !maleOnly;
            public GameObject PrefabFor(bool male) => male && malePrefab ? malePrefab : prefab;
            public Texture2D ThumbnailFor(bool male) => male && maleThumbnail ? maleThumbnail : thumbnail;
        }

        /// <summary>Part of the modelled pose in metres: distance from the middle and height.</summary>
        [Serializable] public struct Zone
        {
            public float sideMin, sideMax, bottom, top;
            public Zone(float a, float b, float c, float d) { sideMin = a; sideMax = b; bottom = c; top = d; }
            public bool Contains(Vector3 p) { float s = Mathf.Abs(p.x); return s >= sideMin && s <= sideMax && p.y >= bottom && p.y <= top; }
        }

        [Serializable] public class ColorName { public string material, label; }

        [Serializable] public class Slot
        {
            public SlotId id;
            public string label;
            [Tooltip("The slot may be left empty")] public bool optional;
            [Tooltip("Module worn at the start, -1 = none")] public int defaultIndex;
            [Tooltip("The same for male characters, -1 = no difference")] public int maleDefaultIndex = -1;
            public int DefaultFor(bool male) => male && maleDefaultIndex >= 0 ? maleDefaultIndex : defaultIndex;
            public List<Module> modules = new List<Module>();
        }

        [Serializable] public class IrisOption { public string label; public Texture2D texture; public Color swatch; }

        /// <summary>A pupil shape with one picture per iris colour, in the order of <see cref="irises"/>.</summary>
        [Serializable] public class PupilOption { public string id, label; public List<Texture2D> textures = new List<Texture2D>(); }

        [Serializable] public class MaterialTexture { public string material; public Texture2D texture; }

        public GameObject body;
        public Shader shader;
        [Tooltip("The second look: a soft vinyl figure")] public Shader vinylShader;
        public List<Slot> slots = new List<Slot>();
        public List<IrisOption> irises = new List<IrisOption>();
        /// <summary>Shade of the muscles, front and back side by side.</summary>
        public Texture2D muscleShade;
        [Tooltip("Pupils that replace the usual one, for example snake slits")]
        public List<PupilOption> pupils = new List<PupilOption>();
        [Tooltip("Textures used by a material name, for example blush masks")]
        /// <summary>A motion that can be tried out in the app.</summary>
        [Serializable] public class Motion { public string id, label; public AnimationClip clip; public bool fight;
            [Tooltip("The item the motion is made for and the hand that holds it; held in the other hand, the motion is mirrored")] public string item = ""; public SlotId hand = SlotId.HandRight;
            [Tooltip("What the other hand holds: an arrow for the bow, tongs for the smith")] public string other = "";
            [Tooltip("The heading above it in the list")] public string group = "";
            [Tooltip("Two-handed motions: where the free hand holds the item")] public bool twoHands; public Vector3 supportMove, supportTurn;
            [Tooltip("Wings, if worn: seconds for one flap and degrees up and down")] public float flapTime = 1.6f, flapAngle = 10; }
        public List<Motion> motions = new List<Motion>();
        public List<MaterialTexture> textures = new List<MaterialTexture>();

        public Slot Find(SlotId id) => slots.Find(s => s.id == id);
    }
}
