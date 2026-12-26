using System;
using System.IO;
using UnityEngine;

namespace SDCharacterBuilder.Export
{
    public static class CharacterExport
    {
        /// <summary>Set by the editor code; null in a build, where prefabs do not exist.</summary>
        public static Func<CharacterCustomizer, string, string> PrefabSaver;
        /// <summary>The same with all parts merged into one mesh.</summary>
        public static Func<CharacterCustomizer, string, string> MergedPrefabSaver;

        /// <summary>Next to Assets in the editor, in the user's data folder in a build.</summary>
        public static string Folder => Application.isEditor
            ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Exports"))
            : Path.Combine(Application.persistentDataPath, "Exports");

        public static string Fbx(CharacterCustomizer c, string name) => Write(name, ".fbx", p => FbxWriter.Write(ExportModel.From(c, name), p));
        public static string Glb(CharacterCustomizer c, string name) => Write(name, ".glb", p => GlbWriter.Write(ExportModel.From(c, name), p));

        static string Write(string name, string extension, Action<string> write)
        {
            string dir = Path.Combine(Folder, name);      // one folder per character
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, name + extension);
            write(path);
            return path;
        }
    }
}
