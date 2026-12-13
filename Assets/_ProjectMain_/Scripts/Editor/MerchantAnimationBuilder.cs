using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace TheSoulCollector.Editor
{
    public static class MerchantAnimationBuilder
    {
        private const string PrefabPath = "Assets/_ProjectMain_/Prefabs/Npc/NPC_ZenginTuccar.prefab";
        private const string Folder = "Assets/_ProjectMain_/Art/Animations/Npc/ZenginTuccar/";
        private const float Fps = 30f;
        private const float SitDuration = 8f;
        private const float SleepDuration = 4f;
        private const float SeatHipHeight = 0.9f;

        [MenuItem("Tools/The Soul Collector/Rebuild Merchant Sit Animations")]
        public static void Build()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Animator animator = prefab.GetComponentInChildren<Animator>();
            string modelPath = AnimationUtility.CalculateTransformPath(animator.transform, prefab.transform);
            AnimationClip sit = BuildClip(modelPath, "ZenginTuccar_SitDrink.anim", SitDuration, false);
            AnimationClip sleep = BuildClip(modelPath, "ZenginTuccar_Sleep.anim", SleepDuration, true);
            BuildController(sit, sleep);
        }

        private static AnimationClip BuildClip(string modelPath, string fileName, float duration, bool asleep)
        {
            NpcAnimationTools.Rig rig = NpcAnimationTools.CreateRig(PrefabPath, modelPath);

            try
            {
                AnimationClip idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "ZenginTuccar_Idle.anim");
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
                int frameCount = Mathf.RoundToInt(duration * Fps);
                List<NpcAnimationTools.Pose> frames = new List<NpcAnimationTools.Pose>();

                for (int frame = 0; frame <= frameCount; frame++)
                {
                    float time = frame / Fps;
                    idle.SampleAnimation(rig.model.gameObject, time % idle.length);

                    Vector3 forward = root.forward;
                    Vector3 right = root.right;
                    Vector3 up = Vector3.up;

                    float drop = hips.position.y - root.position.y - SeatHipHeight;
                    hips.localPosition -= new Vector3(0f, drop / modelScale, 0f);

                    NpcAnimationTools.Aim(rightUpLeg, rightLeg, (forward * 0.95f + right * 0.2f - up * 0.1f).normalized);
                    NpcAnimationTools.Aim(rightLeg, rightFoot, (-up * 0.95f + forward * 0.1f).normalized);
                    NpcAnimationTools.Aim(leftUpLeg, leftLeg, (forward * 0.95f - right * 0.2f - up * 0.1f).normalized);
                    NpcAnimationTools.Aim(leftLeg, leftFoot, (-up * 0.95f + forward * 0.1f).normalized);

                    if (asleep)
                    {
                        float breath = Mathf.Sin(time / duration * Mathf.PI * 2f) * 1.5f;
                        spine.rotation = Quaternion.AngleAxis(48f + breath, right) * spine.rotation;
                        neck.rotation = Quaternion.AngleAxis(18f, right) * neck.rotation;
                        head.rotation = Quaternion.AngleAxis(22f, right) * Quaternion.AngleAxis(25f, up) * head.rotation;
                        NpcAnimationTools.Reach(rightArm, rightForeArm, rightHand, rightArm.position + forward * 0.34f - up * 0.12f - right * 0.12f);
                        NpcAnimationTools.Reach(leftArm, leftForeArm, leftHand, leftArm.position + forward * 0.34f - up * 0.12f + right * 0.12f);
                    }
                    else
                    {
                        spine.rotation = Quaternion.AngleAxis(10f, right) * spine.rotation;
                        float lift = Lift(time, duration);
                        Vector3 restGoal = rightArm.position + forward * 0.4f - up * 0.26f - right * 0.05f;
                        Vector3 drinkGoal = head.position + forward * 0.16f - up * 0.05f + right * 0.03f;
                        NpcAnimationTools.Reach(rightArm, rightForeArm, rightHand, Vector3.Lerp(restGoal, drinkGoal, lift));
                        rightHand.rotation = Quaternion.AngleAxis(-60f * lift, right) * rightHand.rotation;
                        NpcAnimationTools.Reach(leftArm, leftForeArm, leftHand, leftArm.position + forward * 0.38f - up * 0.28f + right * 0.08f);
                        head.rotation = Quaternion.AngleAxis(-16f * lift + 6f, right) * head.rotation;
                    }

                    frames.Add(NpcAnimationTools.ReadPose(rig));
                }

                frames[frames.Count - 1] = frames[0];
                return NpcAnimationTools.WriteClip(Folder + fileName, rig, frames, Fps, true);
            }
            finally
            {
                Object.DestroyImmediate(rig.root);
            }
        }

        private static float Lift(float time, float duration)
        {
            float cycle = time % duration;
            float raise = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2f, 2.9f, cycle));
            float lower = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4.4f, 5.3f, cycle));
            return raise * (1f - lower);
        }

        private static void BuildController(AnimationClip sit, AnimationClip sleep)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder + "AC_ZenginTuccar.controller");
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AddState(controller, machine, "Sit", sit);
            AddState(controller, machine, "Sleep", sleep);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }

        private static void AddState(AnimatorController controller, AnimatorStateMachine machine, string name, AnimationClip clip)
        {
            bool hasParameter = false;

            foreach (AnimatorControllerParameter parameter in controller.parameters)
            {
                hasParameter |= parameter.name == name;
            }

            if (!hasParameter)
            {
                controller.AddParameter(name, AnimatorControllerParameterType.Trigger);
            }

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
                AnimatorStateTransition transition = machine.AddAnyStateTransition(state);
                transition.AddCondition(AnimatorConditionMode.If, 0f, name);
                transition.duration = 0.35f;
                transition.canTransitionToSelf = false;
            }

            state.motion = clip;
        }
    }
}
