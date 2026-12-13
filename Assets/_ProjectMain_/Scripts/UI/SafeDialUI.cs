using TheSoulCollector.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace TheSoulCollector.UI
{
    public class SafeDialUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float maxJitter = 1.5f;
        [SerializeField] private Color markerIdleColor = Color.white;
        [SerializeField] private Color markerNearColor = new Color(1f, 0.78f, 0.35f, 1f);
        [SerializeField] private float shakeDuration = 0.35f;
        [SerializeField] private float shakeStrength = 12f;
        [SerializeField] private float shakeFrequency = 60f;

        [Header("References")]
        [SerializeField] private SafeDialMinigame minigame;
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform shakeRoot;
        [SerializeField] private RectTransform dial;
        [SerializeField] private Image marker;
        [SerializeField] private Image[] locks;
        [SerializeField] private Sprite lockedSprite;
        [SerializeField] private Sprite unlockedSprite;

        private float _shakeTime;

        private void OnEnable()
        {
            minigame.RunningChanged += OnRunningChanged;
            minigame.Attempted += OnAttempted;
        }

        private void OnDisable()
        {
            minigame.RunningChanged -= OnRunningChanged;
            minigame.Attempted -= OnAttempted;
        }

        private void LateUpdate()
        {
            if (!minigame.IsRunning)
            {
                return;
            }

            float jitter = Random.Range(-maxJitter, maxJitter) * minigame.Proximity;
            dial.localEulerAngles = new Vector3(0f, 0f, jitter - minigame.DialAngle);
            marker.color = Color.Lerp(markerIdleColor, markerNearColor, minigame.Proximity);
            UpdateShake();
        }

        private void OnRunningChanged(bool running)
        {
            panel.SetActive(running);
            _shakeTime = 0f;
            shakeRoot.anchoredPosition = Vector2.zero;
            RefreshLocks();
        }

        private void OnAttempted(bool hit)
        {
            RefreshLocks();

            if (!hit)
            {
                _shakeTime = shakeDuration;
            }
        }

        private void RefreshLocks()
        {
            for (int i = 0; i < locks.Length; i++)
            {
                locks[i].sprite = i < minigame.Unlocked ? unlockedSprite : lockedSprite;
            }
        }

        private void UpdateShake()
        {
            if (_shakeTime <= 0f)
            {
                return;
            }

            _shakeTime = Mathf.Max(0f, _shakeTime - Time.unscaledDeltaTime);
            float strength = shakeStrength * (_shakeTime / shakeDuration);
            shakeRoot.anchoredPosition = new Vector2(Mathf.Sin(_shakeTime * shakeFrequency) * strength, 0f);
        }
    }
}
