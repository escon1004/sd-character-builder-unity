using System.Collections.Generic;
using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>A finished character made by <see cref="CharacterMerger"/>. Its parts can no longer be changed.</summary>
    [DisallowMultipleComponent]
    public class MergedCharacter : MonoBehaviour
    {
        [SerializeField] SkinnedMeshRenderer body;

        // Made while the game runs, so they go away together with the character. Empty in a saved prefab.
        internal readonly List<Object> owned = new List<Object>();

        /// <summary>The one renderer of body, face, hair and clothes. Items in the hands and on the back are extra.</summary>
        public SkinnedMeshRenderer Body { get => body; internal set => body = value; }

        /// <summary>One of <see cref="CharacterCustomizer.ExpressionShapes"/>; an empty name is the default face.</summary>
        public void SetExpression(string shape)
        {
            var mesh = body.sharedMesh;
            foreach (var x in CharacterCustomizer.ExpressionShapes)
            {
                int i = x == "" ? -1 : mesh.GetBlendShapeIndex(x);
                if (i >= 0) body.SetBlendShapeWeight(i, x == shape ? 100 : 0);
            }
        }

        /// <summary>Moves the irises like <see cref="CharacterCustomizer.Look"/>.</summary>
        public void Look(Vector2 to) => IrisDisc.Look(body, to);

        void OnDestroy()
        {
            foreach (var o in owned) if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
            owned.Clear();
        }
    }
}
