using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace TheSoulCollector.Editor
{
    public static class NpcAnimationTools
    {
        public class Rig
        {
            public GameObject root;
            public Transform model;
            public Transform[] bones;
            public string[] paths;
            public int hips;
        }

        public struct Pose
        {
            public Quaternion[] rotations;
            public Vector3 hips;
        }

        public static AnimationClip LoadSourceClip(string fbxPath)
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview"))
                {
                    return clip;
                }
            }

            return null;
        }

        public static AnimationClip CopyClip(string fbxPath, string outputPath, string pathPrefix, bool loop)
        {
            AnimationClip source = LoadSourceClip(fbxPath);
            AnimationClip clip = GetOrCreateClip(outputPath);
            clip.ClearCurves();
            clip.frameRate = source.frameRate;

            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(source))
            {
                if (binding.propertyName.StartsWith("m_LocalScale"))
                {
                    continue;
                }

                AnimationCurve curve = AnimationUtility.GetEditorCurve(source, binding);
                bool hipsDrift = binding.path.EndsWith("Hips") && (binding.propertyName == "m_LocalPosition.x" || binding.propertyName == "m_LocalPosition.z");

                if (hipsDrift)
                {
                    curve = RemoveDrift(curve);
                }

                EditorCurveBinding target = binding;
                target.path = pathPrefix + binding.path;
                AnimationUtility.SetEditorCurve(clip, target, curve);
            }

            SetLoop(clip, loop);
            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssets();
            return clip;
        }

        public static float MeasureWalkSpeed(string fbxPath, string prefabPath, string modelPath)
        {
            AnimationClip source = LoadSourceClip(fbxPath);
            Rig rig = CreateRig(prefabPath, modelPath);

            try
            {
                Transform left = FindBone(rig, "LeftFoot");
                Transform right = FindBone(rig, "RightFoot");
                Transform hips = rig.bones[rig.hips];
                int samples = Mathf.RoundToInt(source.length * 60f);
                List<float> speeds = new List<float>();
                Vector3 previousLeft = Vector3.zero;
                Vector3 previousRight = Vector3.zero;
                Vector3 previousHips = Vector3.zero;

                for (int i = 0; i <= samples; i++)
                {
                    source.SampleAnimation(rig.model.gameObject, i / 60f);
                    Vector3 l = left.position;
                    Vector3 r = right.position;
                    Vector3 h = hips.position;

                    if (i > 0)
                    {
                        Vector3 hipsDelta = h - previousHips;
                        hipsDelta.y = 0f;
                        Vector3 footDelta = (l.y < r.y ? l - previousLeft : r - previousRight) - hipsDelta;
                        footDelta.y = 0f;
                        speeds.Add(footDelta.magnitude * 60f);
                    }

                    previousLeft = l;
                    previousRight = r;
                    previousHips = h;
                }

                speeds.Sort();
                return speeds[speeds.Count / 2];
            }
            finally
            {
                Object.DestroyImmediate(rig.root);
            }
        }

        public static AnimationClip RetargetClip(AnimationClip source, string sourcePrefabPath, string sourceModelPath, string targetPrefabPath, string targetModelPath, string outputPath, float fps)
        {
            Rig from = CreateRig(sourcePrefabPath, sourceModelPath);
            Rig to = CreateRig(targetPrefabPath, targetModelPath);

            try
            {
                Dictionary<string, int> fromIndex = new Dictionary<string, int>();

                for (int i = 0; i < from.bones.Length; i++)
                {
                    fromIndex[BoneKey(from.bones[i].name)] = i;
                }

                Pose rest = ReadPose(to);
                Vector3 fromRestHips = from.bones[from.hips].localPosition;
                float hipsScale = rest.hips.y / fromRestHips.y;
                int[] map = new int[to.bones.Length];
                Quaternion[] offsets = new Quaternion[to.bones.Length];

                for (int i = 0; i < to.bones.Length; i++)
                {
                    map[i] = fromIndex.TryGetValue(BoneKey(to.bones[i].name), out int index) ? index : -1;

                    if (map[i] >= 0)
                    {
                        offsets[i] = Quaternion.Inverse(from.bones[map[i]].rotation) * to.bones[i].rotation;
                    }
                }

                int frameCount = Mathf.RoundToInt(source.length * fps);
                List<Pose> frames = new List<Pose>();

                for (int frame = 0; frame < frameCount; frame++)
                {
                    source.SampleAnimation(from.model.gameObject, frame / fps);

                    for (int i = 0; i < to.bones.Length; i++)
                    {
                        if (map[i] >= 0)
                        {
                            to.bones[i].rotation = from.bones[map[i]].rotation * offsets[i];
                        }
                        else
                        {
                            to.bones[i].localRotation = rest.rotations[i];
                        }
                    }

                    to.bones[to.hips].localPosition = rest.hips + (from.bones[from.hips].localPosition - fromRestHips) * hipsScale;
                    frames.Add(ReadPose(to));
                }

                frames.Add(frames[0]);
                return WriteClip(outputPath, to, frames, fps, true);
            }
            finally
            {
                Object.DestroyImmediate(from.root);
                Object.DestroyImmediate(to.root);
            }
        }

        public static Rig CreateRig(string prefabPath, string modelPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Rig rig = new Rig();
            rig.root = Object.Instantiate(prefab, new Vector3(1000f, 300f, 1000f), Quaternion.identity);
            rig.root.hideFlags = HideFlags.HideAndDontSave;
            rig.model = rig.root.transform.Find(modelPath);
            List<Transform> bones = new List<Transform>();
            Transform hips = null;

            foreach (Transform bone in rig.model.GetComponentsInChildren<Transform>())
            {
                if (bone.name.EndsWith("Hips"))
                {
                    hips = bone;
                }
            }

            foreach (Transform bone in hips.GetComponentsInChildren<Transform>())
            {
                bones.Add(bone);
            }

            rig.bones = bones.ToArray();
            rig.paths = new string[rig.bones.Length];

            for (int i = 0; i < rig.bones.Length; i++)
            {
                rig.paths[i] = AnimationUtility.CalculateTransformPath(rig.bones[i], rig.model);

                if (rig.bones[i] == hips)
                {
                    rig.hips = i;
                }
            }

            return rig;
        }

        public static Transform FindBone(Rig rig, string name)
        {
            for (int i = 0; i < rig.bones.Length; i++)
            {
                if (BoneKey(rig.bones[i].name) == name)
                {
                    return rig.bones[i];
                }
            }

            return null;
        }

        public static string BoneKey(string boneName)
        {
            return boneName.StartsWith("mixamorig:") ? boneName.Substring(10) : boneName;
        }

        public static Pose ReadPose(Rig rig)
        {
            Pose pose = new Pose { rotations = new Quaternion[rig.bones.Length] };

            for (int i = 0; i < rig.bones.Length; i++)
            {
                pose.rotations[i] = rig.bones[i].localRotation;
            }

            pose.hips = rig.bones[rig.hips].localPosition;
            return pose;
        }

        public static void ApplyPose(Rig rig, Pose pose)
        {
            for (int i = 0; i < rig.bones.Length; i++)
            {
                rig.bones[i].localRotation = pose.rotations[i];
            }

            rig.bones[rig.hips].localPosition = pose.hips;
        }

        public static void Aim(Transform bone, Transform child, Vector3 direction)
        {
            bone.rotation = Quaternion.FromToRotation(child.position - bone.position, direction) * bone.rotation;
        }

        public static void Reach(Transform upper, Transform lower, Transform end, Vector3 goal)
        {
            for (int i = 0; i < 16; i++)
            {
                lower.rotation = Quaternion.FromToRotation(end.position - lower.position, goal - lower.position) * lower.rotation;
                upper.rotation = Quaternion.FromToRotation(end.position - upper.position, goal - upper.position) * upper.rotation;
            }
        }

        public static AnimationClip WriteClip(string path, Rig rig, List<Pose> frames, float fps, bool loop)
        {
            AnimationClip clip = GetOrCreateClip(path);
            clip.ClearCurves();
            clip.frameRate = fps;

            int count = frames.Count;
            float[][] channels = { new float[count], new float[count], new float[count], new float[count] };
            string[] rotationNames = { "localRotation.x", "localRotation.y", "localRotation.z", "localRotation.w" };
            string[] positionNames = { "localPosition.x", "localPosition.y", "localPosition.z" };

            for (int bone = 0; bone < rig.bones.Length; bone++)
            {
                Quaternion previous = frames[0].rotations[bone];

                for (int frame = 0; frame < count; frame++)
                {
                    Quaternion rotation = frames[frame].rotations[bone];

                    if (Quaternion.Dot(previous, rotation) < 0f)
                    {
                        rotation = new Quaternion(-rotation.x, -rotation.y, -rotation.z, -rotation.w);
                    }

                    previous = rotation;
                    channels[0][frame] = rotation.x;
                    channels[1][frame] = rotation.y;
                    channels[2][frame] = rotation.z;
                    channels[3][frame] = rotation.w;
                }

                for (int channel = 0; channel < 4; channel++)
                {
                    clip.SetCurve(rig.paths[bone], typeof(Transform), rotationNames[channel], BuildCurve(channels[channel], fps, loop));
                }
            }

            for (int channel = 0; channel < 3; channel++)
            {
                for (int frame = 0; frame < count; frame++)
                {
                    channels[channel][frame] = frames[frame].hips[channel];
                }

                clip.SetCurve(rig.paths[rig.hips], typeof(Transform), positionNames[channel], BuildCurve(channels[channel], fps, loop));
            }

            SetLoop(clip, loop);
            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssets();
            return clip;
        }

        public static AnimatorController BuildLocomotionController(string path, AnimationClip idle, AnimationClip walk, float walkSpeed)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);

            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            }

            bool hasSpeed = false;

            foreach (AnimatorControllerParameter parameter in controller.parameters)
            {
                hasSpeed |= parameter.name == "Speed";
            }

            if (!hasSpeed)
            {
                controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            }

            AnimatorStateMachine machine = controller.layers[0].stateMachine;

            foreach (ChildAnimatorState child in machine.states)
            {
                machine.RemoveState(child.state);
            }

            BlendTree tree = new BlendTree { name = "Locomotion", blendType = BlendTreeType.Simple1D, blendParameter = "Speed", useAutomaticThresholds = false };
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, walkSpeed);
            tree.AddChild(walk, walkSpeed * 2f);
            ChildMotion[] children = tree.children;
            children[2].timeScale = 2f;
            tree.children = children;
            AssetDatabase.AddObjectToAsset(tree, controller);

            AnimatorState state = machine.AddState("Locomotion");
            state.motion = tree;
            machine.defaultState = state;
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static AnimationClip GetOrCreateClip(string path)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);

            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }

            return clip;
        }

        private static void SetLoop(AnimationClip clip, bool loop)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.loopBlend = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        private static AnimationCurve RemoveDrift(AnimationCurve curve)
        {
            Keyframe[] keys = curve.keys;
            int last = keys.Length - 1;
            float start = keys[0].value;
            float drift = keys[last].value - start;
            float duration = keys[last].time - keys[0].time;

            for (int i = 0; i < keys.Length; i++)
            {
                float t = duration > 0f ? (keys[i].time - keys[0].time) / duration : 0f;
                keys[i].value -= start + drift * t;
                keys[i].inTangent -= drift / Mathf.Max(duration, 0.0001f);
                keys[i].outTangent -= drift / Mathf.Max(duration, 0.0001f);
            }

            return new AnimationCurve(keys);
        }

        private static AnimationCurve BuildCurve(float[] values, float fps, bool loop)
        {
            int count = values.Length;
            int last = count - 1;
            bool wrap = loop && Mathf.Abs(values[last] - values[0]) < 0.0001f;
            Keyframe[] keys = new Keyframe[count];

            for (int i = 0; i < count; i++)
            {
                float tangent;

                if (i > 0 && i < last)
                {
                    tangent = (values[i + 1] - values[i - 1]) * fps * 0.5f;
                }
                else if (wrap)
                {
                    tangent = (values[1] - values[last - 1]) * fps * 0.5f;
                }
                else if (i == 0)
                {
                    tangent = (values[1] - values[0]) * fps;
                }
                else
                {
                    tangent = (values[last] - values[last - 1]) * fps;
                }

                keys[i] = new Keyframe(i / fps, values[i], tangent, tangent);
            }

            return new AnimationCurve(keys);
        }
    }
}
