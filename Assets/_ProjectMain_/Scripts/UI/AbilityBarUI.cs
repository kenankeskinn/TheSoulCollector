using TheSoulCollector.Gameplay;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class AbilityBarUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float criticalRangeFraction = 0.7f;

        [Header("References")]
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private SoulSight soulSight;
        [SerializeField] private GameObject puppetSlotRoot;
        [SerializeField] private AbilitySlotView puppetSlot;
        [SerializeField] private AbilitySlotView soulSightSlot;

        private void Update()
        {
            if (puppetSlotRoot.activeSelf != playerPuppet.Unlocked)
            {
                puppetSlotRoot.SetActive(playerPuppet.Unlocked);
            }

            if (playerPuppet.Current != null)
            {
                ShowPossessed();
                return;
            }

            puppetSlot.Show(AbilitySlotState.Ready, 0f, false, 0);
            ShowSoulSight();
        }

        private void ShowPossessed()
        {
            float remaining = 1f - playerPuppet.RangeFraction;
            int remainingMeters = Mathf.CeilToInt(remaining * playerPuppet.TetherRange);
            bool critical = playerPuppet.RangeFraction >= criticalRangeFraction;
            puppetSlot.Show(AbilitySlotState.Active, remaining, critical, remainingMeters);
            soulSightSlot.Show(AbilitySlotState.Locked, 0f, false, 0);
        }

        private void ShowSoulSight()
        {
            if (soulSight.IsActive)
            {
                soulSightSlot.Show(AbilitySlotState.Active, soulSight.RemainingTime / soulSight.MaxDuration, false, 0);
            }
            else if (soulSight.CooldownRemaining > 0f)
            {
                soulSightSlot.Show(AbilitySlotState.Cooldown, soulSight.CooldownRemaining / soulSight.Cooldown, false, 0);
            }
            else
            {
                soulSightSlot.Show(AbilitySlotState.Ready, 0f, false, 0);
            }
        }
    }
}
