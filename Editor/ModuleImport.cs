using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SDCharacterBuilder.EditorTools
{
    /// <summary>Import settings of the parts in this package.</summary>
    class ModuleImport : AssetPostprocessor
    {
        const string Root = "Packages/com.bluestargames.sdcharacterbuilder";

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Root + "/Modules/")) return;
            var m = (ModelImporter)assetImporter;
            // Generic keeps the skin weights; None would drop them.
            m.animationType = ModelImporterAnimationType.Generic;
            m.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
            m.importAnimation = false;
            m.importCameras = m.importLights = false;
            m.isReadable = true;      // the exporters read the vertices
            m.optimizeGameObjects = false;
            m.preserveHierarchy = true;
            m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        }

        public override uint GetVersion() => 2;

        const float BoneScale = 100f;        // the body's skeleton is in centimetres

        // Modules exported in metres get the same bone scale as the body; otherwise they come out 100 times too big on it.
        void OnPostprocessModel(GameObject model)
        {
            if (!assetPath.StartsWith(Root + "/Modules/")) return;
            var hips = model.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Hips");
            if (!hips || !hips.parent || hips.parent == model.transform) return;
            float k = BoneScale / hips.lossyScale.x;
            if (Mathf.Abs(k - 1) < 0.01f) return;
            hips.parent.localScale *= k;
            foreach (var t in hips.parent.GetComponentsInChildren<Transform>()) if (t != hips.parent) t.localPosition /= k;
            var shrink = Matrix4x4.Scale(Vector3.one / k);
            var done = new HashSet<Mesh>();
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                if (r.sharedMesh && r.bones.Length > 0 && done.Add(r.sharedMesh))
                    r.sharedMesh.bindposes = r.sharedMesh.bindposes.Select(b => shrink * b).ToArray();
        }

        void OnPreprocessTexture()
        {
            bool thumb = assetPath.StartsWith(Root + "/Thumbnails/");
            if (!thumb && !assetPath.StartsWith(Root + "/Textures/")) return;
            var t = (TextureImporter)assetImporter;
            t.alphaIsTransparency = true;
            t.wrapMode = TextureWrapMode.Clamp;
            t.textureCompression = TextureImporterCompression.CompressedHQ;
            t.mipmapEnabled = true;
        }
    }
}
