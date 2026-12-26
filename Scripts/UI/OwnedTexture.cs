using UnityEngine;

namespace SDCharacterBuilder
{
    /// <summary>Frees a texture made at run time together with the object that shows it.</summary>
    public class OwnedTexture : MonoBehaviour
    {
        public Texture2D texture;
        void OnDestroy() { if (texture) Destroy(texture); }
    }
}
