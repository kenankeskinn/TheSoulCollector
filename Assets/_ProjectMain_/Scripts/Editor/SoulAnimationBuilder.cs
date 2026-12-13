using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace TheSoulCollector.Editor
{
    public static class SoulAnimationBuilder
    {
        private const string Folder = "Assets/_ProjectMain_/Art/Animations/Npc/Soul/";
        private const string SoulPrefabPath = "Assets/_ProjectMain_/Prefabs/Npc/NPC_Soul.prefab";
        private const string SmithPrefabPath = "Assets/_ProjectMain_/Prefabs/Npc/NPC_IronSmith.prefab";
        private const string CrySourcePath = "Assets/AssetPacks/Npc Animations/Soul Crying.fbx";
        private const string SmithIdlePath = "Assets/_ProjectMain_/Art/Animations/Npc/IronSmith/IronSmith_Idle.anim";

        private const float CryFps = 24f;
        private const int CryBlendFrames = 8;
        private const float IdleFps = 30f;
        private const float WipeFps = 24f;
        private const float WipeDuration = 1.8f;
        private const float EyeHeight = 0.5f;
        private const float EyeDepth = 0.55f;
        private const float EyeInner = 0.08f;
        private const float EyeOuter = 0.34f;

        private struct Pose
        {
            public Quaternion[] rotations;
            public Vector3 hips;
        }

        private class Rig
        {
            public GameObject root;
            public Transform model;
            public Transform[] bones;
            public string[] paths;
            public int[] groups;
            public int hips;
            public Transform head;
            public Transform headTop;
            public Quaternion headRest;
            public Transform[] rightChain;
            public Transform[] leftChain;
            public Transform[] rightLeg;
            public Transform[] leftLeg;
        }

        [MenuItem("Tools/The Soul Collector/Rebuild Soul Animations")]
        public static void BuildAll()
        {
            Rig soul = CreateRig(SoulPrefabPath, "Model", Vector3.zero, 0f);
            Rig smith = CreateRig(SmithPrefabPath, "Alive/Model", Vector3.zero, 0f);

            try
            {
                List<Pose> idle = BuildIdleFrames(soul, smith);
                List<Pose> cry = BuildCryFrames(soul);
                List<Pose> wipe = BuildWipeFrames(soul, cry[0], idle[0]);

                AnimationClip cryClip = WriteClip("Soul_Cry", soul, cry, CryFps, true);
                AnimationClip idleClip = WriteClip("Soul_Idle", soul, idle, IdleFps, true);
                AnimationClip wipeClip = WriteClip("Soul_WipeTears", soul, wipe, WipeFps, false);
                BuildController(cryClip, wipeClip, idleClip);
                AssetDatabase.SaveAssets();
            }
            finally
            {
                Object.DestroyImmediate(soul.root);
                Object.DestroyImmediate(smith.root);
            }
        }

        public static void RenderStrip(string clipName, float[] times, float yaw, string outputPath, float size, float centerHeight)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + clipName + ".anim");
            Vector3 origin = new Vector3(1000f, 300f, 1000f);
            float spacing = size * 600f / 520f;
            List<GameObject> temporary = new List<GameObject>();

            for (int i = 0; i < times.Length; i++)
            {
                Rig rig = CreateRig(SoulPrefabPath, "Model", origin + Vector3.left * (i * spacing), yaw);
                clip.SampleAnimation(rig.model.gameObject, times[i]);

                foreach (SkinnedMeshRenderer renderer in rig.root.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    renderer.enabled = true;
                    renderer.updateWhenOffscreen = true;
                }

                temporary.Add(rig.root);
            }

            GameObject lightObject = new GameObject("PreviewLight") { hideFlags = HideFlags.HideAndDontSave };
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.5f;
            lightObject.transform.rotation = Quaternion.Euler(30f, 200f, 0f);
            temporary.Add(lightObject);

            int width = 300 * times.Length;
            int height = 520;
            GameObject cameraObject = new GameObject("PreviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = size;
            camera.transform.position = origin + new Vector3((times.Length - 1) * spacing * -0.5f, centerHeight, 6f);
            camera.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.25f, 0.25f, 0.28f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 30f;
            temporary.Add(cameraObject);

            RenderTexture target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;
            camera.aspect = width / (float)height;
            camera.Render();
            RenderTexture.active = target;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(outputPath, texture.EncodeToPNG());
            camera.targetTexture = null;
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(texture);

            for (int i = 0; i < temporary.Count; i++)
            {
                Object.DestroyImmediate(temporary[i]);
            }
        }

        private static Rig CreateRig(string prefabPath, string modelPath, Vector3 position, float yaw)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Rig rig = new Rig();
            rig.root = Object.Instantiate(prefab, position, Quaternion.Euler(0f, yaw, 0f));
            rig.root.hideFlags = HideFlags.HideAndDontSave;
            rig.model = rig.root.transform.Find(modelPath);

            List<Transform> bones = new List<Transform>();

            foreach (Transform bone in rig.model.GetComponentsInChildren<Transform>())
            {
                if (bone.name.StartsWith("mixamorig:"))
                {
                    bones.Add(bone);
                }
            }

            rig.bones = bones.ToArray();
            rig.paths = new string[rig.bones.Length];
            rig.groups = new int[rig.bones.Length];

            for (int i = 0; i < rig.bones.Length; i++)
            {
                Transform bone = rig.bones[i];
                rig.paths[i] = AnimationUtility.CalculateTransformPath(bone, rig.model);
                rig.groups[i] = FindGroup(bone, rig.model);

                if (bone.name == "mixamorig:Hips")
                {
                    rig.hips = i;
                }
            }

            rig.head = FindBone(rig, "Head");
            rig.headTop = FindBone(rig, "HeadTop_End");
            rig.headRest = Quaternion.Inverse(rig.root.transform.rotation) * rig.head.rotation;
            rig.rightChain = new[] { FindBone(rig, "RightArm"), FindBone(rig, "RightForeArm"), FindBone(rig, "RightHandMiddle1") };
            rig.leftChain = new[] { FindBone(rig, "LeftArm"), FindBone(rig, "LeftForeArm"), FindBone(rig, "LeftHandMiddle1") };
            rig.rightLeg = new[] { FindBone(rig, "RightUpLeg"), FindBone(rig, "RightLeg"), FindBone(rig, "RightFoot") };
            rig.leftLeg = new[] { FindBone(rig, "LeftUpLeg"), FindBone(rig, "LeftLeg"), FindBone(rig, "LeftFoot") };
            return rig;
        }

        private static void Aim(Transform bone, Transform child, Vector3 direction)
        {
            bone.rotation = Quaternion.FromToRotation(child.position - bone.position, direction) * bone.rotation;
        }

        private static void SitCrossLegged(Rig soul)
        {
            Transform root = soul.root.transform;
            Vector3 forward = root.forward;
            Vector3 right = root.right;
            Vector3 up = Vector3.up;
            Aim(soul.rightLeg[0], soul.rightLeg[1], (right * 0.85f + forward * 0.4f - up * 0.2f).normalized);
            Aim(soul.rightLeg[1], soul.rightLeg[2], (-right * 0.9f + forward * 0.35f - up * 0.15f).normalized);
            Aim(soul.leftLeg[0], soul.leftLeg[1], (-right * 0.85f + forward * 0.4f - up * 0.2f).normalized);
            Aim(soul.leftLeg[1], soul.leftLeg[2], (right * 0.95f + forward * 0.1f - up * 0.15f).normalized);
        }

        private static void RestArmsOnKnees(Rig soul)
        {
            Transform root = soul.root.transform;
            Vector3 forward = root.forward;
            Vector3 right = root.right;
            Vector3 up = Vector3.up;
            Aim(soul.rightChain[0], soul.rightChain[1], (-up * 0.8f + forward * 0.3f + right * 0.3f).normalized);
            Aim(soul.rightChain[1], soul.rightChain[2], (forward * 0.75f - right * 0.3f - up * 0.3f).normalized);
            Aim(soul.leftChain[0], soul.leftChain[1], (-up * 0.8f + forward * 0.3f - right * 0.3f).normalized);
            Aim(soul.leftChain[1], soul.leftChain[2], (forward * 0.75f + right * 0.3f - up * 0.3f).normalized);
        }

        private static Transform FindBone(Rig rig, string name)
        {
            for (int i = 0; i < rig.bones.Length; i++)
            {
                if (rig.bones[i].name == "mixamorig:" + name)
                {
                    return rig.bones[i];
                }
            }

            return null;
        }

        private static int FindGroup(Transform bone, Transform model)
        {
            for (Transform current = bone; current != model; current = current.parent)
            {
                if (current.name == "mixamorig:RightShoulder")
                {
                    return 1;
                }

                if (current.name == "mixamorig:LeftShoulder")
                {
                    return 2;
                }

                if (current.name == "mixamorig:Neck")
                {
                    return 3;
                }
            }

            return 0;
        }

        private static Pose ReadPose(Rig rig)
        {
            Pose pose = new Pose { rotations = new Quaternion[rig.bones.Length] };

            for (int i = 0; i < rig.bones.Length; i++)
            {
                pose.rotations[i] = rig.bones[i].localRotation;
            }

            pose.hips = rig.bones[rig.hips].localPosition;
            return pose;
        }

        private static void ApplyPose(Rig rig, Pose pose)
        {
            for (int i = 0; i < rig.bones.Length; i++)
            {
                rig.bones[i].localRotation = pose.rotations[i];
            }

            rig.bones[rig.hips].localPosition = pose.hips;
        }

        private static Pose Blend(Pose from, Pose to, float weight)
        {
            Pose pose = new Pose { rotations = new Quaternion[from.rotations.Length] };

            for (int i = 0; i < pose.rotations.Length; i++)
            {
                pose.rotations[i] = Quaternion.Slerp(from.rotations[i], to.rotations[i], weight);
            }

            pose.hips = Vector3.Lerp(from.hips, to.hips, weight);
            return pose;
        }

        private static List<Pose> BuildCryFrames(Rig soul)
        {
            AnimationClip source = null;

            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(CrySourcePath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview"))
                {
                    source = clip;
                }
            }

            int sourceFrames = Mathf.RoundToInt(source.length * CryFps);
            int loopFrames = sourceFrames - CryBlendFrames;
            List<Pose> frames = new List<Pose>();

            for (int frame = 0; frame <= loopFrames; frame++)
            {
                source.SampleAnimation(soul.model.gameObject, frame / CryFps);
                Pose pose = ReadPose(soul);

                if (frame < CryBlendFrames)
                {
                    source.SampleAnimation(soul.model.gameObject, (loopFrames + frame) / CryFps);
                    Pose tail = ReadPose(soul);
                    pose = Blend(tail, pose, Mathf.SmoothStep(0f, 1f, frame / (float)CryBlendFrames));
                }

                ApplyPose(soul, pose);
                SitCrossLegged(soul);
                frames.Add(ReadPose(soul));
            }

            return frames;
        }

        private static List<Pose> BuildIdleFrames(Rig soul, Rig smith)
        {
            AnimationClip source = AssetDatabase.LoadAssetAtPath<AnimationClip>(SmithIdlePath);
            Dictionary<string, int> smithIndex = new Dictionary<string, int>();

            for (int i = 0; i < smith.bones.Length; i++)
            {
                smithIndex[smith.bones[i].name] = i;
            }

            Pose soulRest = ReadPose(soul);
            Vector3 smithRestHips = smith.bones[smith.hips].localPosition;
            float hipsScale = soulRest.hips.y / smithRestHips.y;
            int[] map = new int[soul.bones.Length];
            Quaternion[] offsets = new Quaternion[soul.bones.Length];

            for (int i = 0; i < soul.bones.Length; i++)
            {
                map[i] = smithIndex.TryGetValue(soul.bones[i].name, out int index) ? index : -1;

                if (map[i] >= 0)
                {
                    offsets[i] = Quaternion.Inverse(smith.bones[map[i]].rotation) * soul.bones[i].rotation;
                }
            }

            int frameCount = Mathf.RoundToInt(source.length * IdleFps);
            List<Pose> frames = new List<Pose>();

            for (int frame = 0; frame < frameCount; frame++)
            {
                source.SampleAnimation(smith.model.gameObject, frame / IdleFps);

                for (int i = 0; i < soul.bones.Length; i++)
                {
                    if (map[i] >= 0)
                    {
                        soul.bones[i].rotation = smith.bones[map[i]].rotation * offsets[i];
                    }
                    else
                    {
                        soul.bones[i].localRotation = soulRest.rotations[i];
                    }
                }

                soul.bones[soul.hips].localPosition = soulRest.hips + (smith.bones[smith.hips].localPosition - smithRestHips) * hipsScale;
                SitCrossLegged(soul);
                RestArmsOnKnees(soul);
                frames.Add(ReadPose(soul));
            }

            frames.Add(frames[0]);
            return frames;
        }

        private static List<Pose> BuildWipeFrames(Rig soul, Pose cry, Pose idle)
        {
            int frameCount = Mathf.RoundToInt(WipeDuration * WipeFps);
            List<Pose> frames = new List<Pose>();

            for (int frame = 0; frame <= frameCount; frame++)
            {
                float time = frame / WipeFps;
                float body = Ramp(0.1f, 1.2f, time);
                float head = 0.35f * Ramp(0f, 0.5f, time) + 0.65f * Ramp(0.8f, 1.4f, time);
                float rightArm = Ramp(0.65f, 1.35f, time);
                float leftArm = Ramp(0.95f, 1.65f, time);

                Pose pose = new Pose { rotations = new Quaternion[cry.rotations.Length] };

                for (int i = 0; i < pose.rotations.Length; i++)
                {
                    int group = soul.groups[i];
                    float weight = group == 1 ? rightArm : group == 2 ? leftArm : group == 3 ? head : body;
                    pose.rotations[i] = Quaternion.Slerp(cry.rotations[i], idle.rotations[i], weight);
                }

                pose.hips = Vector3.Lerp(cry.hips, idle.hips, body);
                ApplyPose(soul, pose);

                Wipe(soul, soul.rightChain, 1f, Ramp(0f, 0.3f, time) * (1f - Ramp(0.6f, 0.9f, time)), Ramp(0.3f, 0.6f, time));
                Wipe(soul, soul.leftChain, -1f, Ramp(0.3f, 0.6f, time) * (1f - Ramp(0.9f, 1.2f, time)), Ramp(0.6f, 0.9f, time));
                frames.Add(ReadPose(soul));
            }

            return frames;
        }

        private static void Wipe(Rig soul, Transform[] chain, float side, float weight, float drag)
        {
            if (weight <= 0f)
            {
                return;
            }

            Quaternion tilt = soul.head.rotation * Quaternion.Inverse(soul.headRest);
            float size = Vector3.Distance(soul.head.position, soul.headTop.position);
            float lateral = Mathf.Lerp(EyeInner, EyeOuter, drag) * side;
            Vector3 eye = soul.head.position + tilt * new Vector3(lateral, EyeHeight, EyeDepth) * size;
            Vector3 goal = Vector3.Lerp(chain[2].position, eye, weight);

            for (int i = 0; i < 16; i++)
            {
                chain[1].rotation = Quaternion.FromToRotation(chain[2].position - chain[1].position, goal - chain[1].position) * chain[1].rotation;
                chain[0].rotation = Quaternion.FromToRotation(chain[2].position - chain[0].position, goal - chain[0].position) * chain[0].rotation;
            }
        }

        private static float Ramp(float start, float end, float time)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, time));
        }

        private static AnimationClip WriteClip(string name, Rig rig, List<Pose> frames, float fps, bool loop)
        {
            string path = Folder + name + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool isNew = clip == null;

            if (isNew)
            {
                clip = new AnimationClip();
            }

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

            for (int frame = 0; frame < count; frame++)
            {
                channels[0][frame] = frames[frame].hips.x;
                channels[1][frame] = frames[frame].hips.y;
                channels[2][frame] = frames[frame].hips.z;
            }

            for (int channel = 0; channel < 3; channel++)
            {
                clip.SetCurve(rig.paths[rig.hips], typeof(Transform), positionNames[channel], BuildCurve(channels[channel], fps, loop));
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (isNew)
            {
                AssetDatabase.CreateAsset(clip, path);
            }
            else
            {
                EditorUtility.SetDirty(clip);
            }

            return clip;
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

        private static void BuildController(AnimationClip cryClip, AnimationClip wipeClip, AnimationClip idleClip)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder + "AC_Soul.controller");
            bool hasParameter = false;

            foreach (AnimatorControllerParameter parameter in controller.parameters)
            {
                hasParameter |= parameter.name == "Talking";
            }

            if (!hasParameter)
            {
                controller.AddParameter("Talking", AnimatorControllerParameterType.Bool);
            }

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState cry = GetState(machine, "Cry", cryClip);
            AnimatorState wipe = GetState(machine, "WipeTears", wipeClip);
            AnimatorState idle = GetState(machine, "Idle", idleClip);
            machine.defaultState = cry;

            AnimatorStateTransition startTalk = cry.AddTransition(wipe);
            startTalk.hasExitTime = false;
            startTalk.hasFixedDuration = true;
            startTalk.duration = 0.25f;
            startTalk.AddCondition(AnimatorConditionMode.If, 0f, "Talking");

            AnimatorStateTransition settle = wipe.AddTransition(idle);
            settle.hasExitTime = true;
            settle.exitTime = 0.9f;
            settle.hasFixedDuration = true;
            settle.duration = 0.175f;

            AnimatorStateTransition endTalk = idle.AddTransition(cry);
            endTalk.hasExitTime = false;
            endTalk.hasFixedDuration = true;
            endTalk.duration = 0.7f;
            endTalk.AddCondition(AnimatorConditionMode.IfNot, 0f, "Talking");

            EditorUtility.SetDirty(controller);
        }

        private static AnimatorState GetState(AnimatorStateMachine machine, string name, AnimationClip clip)
        {
            AnimatorState state = null;

            foreach (ChildAnimatorState child in machine.states)
            {
                if (child.state.name == name)
                {
                    state = child.state;
                }
            }

            if (state == null)
            {
                state = machine.AddState(name);
            }

            foreach (AnimatorStateTransition transition in state.transitions)
            {
                state.RemoveTransition(transition);
            }

            state.motion = clip;
            return state;
        }
    }
}
