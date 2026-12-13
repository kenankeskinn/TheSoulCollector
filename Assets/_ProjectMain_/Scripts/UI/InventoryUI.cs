using TheSoulCollector.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace TheSoulCollector.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private Sprite emptySprite;
        [SerializeField] private Sprite filledSprite;

        [Header("References")]
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerPuppet playerPuppet;
        [SerializeField] private PlayerThrower thrower;
        [SerializeField] private GameObject panel;
        [SerializeField] private GameObject crosshair;
        [SerializeField] private Image body;
        [SerializeField] private Image icon;

        private void OnEnable()
        {
            inventory.Changed += Refresh;
            playerPuppet.PossessionChanged += Refresh;
            thrower.AimChanged += OnAimChanged;
            Refresh();
        }

        private void OnDisable()
        {
            inventory.Changed -= Refresh;
            playerPuppet.PossessionChanged -= Refresh;
            thrower.AimChanged -= OnAimChanged;
        }

        private void Refresh()
        {
            panel.SetActive(playerPuppet.Current != null);
            RefreshCrosshair();

            ThrowableItem item = inventory.Selected;
            icon.enabled = item != null;
            icon.sprite = item != null ? item.Icon : null;
            body.sprite = item != null ? filledSprite : emptySprite;
        }

        private void OnAimChanged(bool aiming)
        {
            RefreshCrosshair();
        }

        private void RefreshCrosshair()
        {
            crosshair.SetActive(thrower.IsAiming || playerPuppet.Current == null);
        }
    }
}
