using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>Everything chosen for one character, stored as JSON.</summary>
    [Serializable]
    public class CharacterPreset
    {
        [Serializable] public class Worn { public string slot, module; }
        [Serializable] public class Tint { public string channel, color; }
        [Serializable] public class Shape { public string key; public float value; }

        public List<Worn> modules = new List<Worn>();
        public List<Tint> colors = new List<Tint>();
        public List<Shape> shapes = new List<Shape>();
        public string iris = "", pupil = "", expression = "";
        public float neck, armsDown;
        public bool male;

        // ---------------------------------------------------------------- files

        public static string Folder => Path.Combine(Application.persistentDataPath, "Characters");
        public static string FileOf(string name) => Path.Combine(Folder, name + ".json");
        public static string PictureOf(string name) => Path.Combine(Folder, name + ".png");
        public static bool Exists(string name) => File.Exists(FileOf(name));

        public static List<string> Names() => Directory.Exists(Folder)
            ? Directory.GetFiles(Folder, "*.json").OrderByDescending(File.GetLastWriteTime).Select(Path.GetFileNameWithoutExtension).ToList()
            : new List<string>();

        public void Save(string name, byte[] picture)
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FileOf(name), JsonUtility.ToJson(this, true));
            if (picture != null) File.WriteAllBytes(PictureOf(name), picture);
        }

        public static CharacterPreset Load(string name) => JsonUtility.FromJson<CharacterPreset>(File.ReadAllText(FileOf(name)));

        public static void Delete(string name)
        {
            File.Delete(FileOf(name));
            File.Delete(PictureOf(name));
        }

        /// <summary>A name that is safe as a file name, or an empty string.</summary>
        public static string CleanName(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars()) name = name.Replace(c.ToString(), "");
            return name.Trim().Trim('.');
        }
    }
}
