using UnityEngine;
using UnityEngine.EventSystems;

namespace SDCharacterBuilder
{
    /// <summary>Camera for the customizer: drag turns the character, the wheel zooms.</summary>
    public class CharacterView : MonoBehaviour, IDragHandler, IScrollHandler
    {
        public enum Shot { Body, Face, Feet }

        [SerializeField] Camera cam;
        [SerializeField] Transform target;
        [SerializeField] RectTransform panel;

        float yaw, zoom = 1f, height = 0.5f, distance = 3f, goalHeight, goalDistance;

        public void Setup(Camera c, Transform t, RectTransform p) { cam = c; target = t; panel = p; }

        public float Yaw { get => yaw; set => yaw = value; }

        void Awake() { Focus(Shot.Body); height = goalHeight; distance = goalDistance; }

        public Shot Current { get; private set; }

        public void Focus(Shot shot)
        {
            Current = shot;
            zoom = 1f;
            switch (shot)
            {
                case Shot.Face: goalHeight = 0.80f; goalDistance = 1.6f; break;
                case Shot.Feet: goalHeight = 0.15f; goalDistance = 1.5f; break;
                default: goalHeight = 0.50f; goalDistance = 3.35f; break;
            }
        }

        public void OnDrag(PointerEventData e) => yaw -= e.delta.x * 0.4f;

        public void OnScroll(PointerEventData e) => zoom = Mathf.Clamp(zoom - e.scrollDelta.y * 0.08f, 0.45f, 1.5f);

        /// <summary>Small front picture of the character for the save list.</summary>
        public byte[] Snapshot(int size)
        {
            var go = new GameObject("Snapshot");
            var c = go.AddComponent<Camera>();
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            c.CopyFrom(cam);
            c.enabled = false; c.rect = new Rect(0, 0, 1, 1);
            c.transform.position = target.TransformPoint(new Vector3(0, 0.62f, 2.6f));
            c.transform.LookAt(target.TransformPoint(new Vector3(0, 0.62f, 0)));
            var req = new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = rt };
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(c, req);
            var old = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(size, size, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, size, size), 0, 0); t.Apply();
            RenderTexture.active = old;
            var png = t.EncodeToPNG();
            Destroy(t); Destroy(rt); Destroy(go);
            return png;
        }

        void LateUpdate()
        {
            if (!cam || !target) return;
            float k = 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime);
            height = Mathf.Lerp(height, goalHeight, k);
            distance = Mathf.Lerp(distance, goalDistance * zoom, k);
            target.localRotation = Quaternion.Euler(0, yaw, 0);

            // The camera draws only the part of the screen left of the panel.
            float share = panel ? panel.rect.width * panel.lossyScale.x / Screen.width : 0f;
            cam.rect = new Rect(0, 0, Mathf.Clamp(1f - share, 0.1f, 1f), 1);
            // Keep the character in frame in narrow windows.
            float fit = Mathf.Max(1f, 0.85f / cam.aspect);
            cam.transform.position = target.position + new Vector3(0, height, distance * fit);
            cam.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }
}
