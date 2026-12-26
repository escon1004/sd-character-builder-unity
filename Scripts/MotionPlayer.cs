using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SDCharacterBuilder
{
    /// <summary>
    /// Plays humanoid clips on the body so that motions can be tried out in the app.
    /// Changing clothes or sliders needs the standing pose, so it pauses for that and goes on in the same frame.
    /// </summary>
    public class MotionPlayer
    {
        const double Breath = 0.5;      // seconds between two turns of a motion that does not loop

        readonly GameObject body;
        readonly List<(Transform bone, Vector3 position, Quaternion rotation, Vector3 scale)> rest = new List<(Transform, Vector3, Quaternion, Vector3)>();
        Animator animator;
        Avatar avatar;
        PlayableGraph graph;
        AnimationClipPlayable playable;
        AnimationClip clip;
        double time;
        HumanPoseHandler handler;
        HumanPose pose;

        public MotionPlayer(GameObject body) { this.body = body; }

        public bool Running { get; private set; }
        /// <summary>A motion is chosen but the character stands still now.</summary>
        public bool Waiting => clip && !Running;

        public void Play(AnimationClip c) { Pause(); clip = c; time = 0; }

        /// <summary>Goes on where it stopped. Call in the standing pose; the avatar is made from the T-pose.</summary>
        public void Resume(Avatar tPose)
        {
            rest.Clear();
            foreach (var t in body.GetComponentsInChildren<Transform>()) if (t != body.transform) rest.Add((t, t.localPosition, t.localRotation, t.localScale));
            avatar = tPose;
            if (!animator && !body.TryGetComponent(out animator)) animator = body.AddComponent<Animator>();
            animator.enabled = true;
            animator.avatar = avatar;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("Motion");
            playable = AnimationClipPlayable.Create(graph, clip);
            playable.SetApplyFootIK(false);      // the clips hold no foot targets, the legs would fold up
            playable.SetTime(time);
            AnimationPlayableOutput.Create(graph, "Body", animator).SetSourcePlayable(playable);
            graph.Play();
            graph.Evaluate(0);
            Running = true;
        }

        /// <summary>Back to the standing pose. The motion goes on with the next Resume.</summary>
        public void Pause()
        {
            if (!Running) return;
            Running = false;
            handler?.Dispose(); handler = null;
            time = playable.GetTime();
            graph.Destroy();
            if (animator) { animator.avatar = null; animator.enabled = false; }
            foreach (var r in rest)
                if (r.bone) { r.bone.localPosition = r.position; r.bone.localRotation = r.rotation; r.bone.localScale = r.scale; }
            if (Application.isPlaying) Object.Destroy(avatar); else Object.DestroyImmediate(avatar);
        }

        public void Stop() { Pause(); clip = null; }

        /// <summary>Call once per frame: motions that do not loop start again after a short rest.</summary>
        public void Tick() { if (Running && !clip.isLooping && playable.GetTime() > clip.length + Breath) playable.SetTime(0); }

        /// <summary>Swaps left and right of the pose shown now.</summary>
        public void Mirror()
        {
            // Read at the origin so that the place and the direction of the character do not matter.
            var root = body.transform;
            Vector3 at = root.position; var turn = root.rotation;
            root.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            handler = handler ?? new HumanPoseHandler(avatar, root);
            handler.GetHumanPose(ref pose);
            var from = (float[])pose.muscles.Clone();
            for (int i = 0; i < from.Length; i++) pose.muscles[i] = MirrorOf[i] == i ? from[i] * SignOf[i] : from[MirrorOf[i]];
            pose.bodyPosition.x = -pose.bodyPosition.x;
            pose.bodyRotation = Flip(pose.bodyRotation);
            handler.SetHumanPose(ref pose);
            root.SetPositionAndRotation(at, turn);
        }

        public static Quaternion Flip(Quaternion q) => new Quaternion(q.x, -q.y, -q.z, q.w);

        static readonly int[] MirrorOf = MakeMirror();
        static readonly float[] SignOf = System.Array.ConvertAll(HumanTrait.MuscleName, n => n.Contains("Left-Right") ? -1f : 1f);

        static int[] MakeMirror()
        {
            var names = HumanTrait.MuscleName; var list = new int[names.Length];
            for (int i = 0; i < list.Length; i++)
            {
                string n = names[i];
                int other = n.StartsWith("Left ") ? System.Array.IndexOf(names, "Right " + n.Substring(5)) : n.StartsWith("Right ") ? System.Array.IndexOf(names, "Left " + n.Substring(6)) : i;
                list[i] = other < 0 ? i : other;
            }
            return list;
        }

        /// <summary>Bends an arm so that the wrist reaches the target; the elbow stays on its side.</summary>
        public static void Reach(Transform upper, Transform lower, Transform hand, Vector3 target)
        {
            Vector3 from = upper.position, elbow = lower.position - from, way = target - from;
            float a = elbow.magnitude, b = (hand.position - lower.position).magnitude;
            float d = Mathf.Clamp(way.magnitude, Mathf.Abs(a - b) + 0.001f, (a + b) * 0.999f);
            way.Normalize();
            var side = Vector3.ProjectOnPlane(elbow, way).normalized;
            float along = (a * a + d * d - b * b) / (2 * d);
            var bend = way * along + side * Mathf.Sqrt(Mathf.Max(0, a * a - along * along));
            upper.rotation = Quaternion.FromToRotation(elbow, bend) * upper.rotation;
            lower.rotation = Quaternion.FromToRotation(hand.position - lower.position, from + way * d - lower.position) * lower.rotation;
        }

        /// <summary>Humanoid description of the body. It has to stand in the T-pose with open hands.</summary>
        public static Avatar MakeAvatar(GameObject root)
        {
            var human = new List<HumanBone>(); var skeleton = new List<SkeletonBone>(); var names = new HashSet<string>();
            foreach (var t in root.GetComponentsInChildren<Transform>())
                if ((t == root.transform || !t.GetComponent<Renderer>()) && names.Add(t.name))
                    skeleton.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });
            foreach (var h in HumanTrait.BoneName)
            {
                // "LeftUpperArm" is Left_UpperArm here, "Left Little Proximal" is Left_PinkyProximal.
                string n = h.Replace(" ", "").Replace("Little", "Pinky");
                n = n.StartsWith("Left") ? "Left_" + n.Substring(4) : n.StartsWith("Right") ? "Right_" + n.Substring(5) : n;
                if (names.Contains(n)) human.Add(new HumanBone { boneName = n, humanName = h, limit = new HumanLimit { useDefaultValues = true } });
            }
            return AvatarBuilder.BuildHumanAvatar(root, new HumanDescription { human = human.ToArray(), skeleton = skeleton.ToArray(), upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f, armStretch = 0.05f, legStretch = 0.05f });
        }
    }
}
