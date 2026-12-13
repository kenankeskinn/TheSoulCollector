using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace TheSoulCollector.Editor
{
    public static class DrunkAnimationBuilder
    {
        private const string PrefabPath = "Assets/_ProjectMain_/Prefabs/Npc/NPC_SarhosIsci.prefab";
        private const string Folder = "Assets/_ProjectMain_/Art/Animations/Npc/SarhosIsci/";
        private const string IdlePath = Folder + "SarhosIsci_Idle.anim";
        private const float Fps = 30f;
        private const float Duration = 6f;
        private const float SeatDrop = 0.42f;

        [MenuItem("Tools/The Soul Collector/Rebuild Drunk Sit Animation")]
        public static void Build()
        {
            NpcAnimationTools.Rig rig = NpcAnimationTools.CreateRig(PrefabPath, "Alive/Model");

            try
            {
                AnimationClip idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(IdlePath);
                Transform root = rig.root.transform;
                Transform hips = rig.bones[rig.hips];
                Transform rightUpLeg = NpcAnimationTools.FindBone(rig, "RightUpLeg");
                Transform rightLeg = NpcAnimationTools.FindBone(rig, "RightLeg");
                Transform rightFoot = NpcAnimationTools.FindBone(rig, "RightFoot");
                Transform leftUpLeg = NpcAnimationTools.FindBone(rig, "LeftUpLeg");
                Transform leftLeg = NpcAnimationTools.FindBone(rig, "LeftLeg");
                Transform leftFoot = NpcAnimationTools.FindBone(rig, "LeftFoot");
                Transform rightArm = NpcAnimationTools.FindBone(rig, "RightArm");
                Transform rightForeArm = NpcAnimationTools.FindBone(rig, "RightForeArm");
                Transform rightHand = NpcAnimationTools.FindBone(rig, "RightHand");
                Transform leftArm = NpcAnimationTools.FindBone(rig, "LeftArm");
                Transform leftForeArm = NpcAnimationTools.FindBone(rig, "LeftForeArm");
                Transform leftHand = NpcAnimationTools.FindBone(rig, "LeftHand");
                Transform spine = NpcAnimationTools.FindBone(rig, "Spine");
                Transform head = NpcAnimationTools.FindBone(rig, "Head");
                Transform neck = NpcAnimationTools.FindBone(rig, "Neck");

                float modelScale = rig.model.lossyScale.y;
                int frameCount = Mathf.RoundToInt(Duration * Fps);
                List<NpcAnimationTools.Pose> frames = new List<NpcAnimationTools.Pose>();

                for (int frame = 0; frame <= frameCount; frame++)
                {
                    float time = frame / Fps;
                    idle.SampleAnimation(rig.model.gameObject, time % idle.length);

                    Vector3 forward = root.forward;
                    Vector3 right = root.right;
                    Vector3 up = Vector3.up;

                    hips.localPosition -= new Vector3(0f, SeatDrop / modelScale, 0f);
                    spine.rotation = Quaternion.AngleAxis(12f, right) * spine.rotation;

                    NpcAnimationTools.Aim(rightUpLeg, rightLeg, (forward * 0.95f + right * 0.2f - up * 0.1f).normalized);
                    NpcAnimationTools.Aim(rightLeg, rightFoot, (-up * 0.95f + forward * 0.1f).normalized);
                    NpcAnimationTools.Aim(leftUpLeg, leftLeg, (forward * 0.95f - right * 0.2f - up * 0.1f).normalized);
                    NpcAnimationTools.Aim(leftLeg, leftFoot, (-up * 0.95f + forward * 0.1f).normalized);

                    float lift = Lift(time);
                    Vector3 shoulderRight = rightArm.position;
                    Vector3 restGoal = shoulderRight + forward * 0.38f - up * 0.32f - right * 0.05f;
                    Vector3 mouth = head.position + forward * 0.16f - up * 0.05f;
                    Vector3 drinkGoal = mouth + right * 0.03f;
                    NpcAnimationTools.Reach(rightArm, rightForeArm, rightHand, Vector3.Lerp(restGoal, drinkGoal, lift));
                    rightHand.rotation = Quaternion.AngleAxis(-60f * lift, right) * rightHand.rotation;

                    Vector3 shoulderLeft = leftArm.position;
                    NpcAnimationTools.Reach(leftArm, leftForeArm, leftHand, shoulderLeft + forward * 0.36f - up * 0.34f + right * 0.08f);

                    float sway = Mathf.Sin(time * 1.3f) * 4f;
                    head.rotation = Quaternion.AngleAxis(-18f * lift + 8f, right) * Quaternion.AngleAxis(sway, up) * head.rotation;
                    neck.rotation = Quaternion.AngleAxis(sway * 0.5f, forward) * neck.rotation;

                    frames.Add(NpcAnimationTools.ReadPose(rig));
                }

                frames[frames.Count - 1] = frames[0];
                AnimationClip clip = NpcAnimationTools.WriteClip(Folder + "SarhosIsci_SitDrink.anim", rig, frames, Fps, true);
                BuildController(clip);
            }
            finally
            {
                Object.DestroyImmediate(rig.root);
            }
        }

        private static float Lift(float time)
        {
            float cycle = time % Duration;
            float raise = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.2f, 2.0f, cycle));
            float lower = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3.2f, 4.0f, cycle));
            return raise * (1f - lower);
        }

        private static void BuildController(AnimationClip sitDrink)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder + "AC_SarhosIsci.controller");
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState state = null;

            foreach (ChildAnimatorState child in machine.states)
            {
                if (child.state.name == "SitDrink")
                {
                    state = child.state;
                }
            }

            if (state == null)
            {
                state = machine.AddState("SitDrink");
            }

            state.motion = sitDrink;
            machine.defaultState = state;
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }

        public static void RenderStrip(string clipPath, float[] times, float yaw, string outputPath, float size, float centerHeight)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            Vector3 origin = new Vector3(1000f, 300f, 1000f);
            float spacing = size * 600f / 520f;
            List<GameObject> temporary = new List<GameObject>();

            for (int i = 0; i < times.Length; i++)
            {
                NpcAnimationTools.Rig rig = NpcAnimationTools.CreateRig(PrefabPath, "Alive/Model");
                rig.root.transform.SetPositionAndRotation(origin + Vector3.left * (i * spacing), Quaternion.Euler(0f, yaw, 0f));
                clip.SampleAnimation(rig.model.gameObject, times[i]);

                foreach (SkinnedMeshRenderer renderer in rig.root.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    renderer.enabled = renderer.name != "AimAura";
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
    }
}
